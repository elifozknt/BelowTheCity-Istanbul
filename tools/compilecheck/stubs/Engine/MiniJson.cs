using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace UnityEngine
{
    /// <summary>Tiny reflection JSON with JsonUtility's field rules (public or [SerializeField], no properties).</summary>
    internal static class MiniJson
    {
        private const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static IEnumerable<FieldInfo> Fields(Type t)
        {
            for (var cur = t; cur != null && cur != typeof(object); cur = cur.BaseType)
                foreach (var f in cur.GetFields(F | BindingFlags.DeclaredOnly))
                {
                    if (f.IsNotSerialized || f.IsInitOnly && !f.IsPublic) continue;
                    if (f.IsPublic || f.GetCustomAttribute<SerializeField>() != null) yield return f;
                }
        }

        public static string Serialize(object o, bool pretty) { var sb = new StringBuilder(); Write(sb, o); return sb.ToString(); }

        private static void Write(StringBuilder sb, object o)
        {
            if (o == null) { sb.Append("null"); return; }
            var t = o.GetType();
            if (o is string s) { sb.Append('"').Append(s.Replace("\\", "\\\\").Replace("\"", "\\\"")).Append('"'); return; }
            if (o is bool b) { sb.Append(b ? "true" : "false"); return; }
            if (t.IsEnum) { sb.Append(Convert.ToInt64(o)); return; }
            if (t.IsPrimitive || o is decimal) { sb.Append(Convert.ToString(o, CultureInfo.InvariantCulture)); return; }
            if (o is IList list)
            {
                sb.Append('['); for (int i = 0; i < list.Count; i++) { if (i > 0) sb.Append(','); Write(sb, list[i]); }
                sb.Append(']'); return;
            }
            sb.Append('{'); bool first = true;
            foreach (var f in Fields(t))
            {
                if (!first) sb.Append(','); first = false;
                sb.Append('"').Append(f.Name).Append("\":"); Write(sb, f.GetValue(o));
            }
            sb.Append('}');
        }

        public static object Deserialize(string json, Type t) { int i = 0; return Read(json, ref i, t); }

        public static void Overwrite(string json, object target) { int i = 0; ReadObjectInto(json, ref i, target); }

        private static void Ws(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }

        private static object Read(string s, ref int i, Type t)
        {
            Ws(s, ref i);
            if (s[i] == 'n') { i += 4; return null; }
            if (s[i] == '"') return ReadString(s, ref i);
            if (s[i] == 't') { i += 4; return true; }
            if (s[i] == 'f') { i += 5; return false; }
            if (s[i] == '[')
            {
                Type et = t.IsArray ? t.GetElementType() : t.GetGenericArguments()[0];
                var items = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(et));
                i++; Ws(s, ref i);
                while (s[i] != ']') { items.Add(Read(s, ref i, et)); Ws(s, ref i); if (s[i] == ',') i++; Ws(s, ref i); }
                i++;
                if (!t.IsArray) return items;
                var arr = Array.CreateInstance(et, items.Count); items.CopyTo(arr, 0); return arr;
            }
            if (s[i] == '{')
            {
                var o = Activator.CreateInstance(t, true);
                return ReadObjectInto(s, ref i, o);
            }
            int start = i; while (i < s.Length && "-+.eE0123456789".IndexOf(s[i]) >= 0) i++;
            var num = s.Substring(start, i - start);
            if (t.IsEnum) return Enum.ToObject(t, long.Parse(num, CultureInfo.InvariantCulture));
            return Convert.ChangeType(double.Parse(num, CultureInfo.InvariantCulture), t, CultureInfo.InvariantCulture);
        }

        private static object ReadObjectInto(string s, ref int i, object o)
        {
            var map = new Dictionary<string, FieldInfo>();
            foreach (var f in Fields(o.GetType())) map[f.Name] = f;
            Ws(s, ref i); i++; Ws(s, ref i);
            while (s[i] != '}')
            {
                var key = ReadString(s, ref i); Ws(s, ref i); i++;
                if (map.TryGetValue(key, out var f)) f.SetValue(o, Read(s, ref i, f.FieldType)); else Read(s, ref i, typeof(object));
                Ws(s, ref i); if (s[i] == ',') i++; Ws(s, ref i);
            }
            i++; return o;
        }

        private static string ReadString(string s, ref int i)
        {
            var sb = new StringBuilder(); i++;
            while (s[i] != '"') { if (s[i] == '\\') { i++; } sb.Append(s[i]); i++; }
            i++; return sb.ToString();
        }
    }
}
