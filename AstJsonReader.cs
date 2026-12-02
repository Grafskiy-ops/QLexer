using System;
using System.IO;
using System.Text.Json;

namespace QLexer
{
    public static class AstJsonReader
    {
        public static ProgramNode Read(string json)
        {
            using var doc = JsonDocument.Parse(json);
            return (ProgramNode)ParseNode(doc.RootElement);
        }

        private static AstNode ParseNode(JsonElement el)
        {
            string type = el.GetProperty("type").GetString();

            switch (type)
            {
                case "Program":
                    {
                        var p = new ProgramNode();
                        if (el.TryGetProperty("children", out var ch))
                            foreach (var c in ch.EnumerateArray())
                                p.Flows.Add(ParseNode(c));
                        return p;
                    }
                case "Flow":
                    {
                        var f = new FlowNode { Name = el.GetProperty("name").GetString() };
                        if (el.TryGetProperty("children", out var ch))
                            f.Body = ParseNode(ch[0]);
                        return f;
                    }
                case "Block":
                    {
                        var b = new BlockNode();
                        if (el.TryGetProperty("children", out var ch))
                            foreach (var c in ch.EnumerateArray())
                                b.Statements.Add(ParseNode(c));
                        return b;
                    }
                case "VarDecl":
                    {
                        var v = new VarDeclNode
                        {
                            VarType = el.GetProperty("varType").GetString(),
                            Name = el.GetProperty("name").GetString()
                        };
                        if (el.TryGetProperty("children", out var ch))
                            v.Value = ParseNode(ch[0]);
                        return v;
                    }
                case "Assign":
                    {
                        var a = new AssignNode { Name = el.GetProperty("name").GetString() };
                        if (el.TryGetProperty("children", out var ch))
                            a.Value = ParseNode(ch[0]);
                        return a;
                    }
                case "When":
                    {
                        var w = new WhenNode();
                        if (el.TryGetProperty("children", out var ch))
                        {
                            w.Condition = ParseNode(ch[0]);
                            w.Body = ParseNode(ch[1]);
                        }
                        return w;
                    }
                case "Repeat":
                    {
                        var r = new RepeatNode();
                        if (el.TryGetProperty("children", out var ch))
                        {
                            r.Body = ParseNode(ch[0]);
                            r.Condition = ParseNode(ch[1]);
                        }
                        return r;
                    }
                case "Write":
                    {
                        var w = new WriteNode();
                        if (el.TryGetProperty("children", out var ch))
                            w.Args = ParseNode(ch[0]);
                        return w;
                    }
                case "Read":
                    return new ReadNode { Name = el.GetProperty("name").GetString() };
                case "Return":
                    {
                        var r = new ReturnNode();
                        if (el.TryGetProperty("children", out var ch))
                            r.Value = ParseNode(ch[0]);
                        return r;
                    }
                case "Condition":
                    {
                        var c = new ConditionNode();
                        if (el.TryGetProperty("children", out var ch))
                            c.Expr = ParseNode(ch[0]);
                        return c;
                    }
                case "Compare":
                    {
                        var c = new CompareNode { Op = el.GetProperty("op").GetString() };
                        if (el.TryGetProperty("children", out var ch))
                        {
                            c.Left = ParseNode(ch[0]);
                            c.Right = ParseNode(ch[1]);
                        }
                        return c;
                    }
                case "BinaryOp":
                    {
                        var b = new BinaryOpNode { Op = el.GetProperty("op").GetString() };
                        if (el.TryGetProperty("children", out var ch))
                        {
                            b.Left = ParseNode(ch[0]);
                            b.Right = ParseNode(ch[1]);
                        }
                        return b;
                    }
                case "Identifier":
                    return new IdentifierNode { Name = el.GetProperty("name").GetString() };
                case "Number":
                    return new NumberNode { Value = el.GetProperty("value").GetInt32() };
                case "String":
                    return new StringNode { Value = el.GetProperty("value").GetString() };
                case "Comment":
                    return new CommentNode { Text = el.GetProperty("text").GetString() };
                case "ArgumentList":
                    {
                        var a = new ArgumentListNode();
                        if (el.TryGetProperty("children", out var ch))
                            foreach (var c in ch.EnumerateArray())
                                a.Items.Add(ParseNode(c));
                        return a;
                    }
                default:
                    throw new Exception($"Неизвестный тип узла: {type}");
            }
        }
    }
}