// Unity-specific lint on BelowTheCity using Roslyn: fake-null operators on UnityEngine.Object and misspelled/mis-typed Unity messages.
using System; using System.IO; using System.Linq; using System.Collections.Generic;
using Microsoft.CodeAnalysis; using Microsoft.CodeAnalysis.CSharp; using Microsoft.CodeAnalysis.CSharp.Syntax;
class Lint {
  static readonly Dictionary<string,string[]> Messages = new Dictionary<string,string[]> {
    {"Awake",new string[0]},{"Start",new string[0]},{"Update",new string[0]},{"FixedUpdate",new string[0]},{"LateUpdate",new string[0]},
    {"OnEnable",new string[0]},{"OnDisable",new string[0]},{"OnDestroy",new string[0]},{"OnValidate",new string[0]},{"Reset",new string[0]},
    {"OnDrawGizmos",new string[0]},{"OnDrawGizmosSelected",new string[0]},{"OnApplicationQuit",new string[0]},{"OnGUI",new string[0]},
    {"OnApplicationPause",new[]{"bool"}},{"OnApplicationFocus",new[]{"bool"}},
    {"OnTriggerEnter",new[]{"UnityEngine.Collider"}},{"OnTriggerExit",new[]{"UnityEngine.Collider"}},{"OnTriggerStay",new[]{"UnityEngine.Collider"}},
    {"OnCollisionEnter",new[]{"UnityEngine.Collision"}},{"OnCollisionExit",new[]{"UnityEngine.Collision"}},{"OnCollisionStay",new[]{"UnityEngine.Collision"}},
    {"OnControllerColliderHit",new[]{"UnityEngine.ControllerColliderHit"}},{"OnBecameVisible",new string[0]},{"OnBecameInvisible",new string[0]},
  };
  static bool IsUnityObject(ITypeSymbol t) { for (var b = t; b != null; b = b.BaseType) if (b.ToDisplayString() == "UnityEngine.Object") return true; return false; }
  static bool IsBehaviour(INamedTypeSymbol t) { for (var b = t; b != null; b = b.BaseType) if (b.ToDisplayString() == "UnityEngine.MonoBehaviour") return true; return false; }
  static int Main(string[] a) {
    string src = a[0], outDir = a[1], mono = "/usr/lib/mono/4.5/";
    var refs = new[]{"mscorlib.dll","System.dll","System.Core.dll","Microsoft.CSharp.dll"}.Select(f => (MetadataReference)MetadataReference.CreateFromFile(mono + f)).ToList();
    refs.Add(MetadataReference.CreateFromFile(outDir + "/UnityEngine.dll")); refs.Add(MetadataReference.CreateFromFile(outDir + "/UnityEditor.dll"));
    var opts = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: new[]{"UNITY_EDITOR","DEVELOPMENT_BUILD"});
    var trees = Directory.GetFiles(Path.Combine(src, "Scripts"), "*.cs", SearchOption.AllDirectories).Concat(Directory.GetFiles(Path.Combine(src, "Editor"), "*.cs", SearchOption.AllDirectories))
      .Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), opts, f.Replace(src + "/", ""))).ToList();
    var comp = CSharpCompilation.Create("All", trees, refs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    int issues = 0;
    void Report(SyntaxNode n, string kind, string msg) { issues++; var l = n.GetLocation().GetLineSpan(); Console.WriteLine($"{kind}\t{l.Path}:{l.StartLinePosition.Line + 1}\t{msg}"); }
    foreach (var t in trees) {
      var m = comp.GetSemanticModel(t);
      foreach (var n in t.GetRoot().DescendantNodes()) {
        if (n is ConditionalAccessExpressionSyntax ca) {
          var ty = m.GetTypeInfo(ca.Expression).Type;
          if (ty != null && IsUnityObject(ty)) Report(n, "FAKE_NULL_?.", ca.Expression + "?." + " (" + ty.Name + ")");
        }
        if (n is BinaryExpressionSyntax be && be.IsKind(SyntaxKind.CoalesceExpression)) {
          var ty = m.GetTypeInfo(be.Left).Type;
          if (ty != null && IsUnityObject(ty)) Report(n, "FAKE_NULL_??", be.ToString().Replace("\n", " ").Substring(0, Math.Min(90, be.ToString().Length)));
        }
        if (n is AssignmentExpressionSyntax ae && ae.IsKind(SyntaxKind.CoalesceAssignmentExpression)) {
          var ty = m.GetTypeInfo(ae.Left).Type;
          if (ty != null && IsUnityObject(ty)) Report(n, "FAKE_NULL_??=", ae.ToString());
        }
        if (n is IsPatternExpressionSyntax ip && ip.Pattern.ToString().Contains("null")) {
          var ty = m.GetTypeInfo(ip.Expression).Type;
          if (ty != null && IsUnityObject(ty)) Report(n, "FAKE_NULL_is", ip.ToString());
        }
        if (n is MethodDeclarationSyntax md) {
          var sym = m.GetDeclaredSymbol(md); var ct = sym?.ContainingType;
          if (ct == null || !IsBehaviour(ct)) continue;
          foreach (var kv in Messages) {
            if (!string.Equals(kv.Key, sym.Name, StringComparison.OrdinalIgnoreCase)) continue;
            if (kv.Key != sym.Name) { Report(n, "MSG_CASE", ct.Name + "." + sym.Name); continue; }
            var ps = sym.Parameters.Select(p => p.Type.ToDisplayString()).ToArray();
            bool coroutineOk = sym.ReturnsVoid || sym.ReturnType.ToDisplayString() == "System.Collections.IEnumerator";
            if (!coroutineOk || (ps.Length != 0 && !ps.SequenceEqual(kv.Value))) Report(n, "MSG_SIG", ct.Name + "." + sym.Name + "(" + string.Join(",", ps) + ")");
          }
        }
        if (n is InvocationExpressionSyntax inv && inv.Expression.ToString().EndsWith("StartCoroutine")) {
          var arg = inv.ArgumentList.Arguments.FirstOrDefault()?.Expression;
          var at = arg == null ? null : m.GetTypeInfo(arg).Type;
          if (at != null && at.SpecialType == SpecialType.System_String) Report(n, "COROUTINE_STRING", inv.ToString());
        }
      }
    }
    Console.WriteLine($"{issues} findings");
    return 0;
  }
}
