using System;
using System.Collections.Generic;
using System.Text;

namespace QLexer
{
    /// <summary>
    /// Кросс-транслятор: AST → Си.
    /// </summary>
    public class CGenerator
    {
        private readonly StringBuilder _sb = new StringBuilder();
        private readonly Dictionary<string, string> _varTypes = new Dictionary<string, string>();
        private int _indent;

        private void WriteLine(string line)
        {
            _sb.Append(new string(' ', _indent * 4)).AppendLine(line);
        }

        public string Generate(ProgramNode program)
        {
            _sb.AppendLine("#include <stdio.h>");
            _sb.AppendLine("#include <string.h>");
            _sb.AppendLine();

            foreach (var flow in program.Flows)
                GenerateFlow((FlowNode)flow);

            return _sb.ToString();
        }

        private void GenerateFlow(FlowNode flow)
        {
            WriteLine($"int {flow.Name}(void) {{");
            _indent++;
            GenerateBlock((BlockNode)flow.Body);
            // Автоматический return 0 убран, так как он генерируется из AST
            _indent--;
            WriteLine("}");
        }

        private void GenerateBlock(BlockNode block)
        {
            foreach (var stmt in block.Statements)
                GenerateStatement(stmt);
        }

        private void GenerateStatement(AstNode stmt)
        {
            switch (stmt)
            {
                case VarDeclNode v:
                    GenerateVarDecl(v);
                    break;
                case AssignNode a:
                    WriteLine($"{a.Name} = {GenerateExpr(a.Value)};");
                    break;
                case WhenNode w:
                    WriteLine($"if ({GenerateCondition(w.Condition)}) {{");
                    _indent++;
                    GenerateBlock((BlockNode)w.Body);
                    _indent--;
                    WriteLine("}");
                    break;
                case RepeatNode r:
                    WriteLine("do {");
                    _indent++;
                    GenerateBlock((BlockNode)r.Body);
                    _indent--;
                    WriteLine($"}} while (!({GenerateCondition(r.Condition)}));");
                    break;
                case WriteNode wr:
                    GenerateWrite(wr);
                    break;
                case ReadNode rd:
                    GenerateRead(rd);
                    break;
                case ReturnNode ret:
                    WriteLine($"return {GenerateExpr(ret.Value)};");
                    break;
                case CommentNode c:
                    WriteLine($"// {c.Text}");
                    break;
            }
        }

        private void GenerateVarDecl(VarDeclNode v)
        {
            _varTypes[v.Name] = v.VarType;
            string val = GenerateExpr(v.Value);
            if (v.VarType == "text")
                WriteLine($"char {v.Name}[] = {val};");
            else
                WriteLine($"int {v.Name} = {val};");
        }

        private void GenerateWrite(WriteNode w)
        {
            var args = (ArgumentListNode)w.Args;
            string fmt = "";
            var values = new List<string>();

            foreach (var item in args.Items)
            {
                switch (item)
                {
                    case StringNode s:
                        fmt += EscapeString(s.Value);
                        break;
                    case NumberNode n:
                        fmt += "%d";
                        values.Add(n.Value.ToString());
                        break;
                    case IdentifierNode id:
                        if (_varTypes.TryGetValue(id.Name, out var t) && t == "text")
                            fmt += "%s";
                        else
                            fmt += "%d";
                        values.Add(id.Name);
                        break;
                }
            }

            // Добавляем перенос строки в конец каждого write
            fmt += "\\n";

            string argsStr = values.Count > 0 ? ", " + string.Join(", ", values) : "";
            WriteLine($"printf(\"{fmt}\"{argsStr});");
        }

        private void GenerateRead(ReadNode r)
        {
            if (_varTypes.TryGetValue(r.Name, out var t) && t == "text")
                WriteLine($"scanf(\"%s\", {r.Name});");
            else
                WriteLine($"scanf(\"%d\", &{r.Name});");
        }

        private string GenerateExpr(AstNode expr)
        {
            return expr switch
            {
                // Убраны лишние внешние скобки для красоты кода
                BinaryOpNode b => $"{GenerateExpr(b.Left)} {b.Op} {GenerateExpr(b.Right)}",
                IdentifierNode i => i.Name,
                NumberNode n => n.Value.ToString(),
                StringNode s => $"\"{EscapeString(s.Value)}\"",
                _ => throw new Exception($"Неизвестное выражение: {expr.NodeType}")
            };
        }

        private string GenerateCondition(AstNode cond)
        {
            if (cond is ConditionNode c)
                cond = c.Expr;
            if (cond is CompareNode cmp)
                return $"{GenerateExpr(cmp.Left)} {cmp.Op} {GenerateExpr(cmp.Right)}";
            throw new Exception($"Неизвестное условие: {cond.NodeType}");
        }

        private string EscapeString(string s)
        {
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}