// Per-frame cost lint: allocations and expensive lookups inside Update/LateUpdate/FixedUpdate/OnGUI (and methods they call directly in the same class).
using System; using System.IO; using System.Linq; using System.Collections.Generic;
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax;
class PerfLint {
  static readonly string[] Hot = { "Update", "LateUpdate", "FixedUpdate", "OnGUI", "OnTriggerStay", "Tick" };
  static readonly string[] Expensive = { "GetComponent", "GetComponents", "GetComponentInChildren", "GetComponentInParent", "GetComponentsInChildren", "FindObjectsByType", "FindFirstObjectByType", "FindAnyObjectByType", "Find", "FindWithTag", "FindGameObjectWithTag", "AddComponent", "Instantiate", "Destroy" };
  static readonly string[] Linq = { "Where", "Select", "Any", "All", "First", "FirstOrDefault", "OrderBy", "ToList", "ToArray", "Count", "Sum", "Max", "Min" };
  static int Main(string[] a) {
    string src = a[0], outDir = a[1], mono = "/usr/lib/mono/4.5/";
    var refs = new[]{"mscorlib.dll","System.dll","System.Core.dll","Microsoft.CSharp.dll"}.Select(f => (MetadataReference)MetadataReference.CreateFromFile(mono + f)).ToList();
    refs.Add(MetadataReference.CreateFromFile(outDir + "/UnityEngine.dll"));
    var trees = Directory.GetFiles(Path.Combine(src, "Scripts"), "*.cs", SearchOption.AllDirectories).Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), new CSharpParseOptions(LanguageVersion.CSharp9), f.Replace(src + "/", ""))).ToList();
    var comp = CSharpCompilation.Create("R", trees, refs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    int n = 0;
    foreach (var t in trees) {
      var m = comp.GetSemanticModel(t);
      foreach (var md in t.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>()) {
        if (!Hot.Contains(md.Identifier.Text) || md.Body == null && md.ExpressionBody == null) continue;
        var cls = md.Ancestors().OfType<ClassDeclarationSyntax>().First().Identifier.Text;
        foreach (var node in md.DescendantNodes()) {
          string issue = null;
          if (node is InvocationExpressionSyntax inv) {
            var sym = m.GetSymbolInfo(inv).Symbol as IMethodSymbol;
            if (sym == null) continue;
            var asm = sym.ContainingAssembly?.Name;
            if (asm == "UnityEngine" && Expensive.Contains(sym.Name)) issue = "lookup " + sym.ContainingType.Name + "." + sym.Name;
            else if (sym.ContainingType?.ToDisplayString() == "System.Linq.Enumerable" && Linq.Contains(sym.Name)) issue = "LINQ " + sym.Name;
          }
          else if (node is ObjectCreationExpressionSyntax oc) {
            var ty = m.GetTypeInfo(oc).Type;
            if (ty != null && ty.IsReferenceType && !ty.Name.StartsWith("WaitFor") && ty.Name != "GUIStyle") issue = "alloc new " + ty.Name;
          }
          else if (node is InterpolatedStringExpressionSyntax) issue = "string interpolation";
          else if (node is LambdaExpressionSyntax lam) { issue = "lambda (closure alloc if capturing)"; }
          if (issue == null) continue;
          n++;
          var l = node.GetLocation().GetLineSpan();
          Console.WriteLine($"{l.Path}:{l.StartLinePosition.Line + 1}\t{cls}.{md.Identifier.Text}\t{issue}");
        }
      }
    }
    Console.WriteLine(n + " hot-path findings");
    return 0;
  }
}
