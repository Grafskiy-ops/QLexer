namespace QLexer
{
    public enum TokenType
    {
        Keyword,            // ключевое слово: flow, num, text, when, repeat, until, write, read, return, end
        Identifier,         // идентификатор: main, a, s, i
        AssignOperator,     // оператор присваивания: <-
        ArithmeticOperator, // арифметический оператор: + - * /
        CompareOperator,    // оператор сравнения: > < >= <= == !=
        Delimiter,          // разделитель: ( ) ,
        NumberLiteral,      // числовой литерал: 10, 0, 256
        StringLiteral,      // строковый литерал: "Hello, world"
        Comment,            // комментарий: # ...
        Whitespace,         // пробел (последовательность пробелов/табов)
        NewLine,            // конец строки
        Unknown             // неизвестный символ (ошибка)
    }
}