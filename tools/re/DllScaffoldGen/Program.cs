using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Mono.Cecil;

namespace DllScaffoldGen
{
    internal static class Program
    {
        private static readonly HashSet<string> Keywords = new HashSet<string>
        {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
            "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
            "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
            "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
            "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
            "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
            "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
            "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
            "void", "volatile", "while"
        };

        private static readonly Dictionary<string, string> PrimitiveMap = new Dictionary<string, string>
        {
            ["System.Void"] = "void",
            ["System.Boolean"] = "bool",
            ["System.Byte"] = "byte",
            ["System.SByte"] = "sbyte",
            ["System.Int16"] = "short",
            ["System.UInt16"] = "ushort",
            ["System.Int32"] = "int",
            ["System.UInt32"] = "uint",
            ["System.Int64"] = "long",
            ["System.UInt64"] = "ulong",
            ["System.Single"] = "float",
            ["System.Double"] = "double",
            ["System.Decimal"] = "decimal",
            ["System.Char"] = "char",
            ["System.String"] = "string",
            ["System.Object"] = "object",
        };

        private static readonly Dictionary<string, (string op, bool isUnary, bool isConversion)> OperatorMap = new()
        {
            ["op_Equality"] = ("==", false, false),
            ["op_Inequality"] = ("!=", false, false),
            ["op_LessThan"] = ("<", false, false),
            ["op_GreaterThan"] = (">", false, false),
            ["op_LessThanOrEqual"] = ("<=", false, false),
            ["op_GreaterThanOrEqual"] = (">=", false, false),
            ["op_Addition"] = ("+", false, false),
            ["op_Subtraction"] = ("-", false, false),
            ["op_Multiply"] = ("*", false, false),
            ["op_Division"] = ("/", false, false),
            ["op_Modulus"] = ("%", false, false),
            ["op_BitwiseAnd"] = ("&", false, false),
            ["op_BitwiseOr"] = ("|", false, false),
            ["op_ExclusiveOr"] = ("^", false, false),
            ["op_LeftShift"] = ("<<", false, false),
            ["op_RightShift"] = (">>", false, false),
            ["op_UnaryNegation"] = ("-", true, false),
            ["op_UnaryPlus"] = ("+", true, false),
            ["op_LogicalNot"] = ("!", true, false),
            ["op_OnesComplement"] = ("~", true, false),
            ["op_Increment"] = ("++", true, false),
            ["op_Decrement"] = ("--", true, false),
            ["op_True"] = ("true", true, false),
            ["op_False"] = ("false", true, false),
            ["op_Implicit"] = ("implicit", true, true),
            ["op_Explicit"] = ("explicit", true, true),
        };

        private static readonly HashSet<string> SkipAttributeFullNames = new()
        {
            "System.Runtime.CompilerServices.CompilerGeneratedAttribute",
            "System.Diagnostics.DebuggerHiddenAttribute",
            "System.Diagnostics.DebuggerStepThroughAttribute",
            "System.Runtime.CompilerServices.AsyncStateMachineAttribute",
            "System.Runtime.CompilerServices.IteratorStateMachineAttribute",
            "System.Runtime.CompilerServices.ExtensionAttribute",
            "System.Reflection.DefaultMemberAttribute",
            "System.ParamArrayAttribute",
            "System.Runtime.CompilerServices.NullableAttribute",
            "System.Runtime.CompilerServices.NullableContextAttribute",
            "System.Runtime.CompilerServices.RefSafetyRulesAttribute",
            "System.Runtime.CompilerServices.IsReadOnlyAttribute",
            "System.Runtime.CompilerServices.IsByRefLikeAttribute",
            "System.Runtime.CompilerServices.FixedBufferAttribute",
            "System.Runtime.CompilerServices.DynamicAttribute",
            "System.Runtime.CompilerServices.TupleElementNamesAttribute",
            "System.Runtime.CompilerServices.DecimalConstantAttribute",
            "System.Runtime.CompilerServices.IsVolatile",
            "System.Runtime.CompilerServices.AsyncMethodBuilderAttribute",
            "System.ObsoleteAttribute",
            "System.Runtime.InteropServices.OptionalAttribute",
            "System.Runtime.InteropServices.InAttribute",
            "System.Runtime.InteropServices.OutAttribute",
            "System.Runtime.InteropServices.StructLayoutAttribute",
            "System.Runtime.InteropServices.FieldOffsetAttribute",
            "Microsoft.CodeAnalysis.EmbeddedAttribute",
        };

        private static readonly HashSet<string> SafeUnityAndSystemAttrs = new()
        {
            "System.FlagsAttribute",
            "System.NonSerializedAttribute",
            "System.AttributeUsageAttribute",
            "System.ThreadStaticAttribute",
            "UnityEngine.SerializeField",
            "UnityEngine.SerializeReference",
            "UnityEngine.HideInInspector",
            "UnityEngine.ExecuteInEditMode",
            "UnityEngine.ExecuteAlways",
            "UnityEngine.DisallowMultipleComponent",
            "UnityEngine.CreateAssetMenuAttribute",
            "UnityEngine.RequireComponent",
            "UnityEngine.AddComponentMenu",
            "UnityEngine.ContextMenu",
            "UnityEngine.HeaderAttribute",
            "UnityEngine.TooltipAttribute",
            "UnityEngine.RangeAttribute",
            "UnityEngine.SpaceAttribute",
            "UnityEngine.TextAreaAttribute",
            "UnityEngine.MultilineAttribute",
            "UnityEngine.ColorUsageAttribute",
            "UnityEngine.DefaultExecutionOrder",
            "UnityEngine.RuntimeInitializeOnLoadMethodAttribute",
            "UnityEngine.Scripting.PreserveAttribute",
        };

        private static Dictionary<(string asm, string cls, string method), string> _rvaMap = new();
        private static DefaultAssemblyResolver _resolver;

        private static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.Error.WriteLine("Usage: DllScaffoldGen <AssemblyName> <OutSrcDir> [--exclude-crater]");
                return 1;
            }

            string asmName = args[0];
            string outDir = args[1];
            bool excludeCrater = args.Contains("--exclude-crater");

            string root = "/Users/nik/Desktop/AI-Projects/ldoe";
            string dummyPath = Path.Combine(root, "superseded/original_dummy_dlls", asmName + ".dll");
            if (!File.Exists(dummyPath))
            {
                Console.Error.WriteLine($"Dummy DLL not found: {dummyPath}");
                return 2;
            }

            LoadRvaIndex(Path.Combine(root, "decompile/re_index/classes_index.json"), asmName);

            _resolver = new DefaultAssemblyResolver();
            _resolver.AddSearchDirectory(Path.Combine(root, "unity_client/Assets/Plugins"));
            _resolver.AddSearchDirectory(Path.Combine(root, "superseded/original_dummy_dlls"));
            _resolver.AddSearchDirectory(Path.Combine(root, "unity_client/Library/ScriptAssemblies"));
            _resolver.AddSearchDirectory("/Users/nik/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/Resources/Scripting/Managed/UnityEngine");
            _resolver.AddSearchDirectory("/Users/nik/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/Resources/Scripting/NetStandard/ref/2.1.0");
            foreach (var d in Directory.GetDirectories(Path.Combine(root, "unity_client/Library/PackageCache")))
            {
                _resolver.AddSearchDirectory(d);
                string rt = Path.Combine(d, "Runtime");
                if (Directory.Exists(rt)) _resolver.AddSearchDirectory(rt);
            }

            var readerParams = new ReaderParameters { AssemblyResolver = _resolver };
            using var asm = AssemblyDefinition.ReadAssembly(dummyPath, readerParams);

            Directory.CreateDirectory(outDir);
            int filesWritten = 0;
            int typesWritten = 0;

            foreach (var td in asm.MainModule.Types)
            {
                if (ShouldSkipType(td)) continue;
                if (excludeCrater && IsCraterSync(td.FullName)) continue;

                var sb = new StringBuilder();
                sb.AppendLine("// <auto-generated-scaffold from=\"" + asmName + ".dll\" />");
                sb.AppendLine("#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591");
                sb.AppendLine();

                bool hasNs = !string.IsNullOrEmpty(td.Namespace);
                if (hasNs)
                {
                    sb.AppendLine($"namespace {EscapeNamespace(td.Namespace)}");
                    sb.AppendLine("{");
                }

                EmitType(td, sb, hasNs ? "    " : "", asmName, ref typesWritten);

                if (hasNs)
                {
                    sb.AppendLine("}");
                }

                string relDir = hasNs ? Path.Combine(td.Namespace.Split('.')) : "_Global";
                string fileDir = Path.Combine(outDir, relDir);
                Directory.CreateDirectory(fileDir);
                string safeFile = SanitizeFileName(td.Name) + ".cs";
                string fullPath = Path.Combine(fileDir, safeFile);
                if (File.Exists(fullPath))
                {
                    // Never overwrite already-ported files!
                    string existing = File.ReadAllText(fullPath);
                    if (existing.Contains("// PORTED_CLASS:") || existing.Contains("// PORTED_RVA:"))
                    {
                        continue;
                    }
                }
                File.WriteAllText(fullPath, sb.ToString(), new UTF8Encoding(false));
                filesWritten++;
            }

            Console.WriteLine($"[DllScaffoldGen] {asmName}: wrote {filesWritten} files ({typesWritten} types) into {outDir}");
            return 0;
        }

        private static bool IsCraterSync(string fullName)
        {
            return fullName.Contains(".Sync.") ||
                   fullName.StartsWith("Assets.Core.Sync.") ||
                   fullName.StartsWith("Sync.") ||
                   fullName.Contains(".Models.Sync.") ||
                   fullName.Contains(".SyncGlobalMap.") ||
                   fullName.StartsWith("Core.Sync.");
        }

        private static void LoadRvaIndex(string indexPath, string asmFilter)
        {
            if (!File.Exists(indexPath)) return;
            using var doc = JsonDocument.Parse(File.ReadAllText(indexPath));
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                var obj = prop.Value;
                if (!obj.TryGetProperty("asm", out var asmProp) || asmProp.GetString() != asmFilter) continue;
                string cls = obj.GetProperty("cls").GetString() ?? "";
                if (!obj.TryGetProperty("methods", out var methods)) continue;
                foreach (var m in methods.EnumerateArray())
                {
                    long foff = m[0].GetInt64();
                    long vma = foff + 0x4000;
                    string mname = m[2].GetString() ?? "";
                    _rvaMap[(asmFilter, cls, mname)] = $"0x{vma:x}";
                }
            }
        }

        private static string LookupRva(string asmName, TypeDefinition td, string methodName)
        {
            string cls = td.FullName.Replace('/', '.');
            if (_rvaMap.TryGetValue((asmName, cls, methodName), out var rva)) return rva;
            // Also try with slash or declaring type
            if (_rvaMap.TryGetValue((asmName, td.FullName, methodName), out rva)) return rva;
            if (td.DeclaringType != null)
            {
                string declCls = td.DeclaringType.FullName.Replace('/', '.');
                if (_rvaMap.TryGetValue((asmName, declCls, methodName), out rva)) return rva;
            }
            return $"{cls}.{methodName}";
        }

        private static bool ShouldSkipType(TypeDefinition td)
        {
            if (td.Name == "<Module>") return true;
            if (td.Name.StartsWith("<") || td.Name.Contains("<>") || td.Name.Contains("<PrivateImplementationDetails>")) return true;
            if (td.FullName == "Microsoft.CodeAnalysis.EmbeddedAttribute") return true;
            if (td.FullName.StartsWith("System.Runtime.CompilerServices.Nullable")) return true;
            if (td.FullName == "System.Runtime.CompilerServices.RefSafetyRulesAttribute") return true;
            if (td.Name.EndsWith("e__FixedBuffer")) return true;
            return false;
        }

        private static string SanitizeFileName(string name)
        {
            var sb = new StringBuilder(name.Length);
            foreach (char c in name)
            {
                sb.Append(c == '`' ? '_' : (char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' ? c : '_'));
            }
            return sb.ToString();
        }

        private static string EscapeId(string id)
        {
            if (string.IsNullOrEmpty(id)) return "_";
            if (Keywords.Contains(id)) return "@" + id;
            return id;
        }

        private static string EscapeNamespace(string ns)
        {
            return string.Join(".", ns.Split('.').Select(EscapeId));
        }

        private static string StripArity(string name)
        {
            int idx = name.IndexOf('`');
            return idx >= 0 ? name.Substring(0, idx) : name;
        }

        private static string GetTypeAccessibility(TypeDefinition td)
        {
            if (td.IsNested)
            {
                if (td.IsNestedPublic) return "public";
                if (td.IsNestedFamily) return "protected";
                if (td.IsNestedFamilyOrAssembly) return "protected internal";
                if (td.IsNestedFamilyAndAssembly) return "private protected";
                if (td.IsNestedAssembly) return "internal";
                return "private";
            }
            return td.IsPublic ? "public" : "internal";
        }

        private static string GetMemberAccessibility(MethodDefinition m)
        {
            if (m.IsPublic) return "public";
            if (m.IsFamilyOrAssembly) return "protected internal";
            if (m.IsFamilyAndAssembly) return "private protected";
            if (m.IsFamily) return "protected";
            if (m.IsAssembly) return "internal";
            return "private";
        }

        private static string GetFieldAccessibility(FieldDefinition f)
        {
            if (f.IsPublic) return "public";
            if (f.IsFamilyOrAssembly) return "protected internal";
            if (f.IsFamilyAndAssembly) return "private protected";
            if (f.IsFamily) return "protected";
            if (f.IsAssembly) return "internal";
            return "private";
        }

        private static bool HasAttribute(ICustomAttributeProvider p, string fullName)
        {
            return p.HasCustomAttributes && p.CustomAttributes.Any(a => a.AttributeType.FullName == fullName);
        }

        private static void EmitAttributes(ICustomAttributeProvider provider, StringBuilder sb, string indent, string targetPrefix = "")
        {
            if (!provider.HasCustomAttributes) return;
            foreach (var attr in provider.CustomAttributes)
            {
                string fn = attr.AttributeType.FullName;
                if (SkipAttributeFullNames.Contains(fn)) continue;
                if (!SafeUnityAndSystemAttrs.Contains(fn)) continue;
                var args = new List<string>();
                bool ok = true;
                foreach (var ca in attr.ConstructorArguments)
                {
                    string v = FormatAttrArg(ca, out bool argOk);
                    if (!argOk) { ok = false; break; }
                    args.Add(v);
                }
                if (!ok) continue;
                foreach (var na in attr.Properties)
                {
                    string v = FormatAttrArg(na.Argument, out bool argOk);
                    if (!argOk) { ok = false; break; }
                    args.Add($"{EscapeId(na.Name)} = {v}");
                }
                if (!ok) continue;
                foreach (var nf in attr.Fields)
                {
                    string v = FormatAttrArg(nf.Argument, out bool argOk);
                    if (!argOk) { ok = false; break; }
                    args.Add($"{EscapeId(nf.Name)} = {v}");
                }
                if (!ok) continue;
                string attrType = FormatTypeRef(attr.AttributeType);
                string argStr = args.Count > 0 ? $"({string.Join(", ", args)})" : "";
                sb.AppendLine($"{indent}[{targetPrefix}{attrType}{argStr}]");
            }
        }

        private static string FormatAttrArg(CustomAttributeArgument arg, out bool ok)
        {
            ok = true;
            if (arg.Value == null) return "null";
            if (arg.Value is TypeReference tr)
            {
                return $"typeof({FormatTypeRef(tr, openGenericIfGenericDef: true)})";
            }
            if (arg.Value is CustomAttributeArgument[] arr)
            {
                ok = false;
                return "";
            }
            if (arg.Type.Resolve() is { IsEnum: true } enumTd)
            {
                return $"({FormatTypeRef(arg.Type)})({Convert.ToInt64(arg.Value)})";
            }
            return FormatLiteral(arg.Value, arg.Type);
        }

        private static string FormatLiteral(object val, TypeReference type)
        {
            if (val == null) return "null";
            if (val is bool b) return b ? "true" : "false";
            if (val is string s) return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t").Replace("\0", "\\0") + "\"";
            if (val is char c) return $"'\\u{(int)c:x4}'";
            if (val is float f)
            {
                if (float.IsNaN(f)) return "float.NaN";
                if (float.IsPositiveInfinity(f)) return "float.PositiveInfinity";
                if (float.IsNegativeInfinity(f)) return "float.NegativeInfinity";
                return f.ToString("R", CultureInfo.InvariantCulture) + "f";
            }
            if (val is double d)
            {
                if (double.IsNaN(d)) return "double.NaN";
                if (double.IsPositiveInfinity(d)) return "double.PositiveInfinity";
                if (double.IsNegativeInfinity(d)) return "double.NegativeInfinity";
                return d.ToString("R", CultureInfo.InvariantCulture) + "d";
            }
            if (val is long l) return l == long.MinValue ? "long.MinValue" : l.ToString(CultureInfo.InvariantCulture) + "L";
            if (val is ulong ul) return ul.ToString(CultureInfo.InvariantCulture) + "UL";
            if (val is uint ui) return ui.ToString(CultureInfo.InvariantCulture) + "U";
            if (val is int i) return i == int.MinValue ? "int.MinValue" : i.ToString(CultureInfo.InvariantCulture);
            if (val is short sh) return $"((short){sh})";
            if (val is ushort ush) return $"((ushort){ush})";
            if (val is byte by) return $"((byte){by})";
            if (val is sbyte sby) return $"((sbyte){sby})";
            return Convert.ToString(val, CultureInfo.InvariantCulture) ?? "default";
        }

        private static string FormatTypeRef(TypeReference tr, bool openGenericIfGenericDef = false)
        {
            if (tr == null) return "object";
            if (tr is ByReferenceType byRef) return FormatTypeRef(byRef.ElementType);
            if (tr is PointerType ptr) return FormatTypeRef(ptr.ElementType) + "*";
            if (tr is PinnedType pin) return FormatTypeRef(pin.ElementType);
            if (tr is RequiredModifierType req) return FormatTypeRef(req.ElementType);
            if (tr is OptionalModifierType opt) return FormatTypeRef(opt.ElementType);
            if (tr is GenericParameter gp) return EscapeId(gp.Name);
            if (tr is ArrayType arr)
            {
                string elem = FormatTypeRef(arr.ElementType);
                string commas = new string(',', Math.Max(0, arr.Rank - 1));
                return $"{elem}[{commas}]";
            }
            if (tr is GenericInstanceType git)
            {
                return FormatGenericInstance(git);
            }
            if (PrimitiveMap.TryGetValue(tr.FullName, out string prim))
            {
                return prim;
            }
            string full = BuildNestedTypePath(tr, null, openGenericIfGenericDef);
            return "global::" + full;
        }

        private static string FormatGenericInstance(GenericInstanceType git)
        {
            var args = git.GenericArguments.ToList();
            string full = BuildNestedTypePath(git.ElementType, args, false);
            return "global::" + full;
        }

        private static string BuildNestedTypePath(TypeReference tr, List<TypeReference> allGenArgs, bool openGeneric)
        {
            var chain = new List<TypeReference>();
            for (var cur = tr; cur != null; cur = cur.DeclaringType)
            {
                chain.Add(cur);
            }
            chain.Reverse();

            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(chain[0].Namespace))
            {
                sb.Append(EscapeNamespace(chain[0].Namespace));
                sb.Append('.');
            }

            int argCursor = 0;
            for (int i = 0; i < chain.Count; i++)
            {
                if (i > 0) sb.Append('.');
                var part = chain[i];
                string rawName = part.Name;
                int arity = 0;
                int tick = rawName.IndexOf('`');
                if (tick >= 0)
                {
                    int.TryParse(rawName.Substring(tick + 1), out arity);
                    rawName = rawName.Substring(0, tick);
                }
                sb.Append(EscapeId(rawName));
                if (arity > 0)
                {
                    if (allGenArgs != null && argCursor + arity <= allGenArgs.Count)
                    {
                        var slice = allGenArgs.GetRange(argCursor, arity);
                        argCursor += arity;
                        sb.Append('<');
                        sb.Append(string.Join(", ", slice.Select(a => FormatTypeRef(a))));
                        sb.Append('>');
                    }
                    else if (openGeneric)
                    {
                        sb.Append('<');
                        sb.Append(new string(',', arity - 1));
                        sb.Append('>');
                    }
                    else if (part.HasGenericParameters)
                    {
                        int ownStart = part.GenericParameters.Count - arity;
                        var slice = part.GenericParameters.Skip(Math.Max(0, ownStart)).Take(arity);
                        sb.Append('<');
                        sb.Append(string.Join(", ", slice.Select(g => EscapeId(g.Name))));
                        sb.Append('>');
                    }
                }
            }
            return sb.ToString();
        }

        private static List<GenericParameter> GetOwnGenericParameters(TypeDefinition td)
        {
            int declCount = td.DeclaringType != null ? td.DeclaringType.GenericParameters.Count : 0;
            return td.GenericParameters.Skip(declCount).ToList();
        }

        private static string FormatGenericParamDecl(List<GenericParameter> gps, bool allowVariance)
        {
            if (gps.Count == 0) return "";
            return "<" + string.Join(", ", gps.Select(gp =>
            {
                string varPrefix = "";
                if (allowVariance)
                {
                    if (gp.IsCovariant) varPrefix = "out ";
                    else if (gp.IsContravariant) varPrefix = "in ";
                }
                return varPrefix + EscapeId(gp.Name);
            })) + ">";
        }

        private static string FormatGenericConstraints(List<GenericParameter> gps)
        {
            var clauses = new List<string>();
            foreach (var gp in gps)
            {
                var parts = new List<string>();
                if (gp.HasNotNullableValueTypeConstraint)
                {
                    parts.Add("struct");
                }
                else
                {
                    if (gp.HasReferenceTypeConstraint) parts.Add("class");
                    foreach (var c in gp.Constraints)
                    {
                        if (c.ConstraintType.FullName == "System.ValueType") continue;
                        parts.Add(FormatTypeRef(c.ConstraintType));
                    }
                    if (gp.HasDefaultConstructorConstraint) parts.Add("new()");
                }
                if (parts.Count > 0)
                {
                    clauses.Add($"where {EscapeId(gp.Name)} : {string.Join(", ", parts)}");
                }
            }
            return clauses.Count > 0 ? " " + string.Join(" ", clauses) : "";
        }

        private static void EmitType(TypeDefinition td, StringBuilder sb, string indent, string asmName, ref int typesWritten)
        {
            typesWritten++;
            string acc = GetTypeAccessibility(td);
            var ownGps = GetOwnGenericParameters(td);

            // Enum
            if (td.IsEnum)
            {
                EmitAttributes(td, sb, indent);
                var valField = td.Fields.FirstOrDefault(f => f.Name == "value__");
                string under = valField != null ? FormatTypeRef(valField.FieldType) : "int";
                string underClause = under != "int" ? $" : {under}" : "";
                sb.AppendLine($"{indent}{acc} enum {EscapeId(StripArity(td.Name))}{underClause}");
                sb.AppendLine($"{indent}{{");
                foreach (var f in td.Fields.Where(f => f.IsStatic && f.HasConstant))
                {
                    sb.AppendLine($"{indent}    {EscapeId(f.Name)} = {Convert.ToString(f.Constant, CultureInfo.InvariantCulture)},");
                }
                sb.AppendLine($"{indent}}}");
                return;
            }

            // Delegate
            if (td.BaseType != null && td.BaseType.FullName == "System.MulticastDelegate")
            {
                EmitAttributes(td, sb, indent);
                var invoke = td.Methods.FirstOrDefault(m => m.Name == "Invoke");
                if (invoke != null)
                {
                    string ret = FormatTypeRef(invoke.ReturnType);
                    string gpDecl = FormatGenericParamDecl(ownGps, allowVariance: true);
                    string pStr = FormatParameters(invoke, isExtension: false);
                    string constr = FormatGenericConstraints(ownGps);
                    sb.AppendLine($"{indent}{acc} delegate {ret} {EscapeId(StripArity(td.Name))}{gpDecl}({pStr}){constr};");
                }
                return;
            }

            if (td.IsSerializable && !td.IsInterface)
            {
                sb.AppendLine($"{indent}[global::System.Serializable]");
            }
            EmitAttributes(td, sb, indent);

            string kind;
            string mods = "";
            if (td.IsInterface)
            {
                kind = "interface";
            }
            else if (td.IsValueType)
            {
                bool isRo = HasAttribute(td, "System.Runtime.CompilerServices.IsReadOnlyAttribute");
                bool isRef = HasAttribute(td, "System.Runtime.CompilerServices.IsByRefLikeAttribute");
                mods = (isRo ? "readonly " : "") + (isRef ? "ref " : "");
                kind = "struct";
            }
            else
            {
                bool isStatic = td.IsAbstract && td.IsSealed && (td.BaseType == null || td.BaseType.FullName == "System.Object") && !td.HasInterfaces;
                if (isStatic) mods = "static ";
                else if (td.IsAbstract) mods = "abstract ";
                else if (td.IsSealed) mods = "sealed ";
                kind = "class";
            }

            string gpDeclType = FormatGenericParamDecl(ownGps, allowVariance: td.IsInterface);
            bool typeHasPtr = td.Fields.Any(f => TypeContainsPointer(f.FieldType) || HasAttribute(f, "System.Runtime.CompilerServices.FixedBufferAttribute")) || td.Methods.Any(MethodContainsPointer);
            string unsafeMod = typeHasPtr ? "unsafe " : "";
            var bases = new List<string>();
            if (!td.IsInterface && !td.IsValueType && td.BaseType != null && td.BaseType.FullName != "System.Object")
            {
                bases.Add(FormatTypeRef(td.BaseType));
            }
            if (td.HasInterfaces)
            {
                foreach (var iface in td.Interfaces)
                {
                    bases.Add(FormatTypeRef(iface.InterfaceType));
                }
            }
            string baseClause = bases.Count > 0 ? " : " + string.Join(", ", bases) : "";
            string constrType = FormatGenericConstraints(ownGps);

            sb.AppendLine($"{indent}{acc} {unsafeMod}{mods}{kind} {EscapeId(StripArity(td.Name))}{gpDeclType}{baseClause}{constrType}");
            sb.AppendLine($"{indent}{{");
            string mIndent = indent + "    ";

            // Nested types first
            if (td.HasNestedTypes)
            {
                foreach (var nt in td.NestedTypes)
                {
                    if (ShouldSkipType(nt)) continue;
                    EmitType(nt, sb, mIndent, asmName, ref typesWritten);
                    sb.AppendLine();
                }
            }

            // Detect auto-property backing fields and field-like event backing fields
            var backingFieldToProp = new Dictionary<string, PropertyDefinition>();
            var autoPropFields = new HashSet<string>();
            var fieldLikeEvents = new HashSet<string>();

            var fieldByName = td.Fields.ToDictionary(f => f.Name, f => f);
            foreach (var p in td.Properties)
            {
                string bf = $"<{p.Name}>k__BackingField";
                if (fieldByName.ContainsKey(bf))
                {
                    backingFieldToProp[bf] = p;
                    autoPropFields.Add(bf);
                }
            }
            foreach (var ev in td.Events)
            {
                if (fieldByName.TryGetValue(ev.Name, out var ef) && ef.FieldType.FullName == ev.EventType.FullName)
                {
                    fieldLikeEvents.Add(ev.Name);
                }
            }

            // Emit fields (excluding auto-prop and field-like event backing fields)
            foreach (var f in td.Fields)
            {
                if (autoPropFields.Contains(f.Name)) continue;
                if (fieldLikeEvents.Contains(f.Name)) continue;
                if (f.Name.StartsWith("<") || f.Name.Contains("$")) continue;

                EmitAttributes(f, sb, mIndent);
                string facc = GetFieldAccessibility(f);
                var fixedAttr = f.HasCustomAttributes
                    ? f.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == "System.Runtime.CompilerServices.FixedBufferAttribute")
                    : null;
                if (fixedAttr != null && fixedAttr.ConstructorArguments.Count == 2 && fixedAttr.ConstructorArguments[0].Value is TypeReference fixedElemType)
                {
                    int fixedLen = Convert.ToInt32(fixedAttr.ConstructorArguments[1].Value, CultureInfo.InvariantCulture);
                    sb.AppendLine($"{mIndent}{facc} fixed {FormatTypeRef(fixedElemType)} {EscapeId(f.Name)}[{fixedLen}];");
                    continue;
                }
                string ft = FormatTypeRef(f.FieldType);
                if (f.IsLiteral && f.HasConstant)
                {
                    string lit = FormatConstValue(f);
                    sb.AppendLine($"{mIndent}{facc} const {ft} {EscapeId(f.Name)} = {lit};");
                }
                else
                {
                    string fmods = (f.IsStatic ? "static " : "") + (f.IsInitOnly ? "readonly " : "");
                    sb.AppendLine($"{mIndent}{facc} {fmods}{ft} {EscapeId(f.Name)};");
                }
            }

            // Collect property & event accessor methods so we don't emit them twice
            var accessorMethods = new HashSet<MethodDefinition>();

            // Emit events
            foreach (var ev in td.Events)
            {
                if (ev.AddMethod != null) accessorMethods.Add(ev.AddMethod);
                if (ev.RemoveMethod != null) accessorMethods.Add(ev.RemoveMethod);
                if (ev.InvokeMethod != null) accessorMethods.Add(ev.InvokeMethod);

                var mRef = ev.AddMethod ?? ev.RemoveMethod;
                if (mRef == null) continue;
                string evType = FormatTypeRef(ev.EventType);
                bool isExplicit = mRef.HasOverrides;

                if (td.IsInterface)
                {
                    sb.AppendLine($"{mIndent}event {evType} {EscapeId(ev.Name)};");
                }
                else if (isExplicit)
                {
                    string explicitPrefix = FormatExplicitInterfaceName(mRef, ev.Name);
                    string rvaAdd = LookupRva(asmName, td, mRef.Name);
                    sb.AppendLine($"{mIndent}event {evType} {explicitPrefix} {{ add => throw new global::System.NotImplementedException(\"RVA {rvaAdd}\"); remove => throw new global::System.NotImplementedException(\"RVA {rvaAdd}\"); }}");
                }
                else if (fieldLikeEvents.Contains(ev.Name) || mRef.IsAbstract)
                {
                    string eacc = GetMemberAccessibility(mRef);
                    string emods = FormatVirtualMods(mRef, td);
                    sb.AppendLine($"{mIndent}{eacc} {emods}event {evType} {EscapeId(ev.Name)};");
                }
                else
                {
                    string eacc = GetMemberAccessibility(mRef);
                    string emods = FormatVirtualMods(mRef, td);
                    string rvaAdd = LookupRva(asmName, td, mRef.Name);
                    sb.AppendLine($"{mIndent}{eacc} {emods}event {evType} {EscapeId(ev.Name)} {{ add => throw new global::System.NotImplementedException(\"RVA {rvaAdd}\"); remove => throw new global::System.NotImplementedException(\"RVA {rvaAdd}\"); }}");
                }
            }

            // Emit properties & indexers
            foreach (var prop in td.Properties)
            {
                if (prop.GetMethod != null) accessorMethods.Add(prop.GetMethod);
                if (prop.SetMethod != null) accessorMethods.Add(prop.SetMethod);

                var mRef = prop.GetMethod ?? prop.SetMethod;
                if (mRef == null) continue;

                bool isIndexer = prop.HasParameters;
                bool isExplicit = mRef.HasOverrides;
                string pt = FormatTypeRef(prop.PropertyType);
                bool isRoStruct = td.IsValueType && HasAttribute(td, "System.Runtime.CompilerServices.IsReadOnlyAttribute");
                bool isInitSetter = prop.SetMethod != null && prop.SetMethod.ReturnType is RequiredModifierType rmt && rmt.ModifierType.FullName == "System.Runtime.CompilerServices.IsExternalInit";
                bool isAuto = !isIndexer && !isExplicit && prop.GetMethod != null && autoPropFields.Contains($"<{prop.Name}>k__BackingField") && !mRef.IsAbstract && !(isRoStruct && prop.SetMethod != null && !isInitSetter);

                if (isAuto && fieldByName.TryGetValue($"<{prop.Name}>k__BackingField", out var bf))
                {
                    EmitAttributes(bf, sb, mIndent, "field: ");
                }

                string propNamePart;
                if (isIndexer)
                {
                    var pList = string.Join(", ", prop.Parameters.Select(p => $"{FormatTypeRef(p.ParameterType)} {EscapeId(p.Name)}"));
                    propNamePart = isExplicit ? $"{FormatExplicitInterfacePrefix(mRef)}this[{pList}]" : $"this[{pList}]";
                }
                else
                {
                    propNamePart = isExplicit ? FormatExplicitInterfaceName(mRef, prop.Name) : EscapeId(prop.Name);
                }

                if (td.IsInterface)
                {
                    string g = prop.GetMethod != null ? " get;" : "";
                    string s = prop.SetMethod != null ? " set;" : "";
                    sb.AppendLine($"{mIndent}{pt} {propNamePart} {{{g}{s} }}");
                    continue;
                }

                string pacc = isExplicit ? "" : GetBestAccessibility(prop.GetMethod, prop.SetMethod) + " ";
                string pmods = isExplicit ? "" : FormatVirtualMods(mRef, td);

                if (isAuto)
                {
                    string g = "";
                    string s = "";
                    string topAcc = GetBestAccessibility(prop.GetMethod, prop.SetMethod);
                    if (prop.GetMethod != null)
                    {
                        string ga = GetMemberAccessibility(prop.GetMethod);
                        g = (ga != topAcc ? $" {ga}" : "") + " get;";
                    }
                    if (prop.SetMethod != null)
                    {
                        string sa = GetMemberAccessibility(prop.SetMethod);
                        string kw = isInitSetter ? "init;" : "set;";
                        s = (sa != topAcc ? $" {sa}" : "") + " " + kw;
                    }
                    sb.AppendLine($"{mIndent}{pacc}{pmods}{pt} {propNamePart} {{{g}{s} }}");
                }
                else if (mRef.IsAbstract)
                {
                    string g = prop.GetMethod != null ? " get;" : "";
                    string s = prop.SetMethod != null ? " set;" : "";
                    sb.AppendLine($"{mIndent}{pacc}{pmods}{pt} {propNamePart} {{{g}{s} }}");
                }
                else
                {
                    string topAcc = isExplicit ? "" : GetBestAccessibility(prop.GetMethod, prop.SetMethod);
                    sb.AppendLine($"{mIndent}{pacc}{pmods}{pt} {propNamePart}");
                    sb.AppendLine($"{mIndent}{{");
                    if (prop.GetMethod != null)
                    {
                        string ga = (!isExplicit && GetMemberAccessibility(prop.GetMethod) != topAcc) ? GetMemberAccessibility(prop.GetMethod) + " " : "";
                        string rva = LookupRva(asmName, td, prop.GetMethod.Name);
                        sb.AppendLine($"{mIndent}    {ga}get => throw new global::System.NotImplementedException(\"RVA {rva}\");");
                    }
                    if (prop.SetMethod != null)
                    {
                        string sa = (!isExplicit && GetMemberAccessibility(prop.SetMethod) != topAcc) ? GetMemberAccessibility(prop.SetMethod) + " " : "";
                        string rva = LookupRva(asmName, td, prop.SetMethod.Name);
                        sb.AppendLine($"{mIndent}    {sa}set => throw new global::System.NotImplementedException(\"RVA {rva}\");");
                    }
                    sb.AppendLine($"{mIndent}}}");
                }
            }

            // Emit constructors & methods
            var presentOpSigs = new HashSet<string>(
                td.Methods.Where(x => x.IsSpecialName && OperatorMap.ContainsKey(x.Name))
                    .Select(x => x.Name + "|" + string.Join(",", x.Parameters.Select(p => p.ParameterType.FullName))));

            foreach (var m in td.Methods)
            {
                if (accessorMethods.Contains(m)) continue;
                if (m.Name.StartsWith("<") || m.Name.Contains("$")) continue;
                if (m.Name == ".cctor") continue; // skip static constructor in scaffold

                if (m.Name == ".ctor")
                {
                    if (td.IsValueType && !m.HasParameters) continue;
                    string cacc = GetMemberAccessibility(m);
                    string pStr = FormatParameters(m, isExtension: false);
                    string baseCall = BuildBaseCtorCall(td);
                    string rva = LookupRva(asmName, td, ".ctor");
                    sb.AppendLine($"{mIndent}{cacc} {EscapeId(StripArity(td.Name))}({pStr}){baseCall} {{ throw new global::System.NotImplementedException(\"RVA {rva}\"); }}");
                    continue;
                }

                // Finalizer
                if (m.Name == "Finalize" && m.IsFamily && !m.HasParameters && m.ReturnType.FullName == "System.Void")
                {
                    continue;
                }

                // Operators
                if (m.IsSpecialName && OperatorMap.TryGetValue(m.Name, out var opInfo))
                {
                    string pStr = FormatParameters(m, isExtension: false);
                    string rva = LookupRva(asmName, td, m.Name);
                    string opSig = opInfo.isConversion
                        ? $"public static {opInfo.op} operator {FormatTypeRef(m.ReturnType)}({pStr})"
                        : $"public static {FormatTypeRef(m.ReturnType)} operator {opInfo.op}({pStr})";
                    sb.AppendLine($"{mIndent}{opSig} => throw new global::System.NotImplementedException(\"RVA {rva}\");");
                    if (!opInfo.isConversion)
                    {
                        string pairName = m.Name switch
                        {
                            "op_Equality" => "op_Inequality",
                            "op_Inequality" => "op_Equality",
                            "op_LessThan" => "op_GreaterThan",
                            "op_GreaterThan" => "op_LessThan",
                            "op_LessThanOrEqual" => "op_GreaterThanOrEqual",
                            "op_GreaterThanOrEqual" => "op_LessThanOrEqual",
                            "op_True" => "op_False",
                            "op_False" => "op_True",
                            _ => null
                        };
                        if (pairName != null)
                        {
                            string sigKey = pairName + "|" + string.Join(",", m.Parameters.Select(p => p.ParameterType.FullName));
                            if (presentOpSigs.Add(sigKey))
                            {
                                string pairOp = OperatorMap[pairName].op;
                                sb.AppendLine($"{mIndent}public static {FormatTypeRef(m.ReturnType)} operator {pairOp}({pStr}) => throw new global::System.NotImplementedException(\"RVA {rva}\");");
                            }
                        }
                    }
                    continue;
                }

                if (m.IsSpecialName) continue;

                bool isExt = HasAttribute(m, "System.Runtime.CompilerServices.ExtensionAttribute");
                bool isExplicit = m.HasOverrides;
                string ret = FormatTypeRef(m.ReturnType);
                string gpDeclM = m.HasGenericParameters ? FormatGenericParamDecl(m.GenericParameters.ToList(), allowVariance: false) : "";
                string constrM = m.HasGenericParameters && !isExplicit && !IsOverrideMethod(m, td) ? FormatGenericConstraints(m.GenericParameters.ToList()) : "";
                string pStrM = FormatParameters(m, isExtension: isExt);

                if (td.IsInterface)
                {
                    sb.AppendLine($"{mIndent}{ret} {EscapeId(m.Name)}{gpDeclM}({pStrM}){constrM};");
                    continue;
                }

                string rvaM = LookupRva(asmName, td, m.Name);
                if (isExplicit)
                {
                    string explicitName = FormatExplicitInterfaceName(m, m.Name);
                    sb.AppendLine($"{mIndent}{ret} {explicitName}{gpDeclM}({pStrM}) => throw new global::System.NotImplementedException(\"RVA {rvaM}\");");
                }
                else
                {
                    string macc = GetMemberAccessibility(m);
                    string mmods = FormatVirtualMods(m, td);
                    if (m.IsAbstract)
                    {
                        sb.AppendLine($"{mIndent}{macc} {mmods}{ret} {EscapeId(m.Name)}{gpDeclM}({pStrM}){constrM};");
                    }
                    else
                    {
                        sb.AppendLine($"{mIndent}{macc} {mmods}{ret} {EscapeId(m.Name)}{gpDeclM}({pStrM}){constrM} => throw new global::System.NotImplementedException(\"RVA {rvaM}\");");
                    }
                }
            }

            // Synthesize default constructor forwarding to base if class has no ctors and base has no parameterless ctor
            if (!td.IsInterface && !td.IsValueType && !(td.IsAbstract && td.IsSealed) && !td.Methods.Any(m => m.Name == ".ctor" && !m.IsStatic))
            {
                string synthBase = BuildBaseCtorCall(td);
                if (!string.IsNullOrEmpty(synthBase))
                {
                    sb.AppendLine($"{mIndent}protected {EscapeId(StripArity(td.Name))}(){synthBase} {{ throw new global::System.NotImplementedException(\"IL2CPP stripped ctor\"); }}");
                }
            }

            // Synthesize explicit stubs for any IL2CPP-stripped interface members on non-abstract types
            if (!td.IsInterface && !td.IsAbstract && td.HasInterfaces)
            {
                EmitMissingInterfaceMembers(td, sb, mIndent);
            }

            sb.AppendLine($"{indent}}}");
        }

        private static bool TypeContainsPointer(TypeReference tr)
        {
            if (tr == null) return false;
            if (tr is PointerType) return true;
            if (tr is TypeSpecification ts) return TypeContainsPointer(ts.ElementType);
            return false;
        }

        private static bool MethodContainsPointer(MethodDefinition m)
        {
            if (TypeContainsPointer(m.ReturnType)) return true;
            return m.Parameters.Any(p => TypeContainsPointer(p.ParameterType));
        }

        private static void EmitMissingInterfaceMembers(TypeDefinition td, StringBuilder sb, string mIndent)
        {
            // Collect all public/explicit method signatures on td and its base class chain
            var implemented = new HashSet<string>();
            for (TypeDefinition cur = td; cur != null; )
            {
                foreach (var m in cur.Methods)
                {
                    if (m.IsStatic) continue;
                    if (m.IsPublic)
                    {
                        implemented.Add(m.Name + "/" + m.GenericParameters.Count + "/" + m.Parameters.Count + "/" + m.ReturnType.Name);
                    }
                    foreach (var ov in m.Overrides)
                    {
                        implemented.Add("EXPLICIT:" + ov.DeclaringType.FullName + "." + ov.Name + "/" + ov.GenericParameters.Count + "/" + ov.Parameters.Count);
                    }
                }
                try { cur = cur.BaseType?.Resolve(); } catch { break; }
            }

            var visitedIfaces = new HashSet<string>();
            var queue = new Queue<(TypeReference ifaceRef, Dictionary<string, TypeReference> genMap)>();
            foreach (var ii in td.Interfaces)
            {
                queue.Enqueue((ii.InterfaceType, new Dictionary<string, TypeReference>()));
            }
            // Also skip interfaces already implemented by base class (if base is non-abstract concrete)
            var baseIfaces = new HashSet<string>();
            try
            {
                for (var b = td.BaseType?.Resolve(); b != null; b = b.BaseType?.Resolve())
                {
                    if (!b.IsAbstract)
                    {
                        foreach (var bi in b.Interfaces) baseIfaces.Add(bi.InterfaceType.FullName);
                    }
                }
            }
            catch { }

            while (queue.Count > 0)
            {
                var (ifaceRef, parentMap) = queue.Dequeue();
                var resolvedRef = SubstituteGen(ifaceRef, parentMap);
                if (!visitedIfaces.Add(resolvedRef.FullName)) continue;
                if (baseIfaces.Contains(resolvedRef.FullName)) continue;

                TypeDefinition ifaceTd;
                try { ifaceTd = resolvedRef.Resolve(); } catch { continue; }
                if (ifaceTd == null || !ifaceTd.IsInterface) continue;

                var genMap = new Dictionary<string, TypeReference>(parentMap);
                if (resolvedRef is GenericInstanceType git)
                {
                    for (int i = 0; i < Math.Min(ifaceTd.GenericParameters.Count, git.GenericArguments.Count); i++)
                    {
                        genMap[ifaceTd.GenericParameters[i].Name] = git.GenericArguments[i];
                    }
                }

                foreach (var sub in ifaceTd.Interfaces)
                {
                    queue.Enqueue((sub.InterfaceType, genMap));
                }

                string ifaceTypeStr = FormatTypeRef(resolvedRef);
                var accessorSkip = new HashSet<MethodDefinition>();
                foreach (var prop in ifaceTd.Properties)
                {
                    if (prop.GetMethod != null) accessorSkip.Add(prop.GetMethod);
                    if (prop.SetMethod != null) accessorSkip.Add(prop.SetMethod);
                    bool needGet = prop.GetMethod != null && !IsMethodImpl(implemented, resolvedRef, prop.GetMethod, genMap);
                    bool needSet = prop.SetMethod != null && !IsMethodImpl(implemented, resolvedRef, prop.SetMethod, genMap);
                    if (!needGet && !needSet) continue;
                    string pt = FormatTypeRef(SubstituteGen(prop.PropertyType, genMap));
                    if (prop.HasParameters)
                    {
                        var pList = string.Join(", ", prop.Parameters.Select((p, idx) => $"{FormatTypeRef(SubstituteGen(p.ParameterType, genMap))} {(string.IsNullOrEmpty(p.Name) ? $"p{idx}" : EscapeId(p.Name))}"));
                        sb.AppendLine($"{mIndent}{pt} {ifaceTypeStr}.this[{pList}] {{ {(prop.GetMethod != null ? "get => throw new global::System.NotImplementedException(\"IL2CPP stripped\"); " : "")}{(prop.SetMethod != null ? "set => throw new global::System.NotImplementedException(\"IL2CPP stripped\"); " : "")}}}");
                    }
                    else
                    {
                        sb.AppendLine($"{mIndent}{pt} {ifaceTypeStr}.{EscapeId(prop.Name)} {{ {(prop.GetMethod != null ? "get => throw new global::System.NotImplementedException(\"IL2CPP stripped\"); " : "")}{(prop.SetMethod != null ? "set => throw new global::System.NotImplementedException(\"IL2CPP stripped\"); " : "")}}}");
                    }
                }
                foreach (var ev in ifaceTd.Events)
                {
                    if (ev.AddMethod != null) accessorSkip.Add(ev.AddMethod);
                    if (ev.RemoveMethod != null) accessorSkip.Add(ev.RemoveMethod);
                    if (ev.AddMethod != null && !IsMethodImpl(implemented, resolvedRef, ev.AddMethod, genMap))
                    {
                        string et = FormatTypeRef(SubstituteGen(ev.EventType, genMap));
                        sb.AppendLine($"{mIndent}event {et} {ifaceTypeStr}.{EscapeId(ev.Name)} {{ add => throw new global::System.NotImplementedException(\"IL2CPP stripped\"); remove => throw new global::System.NotImplementedException(\"IL2CPP stripped\"); }}");
                    }
                }
                foreach (var m in ifaceTd.Methods)
                {
                    if (accessorSkip.Contains(m) || m.IsSpecialName) continue;
                    if (IsMethodImpl(implemented, resolvedRef, m, genMap)) continue;
                    string ret = FormatTypeRef(SubstituteGen(m.ReturnType, genMap));
                    string gpDecl = m.HasGenericParameters ? FormatGenericParamDecl(m.GenericParameters.ToList(), allowVariance: false) : "";
                    var pList = string.Join(", ", m.Parameters.Select((p, idx) =>
                    {
                        string pmod = p.ParameterType is ByReferenceType ? (p.IsOut ? "out " : (p.IsIn && HasAttribute(p, "System.Runtime.CompilerServices.IsReadOnlyAttribute") ? "in " : "ref ")) : "";
                        return $"{pmod}{FormatTypeRef(SubstituteGen(p.ParameterType, genMap))} {(string.IsNullOrEmpty(p.Name) ? $"p{idx}" : EscapeId(p.Name))}";
                    }));
                    sb.AppendLine($"{mIndent}{ret} {ifaceTypeStr}.{EscapeId(m.Name)}{gpDecl}({pList}) => throw new global::System.NotImplementedException(\"IL2CPP stripped\");");
                }
            }
        }

        private static bool IsMethodImpl(HashSet<string> implemented, TypeReference ifaceRef, MethodDefinition m, Dictionary<string, TypeReference> genMap)
        {
            var subRet = SubstituteGen(m.ReturnType, genMap);
            if (implemented.Contains(m.Name + "/" + m.GenericParameters.Count + "/" + m.Parameters.Count + "/" + subRet.Name)) return true;
            if (implemented.Contains("EXPLICIT:" + ifaceRef.FullName + "." + m.Name + "/" + m.GenericParameters.Count + "/" + m.Parameters.Count)) return true;
            return false;
        }

        private static string FormatConstValue(FieldDefinition f)
        {
            if (f.FieldType.Resolve() is { IsEnum: true })
            {
                return $"({FormatTypeRef(f.FieldType)})({Convert.ToInt64(f.Constant)})";
            }
            return FormatLiteral(f.Constant, f.FieldType);
        }

        private static string FormatExplicitInterfacePrefix(MethodDefinition m)
        {
            if (!m.HasOverrides) return "";
            var ov = m.Overrides[0];
            return FormatTypeRef(ov.DeclaringType) + ".";
        }

        private static string FormatExplicitInterfaceName(MethodDefinition m, string memberName)
        {
            if (!m.HasOverrides) return EscapeId(memberName);
            var ov = m.Overrides[0];
            string shortName = memberName;
            int lastDot = shortName.LastIndexOf('.');
            if (lastDot >= 0) shortName = shortName.Substring(lastDot + 1);
            return FormatTypeRef(ov.DeclaringType) + "." + EscapeId(shortName);
        }

        private static string GetBestAccessibility(MethodDefinition a, MethodDefinition b)
        {
            int Rank(MethodDefinition m)
            {
                if (m == null) return -1;
                if (m.IsPublic) return 5;
                if (m.IsFamilyOrAssembly) return 4;
                if (m.IsFamily) return 3;
                if (m.IsAssembly) return 2;
                if (m.IsFamilyAndAssembly) return 1;
                return 0;
            }
            var best = Rank(a) >= Rank(b) ? a : b;
            return GetMemberAccessibility(best);
        }

        private static bool IsOverrideMethod(MethodDefinition m, TypeDefinition td)
        {
            if (m.IsStatic || !m.IsVirtual) return false;
            if (m.IsNewSlot) return false;
            return true;
        }

        private static string FormatVirtualMods(MethodDefinition m, TypeDefinition td)
        {
            if (m.IsStatic) return "static ";
            if (m.IsAbstract) return "abstract ";
            if (m.IsVirtual)
            {
                if (!m.IsNewSlot)
                {
                    return m.IsFinal ? "sealed override " : "override ";
                }
                if (!m.IsFinal && !td.IsSealed && !td.IsValueType)
                {
                    return "virtual ";
                }
            }
            return "";
        }

        private static string BuildBaseCtorCall(TypeDefinition td)
        {
            if (td.IsValueType || td.BaseType == null || td.BaseType.FullName == "System.Object") return "";
            try
            {
                var baseTd = td.BaseType.Resolve();
                if (baseTd == null) return "";
                var ctors = baseTd.Methods.Where(m => m.Name == ".ctor" && !m.IsStatic && !m.IsPrivate).ToList();
                if (ctors.Any(c => !c.HasParameters)) return "";
                var chosen = ctors.OrderBy(c => c.Parameters.Count).FirstOrDefault();
                if (chosen == null) return "";
                // Map generic arguments if BaseType is GenericInstanceType
                var genMap = new Dictionary<string, TypeReference>();
                if (td.BaseType is GenericInstanceType git)
                {
                    for (int i = 0; i < Math.Min(baseTd.GenericParameters.Count, git.GenericArguments.Count); i++)
                    {
                        genMap[baseTd.GenericParameters[i].Name] = git.GenericArguments[i];
                    }
                }
                var defaults = chosen.Parameters.Select(p =>
                {
                    var pt = SubstituteGen(p.ParameterType, genMap);
                    string mod = p.IsOut ? "out " : (p.ParameterType is ByReferenceType && !p.IsIn ? "ref " : "");
                    return $"({FormatTypeRef(pt)})default";
                });
                return $" : base({string.Join(", ", defaults)})";
            }
            catch
            {
                return "";
            }
        }

        private static TypeReference SubstituteGen(TypeReference tr, Dictionary<string, TypeReference> map)
        {
            if (tr is GenericParameter gp && map.TryGetValue(gp.Name, out var sub)) return sub;
            if (tr is GenericInstanceType git)
            {
                var ng = new GenericInstanceType(git.ElementType);
                foreach (var a in git.GenericArguments) ng.GenericArguments.Add(SubstituteGen(a, map));
                return ng;
            }
            if (tr is ArrayType arr) return new ArrayType(SubstituteGen(arr.ElementType, map), arr.Rank);
            if (tr is ByReferenceType br) return new ByReferenceType(SubstituteGen(br.ElementType, map));
            return tr;
        }

        private static string FormatParameters(MethodDefinition m, bool isExtension)
        {
            var list = new List<string>();
            for (int i = 0; i < m.Parameters.Count; i++)
            {
                var p = m.Parameters[i];
                var sb = new StringBuilder();
                if (i == 0 && isExtension) sb.Append("this ");
                if (HasAttribute(p, "System.ParamArrayAttribute")) sb.Append("params ");
                if (p.ParameterType is ByReferenceType)
                {
                    if (p.IsOut) sb.Append("out ");
                    else if (p.IsIn && HasAttribute(p, "System.Runtime.CompilerServices.IsReadOnlyAttribute")) sb.Append("in ");
                    else sb.Append("ref ");
                }
                sb.Append(FormatTypeRef(p.ParameterType));
                sb.Append(' ');
                string pname = string.IsNullOrEmpty(p.Name) ? $"p{i}" : EscapeId(p.Name);
                sb.Append(pname);
                if (p.IsOptional && p.HasConstant)
                {
                    if (p.Constant == null)
                    {
                        sb.Append(" = default");
                    }
                    else if (p.ParameterType.Resolve() is { IsEnum: true })
                    {
                        sb.Append($" = ({FormatTypeRef(p.ParameterType)})({Convert.ToInt64(p.Constant)})");
                    }
                    else
                    {
                        sb.Append(" = " + FormatLiteral(p.Constant, p.ParameterType));
                    }
                }
                list.Add(sb.ToString());
            }
            return string.Join(", ", list);
        }
    }
}
