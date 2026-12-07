"""Check every Unity API symbol BelowTheCity uses (from used_api.tsv) against Unity's real C# sources.

Sources: UnityCsReference 6000.3, InputSystem, Cinemachine 3, Graphics 6000.3 (URP/Core), uGUI+TMP, NavMeshComponents.
Index: type full name -> member names (+ method parameter counts), base types. Members are looked up in the type and its bases.
"""
import os, re, sys, collections
import tree_sitter_c_sharp as tscs
from tree_sitter import Language, Parser

P = Parser(Language(tscs.language()))
ROOTS = sys.argv[2:]
used_path = sys.argv[1]

types = {}            # full name -> {"members": {name: [ (min,max) ...]}, "bases": [simple names], "kind"}
by_simple = collections.defaultdict(list)

def text(n, src): return src[n.start_byte:n.end_byte].decode('utf8', 'replace')

def param_range(plist, src):
    if plist is None: return (0, 0)
    mn = mx = 0
    for p in plist.named_children:
        if p.type != 'parameter': continue
        t = text(p, src)
        if t.lstrip().startswith('params ') or ' params ' in t[:30]: mx = 99; continue
        if p.child_by_field_name('default') is not None or '=' in t: mx += 1
        else: mn += 1; mx += 1
    return (mn, mx)

def walk(node, src, ns, outer):
    for c in node.named_children:
        t = c.type
        if t in ('namespace_declaration', 'file_scoped_namespace_declaration'):
            name = text(c.child_by_field_name('name'), src)
            full = name if not ns else ns + '.' + name
            body = c.child_by_field_name('body')
            if t == 'file_scoped_namespace_declaration':
                walk(c, src, full, outer)
            elif body is not None:
                walk(body, src, full, outer)
        elif t in ('class_declaration', 'struct_declaration', 'interface_declaration', 'enum_declaration', 'record_declaration'):
            nm = c.child_by_field_name('name')
            if nm is None: continue
            simple = text(nm, src)
            prefix = (outer + '.') if outer else ((ns + '.') if ns else '')
            full = prefix + simple
            info = types.setdefault(full, {"members": collections.defaultdict(list), "bases": [], "kind": t})
            by_simple[simple].append(full)
            for bc in c.named_children:
                if bc.type == 'base_list':
                    for b in bc.named_children:
                        bt = re.sub(r'<.*', '', text(b, src)).split('.')[-1].strip()
                        info["bases"].append(bt)
            body = c.child_by_field_name('body')
            if body is None: continue
            if t == 'enum_declaration':
                for m in body.named_children:
                    if m.type == 'enum_member_declaration':
                        info["members"][text(m.child_by_field_name('name'), src)].append((0, 0))
                continue
            for m in body.named_children:
                mt = m.type
                if mt in ('method_declaration', 'constructor_declaration'):
                    n = m.child_by_field_name('name'); name = text(n, src) if mt == 'method_declaration' else '.ctor'
                    info["members"][name].append(param_range(m.child_by_field_name('parameters'), src))
                elif mt in ('property_declaration', 'event_declaration', 'indexer_declaration'):
                    n = m.child_by_field_name('name')
                    info["members"][text(n, src) if n else 'this[]'].append((0, 0))
                elif mt in ('field_declaration', 'event_field_declaration'):
                    for d in m.named_children:
                        if d.type == 'variable_declaration':
                            for v in d.named_children:
                                if v.type == 'variable_declarator':
                                    info["members"][text(v.child_by_field_name('name') or v.named_children[0], src)].append((0, 0))
                elif mt == 'delegate_declaration':
                    n = m.child_by_field_name('name'); info["members"][text(n, src)].append((0, 0))
                elif mt == 'operator_declaration' or mt == 'conversion_operator_declaration':
                    info["members"]['op'].append((0, 0))
            walk(body, src, ns, full)

def index():
    nfiles = 0
    for root in ROOTS:
        for dp, dn, fn in os.walk(root):
            if '/Tests' in dp or '/Samples' in dp: continue
            for f in fn:
                if not f.endswith('.cs'): continue
                src = open(os.path.join(dp, f), 'rb').read()
                # strip preprocessor-only conditionals is unnecessary: tree-sitter keeps both branches
                walk(P.parse(src).root_node, src, '', '')
                nfiles += 1
    return nfiles

def find_member(full, name, argc, seen=None):
    seen = seen or set()
    if full in seen or full not in types: return None
    seen.add(full)
    info = types[full]
    if name in info["members"]:
        return info["members"][name]
    for b in info["bases"]:
        for cand in by_simple.get(b, []):
            r = find_member(cand, name, argc, seen)
            if r is not None: return r
    return None

def resolve_type(full):
    if full in types: return full
    # stubs nest some types; try simple name match in same namespace family
    simple = full.split('.')[-1]
    cands = by_simple.get(simple, [])
    ns = full.rsplit('.', 1)[0]
    for c in cands:
        if c.endswith('.' + simple) and (c.startswith(ns.split('.')[0])): return c
    return cands[0] if cands else None

def main():
    n = index()
    print(f"indexed {n} source files, {len(types)} types")
    bad, ok = [], 0
    for line in open(used_path):
        asm, kind, sym = line.rstrip('\n').split('\t')
        sym = re.sub(r'<[^<>()]*>', '', sym)          # generic args
        if kind == 'NamedType':
            if resolve_type(sym) is None: bad.append(('TYPE', sym))
            else: ok += 1
            continue
        m = re.match(r'^(.*?)\.([A-Za-z_][A-Za-z0-9_]*|\.ctor)(\((.*)\))?$', sym)
        if not m: bad.append(('PARSE', sym)); continue
        tname, member, _, params = m.groups()
        if member == '.ctor' or member == 'ctor': ok += 1; continue
        rt = resolve_type(tname)
        if rt is None: bad.append(('TYPE?', sym)); continue
        argc = 0 if not params else len([p for p in re.split(r',\s*(?![^<>]*>)', params) if p])
        r = find_member(rt, member, argc)
        if r is None:
            bad.append(('MEMBER', sym)); continue
        if kind == 'Method' and not any(lo <= argc <= hi for lo, hi in r):
            bad.append((f'ARITY {argc} vs {sorted(set(r))}', sym)); continue
        ok += 1
    print(f"verified {ok}, problems {len(bad)}")
    for k, s in bad: print(f"  {k:28s} {s}")

main()
