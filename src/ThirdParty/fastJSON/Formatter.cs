// PORTED_CLASS: fastJSON.Formatter
using System.Text;

namespace fastJSON
{
    public static class Formatter
    {
        // PORTED_RVA: 0x9581d88
        public static string Indent = "    ";

        // PORTED_RVA: 0x9581a1c
        public static void AppendIndent(StringBuilder sb, int count)
        {
            for (; count > 0; --count)
            {
                sb.Append(Indent);
            }
        }

        // PORTED_RVA: 0x9581aa8
        public static string PrettyPrint(string input)
        {
            StringBuilder output = new StringBuilder();
            int depth = 0;
            int len = input.Length;
            char[] chars = input.ToCharArray();
            for (int i = 0; i < len; ++i)
            {
                char ch = chars[i];
                if (ch == '"')
                {
                    bool str = true;
                    while (str)
                    {
                        output.Append(ch);
                        ch = chars[++i];
                        if (ch == '\\')
                        {
                            output.Append(ch);
                            ch = chars[++i];
                        }
                        else if (ch == '"')
                        {
                            str = false;
                        }
                    }
                }

                switch (ch)
                {
                    case '{':
                    case '[':
                        output.Append(ch);
                        output.AppendLine();
                        AppendIndent(output, ++depth);
                        break;
                    case '}':
                    case ']':
                        output.AppendLine();
                        AppendIndent(output, --depth);
                        output.Append(ch);
                        break;
                    case ',':
                        output.Append(ch);
                        output.AppendLine();
                        AppendIndent(output, depth);
                        break;
                    case ':':
                        output.Append(" : ");
                        break;
                    default:
                        if (!char.IsWhiteSpace(ch))
                        {
                            output.Append(ch);
                        }
                        break;
                }
            }

            return output.ToString();
        }
    }
}
