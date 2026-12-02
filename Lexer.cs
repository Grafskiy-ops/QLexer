using System;
using System.Collections.Generic;
using System.Text;

namespace QLexer
{
    public class Lexer
    {
        // ===== Таблицы ключевых слов и операторов =====

        private static readonly HashSet<string> Keywords = new HashSet<string>
        {
            "flow", "num", "text", "when", "repeat",
            "until", "write", "read", "return", "end"
        };

        // Операторы перечислены в порядке убывания длины:
        // двухсимвольные должны проверяться раньше односимвольных.
        private static readonly string[] Operators =
        {
            "<-", ">=", "<=", "==", "!=",
            "+", "-", "*", "/", ">", "<"
        };

        private static readonly HashSet<char> Delimiters = new HashSet<char>
        {
            '(', ')', ','
        };

        // ===== Поля =====

        private readonly string _source;
        private int _pos;
        private int _line;
        private int _column;
        private readonly List<Token> _tokens = new List<Token>();

        public Lexer(string source)
        {
            _source = source ?? string.Empty;
            _pos = 0;
            _line = 1;
            _column = 1;
        }

        // ===== Вспомогательные методы =====

        private char? Current()
        {
            return _pos < _source.Length ? _source[_pos] : (char?)null;
        }

        private char? Peek(int offset = 1)
        {
            int idx = _pos + offset;
            return idx < _source.Length ? _source[idx] : (char?)null;
        }

        private char Advance()
        {
            char ch = _source[_pos];
            _pos++;
            if (ch == '\n')
            {
                _line++;
                _column = 1;
            }
            else
            {
                _column++;
            }
            return ch;
        }

        private void AddToken(TokenType type, string attribute, int line, int column)
        {
            _tokens.Add(new Token(type, attribute, line, column));
        }

        // ===== Основной метод =====

        public List<Token> Tokenize()
        {
            while (_pos < _source.Length)
            {
                char ch = _source[_pos];

                // 1. Пробельные символы (кроме перевода строки) — группируем подряд идущие
                if (ch == ' ' || ch == '\t' || ch == '\r')
                {
                    ReadWhitespace();
                    continue;
                }

                // 2. Перевод строки — отдельная лексема
                if (ch == '\n')
                {
                    int line = _line, col = _column;
                    Advance();
                    AddToken(TokenType.NewLine, "\\n", line, col);
                    continue;
                }

                // 3. Комментарий: # ... до конца строки
                if (ch == '#')
                {
                    ReadComment();
                    continue;
                }

                // 4. Строковый литерал: "..."
                if (ch == '"')
                {
                    ReadString();
                    continue;
                }

                // 5. Числовой литерал: последовательность цифр
                if (char.IsDigit(ch))
                {
                    ReadNumber();
                    continue;
                }

                // 6. Идентификатор или ключевое слово
                if (char.IsLetter(ch) || ch == '_')
                {
                    ReadIdentifier();
                    continue;
                }

                // 7. Операторы (сначала двухсимвольные)
                if (TryReadOperator())
                {
                    continue;
                }

                // 8. Разделители
                if (Delimiters.Contains(ch))
                {
                    int line = _line, col = _column;
                    Advance();
                    AddToken(TokenType.Delimiter, ch.ToString(), line, col);
                    continue;
                }

                // 9. Неизвестный символ — фиксируем как ошибку
                {
                    int line = _line, col = _column;
                    Advance();
                    AddToken(TokenType.Unknown, ch.ToString(), line, col);
                }
            }

            return _tokens;
        }

        // ===== Методы распознавания отдельных лексем =====

        private void ReadWhitespace()
        {
            int line = _line, col = _column;
            int start = _pos;
            while (_pos < _source.Length &&
                   (_source[_pos] == ' ' || _source[_pos] == '\t' || _source[_pos] == '\r'))
            {
                Advance();
            }
            string text = _source.Substring(start, _pos - start);
            AddToken(TokenType.Whitespace, text, line, col);
        }

        private void ReadComment()
        {
            int line = _line, col = _column;
            int start = _pos;
            while (_pos < _source.Length && _source[_pos] != '\n')
            {
                Advance();
            }
            string text = _source.Substring(start, _pos - start);
            AddToken(TokenType.Comment, text, line, col);
        }

        private void ReadString()
        {
            int line = _line, col = _column;
            int start = _pos;
            Advance(); // открывающая кавычка

            while (_pos < _source.Length && _source[_pos] != '"')
            {
                Advance();
            }

            if (_pos < _source.Length && _source[_pos] == '"')
            {
                Advance(); // закрывающая кавычка
                string text = _source.Substring(start, _pos - start);
                AddToken(TokenType.StringLiteral, text, line, col);
            }
            else
            {
                // Незакрытая строка — фиксируем как ошибку
                string text = _source.Substring(start, _pos - start);
                AddToken(TokenType.Unknown, text, line, col);
            }
        }

        private void ReadNumber()
        {
            int line = _line, col = _column;
            int start = _pos;
            while (_pos < _source.Length && char.IsDigit(_source[_pos]))
            {
                Advance();
            }
            string text = _source.Substring(start, _pos - start);
            AddToken(TokenType.NumberLiteral, text, line, col);
        }

        private void ReadIdentifier()
        {
            int line = _line, col = _column;
            int start = _pos;
            while (_pos < _source.Length &&
                   (char.IsLetterOrDigit(_source[_pos]) || _source[_pos] == '_'))
            {
                Advance();
            }
            string text = _source.Substring(start, _pos - start);

            if (Keywords.Contains(text))
            {
                AddToken(TokenType.Keyword, text, line, col);
            }
            else
            {
                AddToken(TokenType.Identifier, text, line, col);
            }
        }

        private bool TryReadOperator()
        {
            foreach (string op in Operators)
            {
                if (string.CompareOrdinal(_source, _pos, op, 0, op.Length) == 0)
                {
                    // Проверяем, что после оператора не идёт часть более длинного оператора
                    int line = _line, col = _column;
                    for (int i = 0; i < op.Length; i++)
                    {
                        Advance();
                    }

                    TokenType type;
                    if (op == "<-")
                        type = TokenType.AssignOperator;
                    else if (op == "+" || op == "-" || op == "*" || op == "/")
                        type = TokenType.ArithmeticOperator;
                    else
                        type = TokenType.CompareOperator;

                    AddToken(type, op, line, col);
                    return true;
                }
            }
            return false;
        }
    }
}