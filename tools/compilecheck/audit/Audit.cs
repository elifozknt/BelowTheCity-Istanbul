// Lists every symbol from the Unity API stubs that BelowTheCity code actually references (Roslyn semantic model).
using System; using System.IO; using System.Linq; using System.Collections.Generic;
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax;
class Audit {
  static int Main(string[] a) {
    string src = a[0]; string outDir = a[1]; string mono = "/usr/lib/mono/4.5/";
    var baseRefs = new[]{"mscorlib.dll","System.dll","System.Core.dll","Microsoft.CSharp.dll"}.Select(f => MetadataReference.CreateFromFile(mono + f)).ToList();
    var eng = MetadataReference.CreateFromFile(outDir + "/UnityEngine.dll"); var ed = MetadataReference.CreateFromFile(outDir + "/UnityEditor.dll");
    var opts = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: new[]{"UNITY_EDITOR","DEVELOPMENT_BUILD"});
    var used = new SortedSet<string>();
    foreach (var (dir, refs) in new[]{ ("Scripts", new List<MetadataReference>{eng, ed}), ("Editor", new List<MetadataReference>{eng, ed, MetadataReference.CreateFromFile(outDir+"/BelowTheCity.Runtime.dll")}) }) {
      var trees = Directory.GetFiles(Path.Combine(src, dir), "*.cs", SearchOption.AllDirectories).Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), opts, f)).ToList();
      var comp = CSharpCompilation.Create(dir, trees, baseRefs.Concat(refs), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
      foreach (var d in comp.GetDiagnostics().Where(x => x.Severity == DiagnosticSeverity.Error)) Console.Error.WriteLine(d);
      foreach (var t in trees) {
        var m = comp.GetSemanticModel(t);
        foreach (var n in t.GetRoot().DescendantNodes()) {
          if (!(n is IdentifierNameSyntax || n is GenericNameSyntax)) continue;
          var s = m.GetSymbolInfo(n).Symbol ?? m.GetSymbolInfo(n).CandidateSymbols.FirstOrDefault();
          if (s == null) continue;
          var asm = s.ContainingAssembly?.Name;
          if (asm != "UnityEngine" && asm != "UnityEditor") continue;
          if (s is INamespaceSymbol) continue;
          if (s is IMethodSymbol ms && ms.ReducedFrom != null) s = ms.ReducedFrom;
          if (s is IMethodSymbol ms2 && ms2.OriginalDefinition != null) s = ms2.OriginalDefinition;
          string kind = s.Kind.ToString();
          string name = s is INamedTypeSymbol ? s.ToDisplayString() : s.ContainingType?.ToDisplayString() + "." + s.Name + (s is IMethodSymbol mm ? "(" + string.Join(", ", mm.Parameters.Select(p => p.Type.ToDisplayString())) + ")" : "");
          used.Add(asm + "\t" + kind + "\t" + name);
        }
      }
    }
    File.WriteAllLines(Path.Combine(outDir, "used_api.tsv"), used);
    Console.WriteLine(used.Count + " distinct API symbols used");
    return 0;
  }
}
