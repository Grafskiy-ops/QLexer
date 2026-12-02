namespace QLexer
{
    public class Token
    {
        public TokenType Type { get; }
        public string Attribute { get; }
        public int Line { get; }
        public int Column { get; }

        public Token(TokenType type, string attribute, int line, int column)
        {
            Type = type;
            Attribute = attribute;
            Line = line;
            Column = column;
        }

        public override string ToString()
        {
            return $"Token(тип={Type}, атрибут=\"{Attribute}\", строка={Line}, позиция={Column})";
        }
    }
}