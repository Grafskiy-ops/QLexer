using System.Collections.Generic;
using System.Text;

namespace QLexer
{
    public static class AstJsonWriter
    {
        public static string ToJson(AstNode node)
        {
            var sb = new StringBuilder();
            WriteNode(sb, node, 0);
            return sb.ToString();
        }

        private static void WriteNode(StringBuilder sb, AstNode node, int indent)
        {
            string pad = new string(' ', indent * 2);
            string pad2 = new string(' ', (indent + 1) * 2);

            sb.Append(pad).Append("{\n");
            sb.Append(pad2).Append("\"type\": \"").Append(node.NodeType).Append("\"");

            WriteAttributes(sb, node, indent + 1);

            var children = new List<AstNode>(node.Children);
            if (children.Count > 0)
            {
                sb.Append(",\n");
                sb.Append(pad2).Append("\"children\": [\n");
                for (int i = 0; i < children.Count; i++)
                {
                    WriteNode(sb, children[i], indent + 2);
                    if (i < children.Count - 1) sb.Append(",");
                    sb.Append("\n");
                }
                sb.Append(pad2).Append("]");
            }

            sb.Append("\n").Append(pad).Append("}");
        }

        private static void WriteAttributes(StringBuilder sb, AstNode node, int indent)
        {
            string pad = new string(' ', indent * 2);

            switch (node)
            {
                case FlowNode f:
                    sb.Append(",\n").Append(pad).Append("\"name\": \"").Append(Escape(f.Name)).Append("\"");
                    break;

                case CommentNode c:
                    sb.Append(",\n").Append(pad).Append("\"text\": \"").Append(Escape(c.Text)).Append("\"");
                    break;

                case VarDeclNode v:
                    sb.Append(",\n").Append(pad).Append("\"varType\": \"").Append(v.VarType).Append("\"");
                    sb.Append(",\n").Append(pad).Append("\"name\": \"").Append(Escape(v.Name)).Append("\"");
                    break;

                case AssignNode a:
                    sb.Append(",\n").Append(pad).Append("\"name\": \"").Append(Escape(a.Name)).Append("\"");
                    break;

                case ReadNode r:
                    sb.Append(",\n").Append(pad).Append("\"name\": \"").Append(Escape(r.Name)).Append("\"");
                    break;

                case BinaryOpNode b:
                    sb.Append(",\n").Append(pad).Append("\"op\": \"").Append(b.Op).Append("\"");
                    break;

                case CompareNode c:
                    sb.Append(",\n").Append(pad).Append("\"op\": \"").Append(c.Op).Append("\"");
                    break;

                case IdentifierNode i:
                    sb.Append(",\n").Append(pad).Append("\"name\": \"").Append(Escape(i.Name)).Append("\"");
                    break;

                case NumberNode n:
                    sb.Append(",\n").Append(pad).Append("\"value\": ").Append(n.Value);
                    break;

                case StringNode s:
                    sb.Append(",\n").Append(pad).Append("\"value\": \"").Append(Escape(s.Value)).Append("\"");
                    break;
            }
        }

        private static string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}