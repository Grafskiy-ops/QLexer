namespace QLexer
{
    /// <summary>
    /// Тестовая программа на языке Q, демонстрирующая основные лексемы.
    /// </summary>
    public static class ProgramSource
    {
        public const string Source = @"flow main
    num a <- 10
    num b <- 3
    text s <- ""Hello, world""

    a <- a + 2 * b - 1

    when (a > 10)
        write ""a is big: "", a
    end

    num i <- 0
    repeat
        write ""i = "", i
        i <- i + 1
    until (i >= 5)

    read a
    return 0
end
";
    }
}