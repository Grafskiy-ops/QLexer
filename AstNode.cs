using System.Collections.Generic;

namespace QLexer
{
    /// <summary>
    /// Базовый класс узла AST.
    /// </summary>
    public abstract class AstNode
    {
        /// <summary>Имя типа узла (Program, Flow, VarDecl, ...).</summary>
        public abstract string NodeType { get; }

        /// <summary>Атрибуты узла (имя, значение, операция и т.п.).</summary>
        public Dictionary<string, object> Attributes { get; } = new Dictionary<string, object>();

        /// <summary>Потомки узла (для сериализации).</summary>
        public abstract IEnumerable<AstNode> Children { get; }
    }
}