import sys, glob, re, os
import tree_sitter_c_sharp as tscs
from tree_sitter import Language, Parser
P = Parser(Language(tscs.language()))
root = sys.argv[1]
files = glob.glob(root + '/**/*.cs', recursive=True)
bad = 0
def walk(n, out):
    if n.type == 'ERROR' or n.is_missing: out.append(n)
    for c in n.children: walk(c, out)
for f in files:
    src = open(f, 'rb').read()
    t = P.parse(src); errs = []; walk(t.root_node, errs)
    if errs:
        bad += 1
        for e in errs[:3]: print(f"{f}:{e.start_point[0]+1}: {e.type} {src[e.start_byte:e.end_byte][:60]!r}")
    # class name == file name for MonoBehaviour/SO
    name = os.path.basename(f)[:-3]
    s = src.decode('utf8')
    if re.search(r'class\s+\w+\s*:\s*(MonoBehaviour|ScriptableObject|PersistentSingleton|GameEventChannel)', s) and not re.search(r'class\s+' + name + r'\b', s):
        print(f"{f}: class/file name mismatch"); bad += 1
print(f"{len(files)} files, {bad} with problems")
