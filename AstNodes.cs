using System.Collections.Generic;

namespace QLexer
{
    // ===== Программные =====

    public class ProgramNode : AstNode
    {
        public override string NodeType => "Program";
        public List<AstNode> Flows { get; } = new List<AstNode>();
        public override IEnumerable<AstNode> Children => Flows;
    }

    public class FlowNode : AstNode
    {
        public override string NodeType => "Flow";
        public string Name { get; set; }
        public AstNode Body { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get { if (Body != null) yield return Body; }
        }
    }

    // ===== Служебные =====

    public class BlockNode : AstNode
    {
        public override string NodeType => "Block";
        public List<AstNode> Statements { get; } = new List<AstNode>();
        public override IEnumerable<AstNode> Children => Statements;
    }

    public class CommentNode : AstNode
    {
        public override string NodeType => "Comment";
        public string Text { get; set; }
        public override IEnumerable<AstNode> Children => new AstNode[0];
    }

    public class ConditionNode : AstNode
    {
        public override string NodeType => "Condition";
        public AstNode Expr { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get { if (Expr != null) yield return Expr; }
        }
    }

    public class ArgumentListNode : AstNode
    {
        public override string NodeType => "ArgumentList";
        public List<AstNode> Items { get; } = new List<AstNode>();
        public override IEnumerable<AstNode> Children => Items;
    }

    // ===== Операторы =====

    public class VarDeclNode : AstNode
    {
        public override string NodeType => "VarDecl";
        public string VarType { get; set; }   // "num" | "text"
        public string Name { get; set; }
        public AstNode Value { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get { if (Value != null) yield return Value; }
        }
    }

    public class AssignNode : AstNode
    {
        public override string NodeType => "Assign";
        public string Name { get; set; }
        public AstNode Value { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get { if (Value != null) yield return Value; }
        }
    }

    public class WhenNode : AstNode
    {
        public override string NodeType => "When";
        public AstNode Condition { get; set; }
        public AstNode Body { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get
            {
                if (Condition != null) yield return Condition;
                if (Body != null) yield return Body;
            }
        }
    }

    public class RepeatNode : AstNode
    {
        public override string NodeType => "Repeat";
        public AstNode Body { get; set; }
        public AstNode Condition { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get
            {
                if (Body != null) yield return Body;
                if (Condition != null) yield return Condition;
            }
        }
    }

    public class WriteNode : AstNode
    {
        public override string NodeType => "Write";
        public AstNode Args { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get { if (Args != null) yield return Args; }
        }
    }

    public class ReadNode : AstNode
    {
        public override string NodeType => "Read";
        public string Name { get; set; }
        public override IEnumerable<AstNode> Children => new AstNode[0];
    }

    public class ReturnNode : AstNode
    {
        public override string NodeType => "Return";
        public AstNode Value { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get { if (Value != null) yield return Value; }
        }
    }

    // ===== Выражения =====

    public class BinaryOpNode : AstNode
    {
        public override string NodeType => "BinaryOp";
        public string Op { get; set; }        // + - * /
        public AstNode Left { get; set; }
        public AstNode Right { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get
            {
                if (Left != null) yield return Left;
                if (Right != null) yield return Right;
            }
        }
    }

    public class CompareNode : AstNode
    {
        public override string NodeType => "Compare";
        public string Op { get; set; }        // > < >= <= == !=
        public AstNode Left { get; set; }
        public AstNode Right { get; set; }
        public override IEnumerable<AstNode> Children
        {
            get
            {
                if (Left != null) yield return Left;
                if (Right != null) yield return Right;
            }
        }
    }

    public class IdentifierNode : AstNode
    {
        public override string NodeType => "Identifier";
        public string Name { get; set; }
        public override IEnumerable<AstNode> Children => new AstNode[0];
    }

    public class NumberNode : AstNode
    {
        public override string NodeType => "Number";
        public int Value { get; set; }
        public override IEnumerable<AstNode> Children => new AstNode[0];
    }

    public class StringNode : AstNode
    {
        public override string NodeType => "String";
        public string Value { get; set; }
        public override IEnumerable<AstNode> Children => new AstNode[0];
    }
}