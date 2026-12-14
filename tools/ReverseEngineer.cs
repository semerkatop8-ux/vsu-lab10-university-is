// Шаг 7. Обратное проектирование: строит диаграмму классов (Mermaid) по скомпилированной сборке через Reflection.
// Использование: ReverseEngineer.exe bin\UniversityIS.exe docs\reverse_class_diagram.md
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

public static class ReverseEngineer
{
    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static int Main(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("usage: ReverseEngineer <assembly> <output.md>"); return 1; }
        Assembly asm = Assembly.LoadFrom(args[0]);
        Type[] types = asm.GetTypes().Where(t => t.Namespace == "UniversityIS" && !t.IsNested && t.Name != "Program").OrderBy(t => t.Name).ToArray();
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("# Диаграмма классов, полученная обратным проектированием");
        sb.AppendLine();
        sb.AppendLine("Сгенерировано автоматически программой `tools/ReverseEngineer.cs` по сборке `bin/UniversityIS.exe` (System.Reflection).");
        sb.AppendLine();
        sb.AppendLine("```mermaid");
        sb.AppendLine("classDiagram");
        HashSet<string> rel = new HashSet<string>();
        foreach (Type t in types)
        {
            if (t.IsEnum)
            {
                sb.AppendLine("  class " + t.Name + " {");
                sb.AppendLine("    <<enumeration>>");
                foreach (string n in Enum.GetNames(t)) sb.AppendLine("    " + n);
                sb.AppendLine("  }");
                continue;
            }
            sb.AppendLine("  class " + t.Name + " {");
            if (t.IsAbstract) sb.AppendLine("    <<abstract>>");
            foreach (FieldInfo f in t.GetFields(All).Where(f => !f.Name.Contains("<")))
            {
                Type elem = ElementType(f.FieldType);
                if (elem != null && types.Contains(elem))
                {
                    bool many = elem != f.FieldType;
                    rel.Add(string.Format("  {0} --> \"{1}\" {2} : {3}", t.Name, many ? "*" : "0..1", elem.Name, f.Name));
                    continue;
                }
                sb.AppendLine("    " + Vis(f.IsPublic, f.IsFamily) + f.Name + " : " + TypeName(f.FieldType) + (f.IsStatic ? "$" : ""));
            }
            foreach (MethodInfo m in t.GetMethods(All).Where(m => !m.IsSpecialName && m.DeclaringType == t && !m.Name.Contains("<")))
            {
                string ps = string.Join(", ", m.GetParameters().Select(p => p.Name + ": " + TypeName(p.ParameterType)).ToArray());
                sb.AppendLine("    " + Vis(m.IsPublic, m.IsFamily) + m.Name + "(" + ps + ") " + TypeName(m.ReturnType) + (m.IsAbstract ? "*" : "") + (m.IsStatic ? "$" : ""));
            }
            sb.AppendLine("  }");
            if (t.BaseType != null && types.Contains(t.BaseType)) rel.Add("  " + t.BaseType.Name + " <|-- " + t.Name);
        }
        foreach (string r in rel.OrderBy(x => x)) sb.AppendLine(r);
        sb.AppendLine("```");
        File.WriteAllText(args[1], sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine("Классов: " + types.Length + ", связей: " + rel.Count + " -> " + args[1]);
        return 0;
    }

    static Type ElementType(Type t)
    {
        if (t.IsGenericType && t.GetGenericArguments().Length == 1 && typeof(System.Collections.IEnumerable).IsAssignableFrom(t)) return t.GetGenericArguments()[0];
        return t.IsClass && t != typeof(string) ? t : null;
    }

    static string Vis(bool pub, bool prot) { return pub ? "+" : (prot ? "#" : "-"); }

    static string TypeName(Type t)
    {
        if (t == typeof(int)) return "int";
        if (t == typeof(float)) return "float";
        if (t == typeof(string)) return "string";
        if (t == typeof(void)) return "void";
        if (t == typeof(bool)) return "bool";
        if (t.IsGenericType) return t.Name.Substring(0, t.Name.IndexOf('`')) + "~" + string.Join(",", t.GetGenericArguments().Select(TypeName).ToArray()) + "~";
        return t.Name;
    }
}
