using System;
using System.Collections.Generic;
using System.Linq;

namespace QLexer
{
    public class Parser
    {
        private readonly List<Token> _tokens;
        private int _pos;

        public Parser(List<Token> tokens)
        {
            _tokens = tokens
                .Where(t => t.Type != TokenType.Whitespace && t.Type != TokenType.NewLine)
                .ToList();
            _pos = 0;
        }

        private Token Current()
        {
            return _pos < _tokens.Count ? _tokens[_pos] : null;
        }

        private Token Advance()
        {
            return _tokens[_pos++];
        }

        private bool Check(TokenType type, string attr = null)
        {
            var t = Current();
            if (t == null) return false;
            if (t.Type != type) return false;
            if (attr != null && t.Attribute != attr) return false;
            return true;
        }

        private Token Expect(TokenType type, string attr = null)
        {
            var t = Current();
            if (t == null || t.Type != type || (attr != null && t.Attribute != attr))
            {
                string expected = attr ?? type.ToString();
                string actual = t == null ? "конец файла" : $"{t.Type} \"{t.Attribute}\"";
                throw new Exception($"Ожидалось {expected}, получено {actual} (строка {t?.Line}, поз {t?.Column})");
            }
            return Advance();
        }

        public ProgramNode ParseProgram()
        {
            var program = new ProgramNode();
            while (Current() != null)
            {
                program.Flows.Add(ParseFlow());
            }
            return program;
        }

        private FlowNode ParseFlow()
        {
            Expect(TokenType.Keyword, "flow");
            var name = Expect(TokenType.Identifier).Attribute;
            var body = ParseBlock(stopKeywords: new[] { "end" });
            Expect(TokenType.Keyword, "end");

            return new FlowNode { Name = name, Body = body };
        }

        private BlockNode ParseBlock(string[] stopKeywords)
        {
            var block = new BlockNode();
            while (true)
            {
                var t = Current();
                if (t == null) break;
                if (t.Type == TokenType.Keyword && stopKeywords.Contains(t.Attribute))
                    break;
                block.Statements.Add(ParseStatement());
            }
            return block;
        }

        private AstNode ParseStatement()
        {
            var t = Current();
            if (t == null)
                throw new Exception("Неожиданный конец файла");

            if (t.Type == TokenType.Comment)
            {
                Advance();
                return new CommentNode { Text = t.Attribute };
            }

            if (t.Type == TokenType.Keyword && (t.Attribute == "num" || t.Attribute == "text"))
            {
                return ParseVarDecl();
            }

            if (t.Type == TokenType.Keyword && t.Attribute == "when")
                return ParseWhen();

            if (t.Type == TokenType.Keyword && t.Attribute == "repeat")
                return ParseRepeat();

            if (t.Type == TokenType.Keyword && t.Attribute == "write")
                return ParseWrite();

            if (t.Type == TokenType.Keyword && t.Attribute == "read")
                return ParseRead();

            if (t.Type == TokenType.Keyword && t.Attribute == "return")
                return ParseReturn();

            if (t.Type == TokenType.Identifier)
                return ParseAssign();

            throw new Exception($"Неожиданная лексема: {t.Type} \"{t.Attribute}\" (строка {t.Line}, поз {t.Column})");
        }

        private VarDeclNode ParseVarDecl()
        {
            var typeTok = Advance();
            var name = Expect(TokenType.Identifier).Attribute;
            Expect(TokenType.AssignOperator, "<-");
            var value = ParseExpression();
            return new VarDeclNode { VarType = typeTok.Attribute, Name = name, Value = value };
        }

        private AssignNode ParseAssign()
        {
            var name = Expect(TokenType.Identifier).Attribute;
            Expect(TokenType.AssignOperator, "<-");
            var value = ParseExpression();
            return new AssignNode { Name = name, Value = value };
        }

        private WhenNode ParseWhen()
        {
            Expect(TokenType.Keyword, "when");
            Expect(TokenType.Delimiter, "(");
            var cond = ParseCondition();
            Expect(TokenType.Delimiter, ")");
            var body = ParseBlock(stopKeywords: new[] { "end" });
            Expect(TokenType.Keyword, "end");
            return new WhenNode { Condition = cond, Body = body };
        }

        private RepeatNode ParseRepeat()
        {
            Expect(TokenType.Keyword, "repeat");
            var body = ParseBlock(stopKeywords: new[] { "until" });
            Expect(TokenType.Keyword, "until");
            Expect(TokenType.Delimiter, "(");
            var cond = ParseCondition();
            Expect(TokenType.Delimiter, ")");
            return new RepeatNode { Body = body, Condition = cond };
        }

        private WriteNode ParseWrite()
        {
            Expect(TokenType.Keyword, "write");
            var args = new ArgumentListNode();
            args.Items.Add(ParseExpression());
            while (Check(TokenType.Delimiter, ","))
            {
                Advance();
                args.Items.Add(ParseExpression());
            }
            return new WriteNode { Args = args };
        }

        private ReadNode ParseRead()
        {
            Expect(TokenType.Keyword, "read");
            var name = Expect(TokenType.Identifier).Attribute;
            return new ReadNode { Name = name };
        }

        private ReturnNode ParseReturn()
        {
            Expect(TokenType.Keyword, "return");
            var value = ParseExpression();
            return new ReturnNode { Value = value };
        }


        private ConditionNode ParseCondition()
        {
            var left = ParseExpression();
            var opTok = Expect(TokenType.CompareOperator);
            var right = ParseExpression();

            var cmp = new CompareNode { Op = opTok.Attribute, Left = left, Right = right };
            return new ConditionNode { Expr = cmp };
        }

        private AstNode ParseExpression()
        {
            var left = ParseTerm();
            while (Check(TokenType.ArithmeticOperator, "+") || Check(TokenType.ArithmeticOperator, "-"))
            {
                var op = Advance().Attribute;
                var right = ParseTerm();
                left = new BinaryOpNode { Op = op, Left = left, Right = right };
            }
            return left;
        }

        private AstNode ParseTerm()
        {
            var left = ParseFactor();
            while (Check(TokenType.ArithmeticOperator, "*") || Check(TokenType.ArithmeticOperator, "/"))
            {
                var op = Advance().Attribute;
                var right = ParseFactor();
                left = new BinaryOpNode { Op = op, Left = left, Right = right };
            }
            return left;
        }

        private AstNode ParseFactor()
        {
            var t = Current();
            if (t == null)
                throw new Exception("Ожидалось выражение, получен конец файла");

            if (t.Type == TokenType.Identifier)
            {
                Advance();
                return new IdentifierNode { Name = t.Attribute };
            }

            if (t.Type == TokenType.NumberLiteral)
            {
                Advance();
                return new NumberNode { Value = int.Parse(t.Attribute) };
            }

            if (t.Type == TokenType.StringLiteral)
            {
                Advance();
                // Убираем кавычки
                string s = t.Attribute;
                if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"')
                    s = s.Substring(1, s.Length - 2);
                return new StringNode { Value = s };
            }

            if (t.Type == TokenType.Delimiter && t.Attribute == "(")
            {
                Advance();
                var expr = ParseExpression();
                Expect(TokenType.Delimiter, ")");
                return expr;
            }

            throw new Exception($"Ожидалось выражение, получено {t.Type} \"{t.Attribute}\" (строка {t.Line}, поз {t.Column})");
        }
    }
}