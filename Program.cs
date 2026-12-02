using System;
using System.Collections.Generic;
using System.IO;

namespace QLexer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Исходный текст программы на Q
            string source = ProgramSource.Source;
            source = source.Replace("\r\n", "\n").Replace("\r", "\n");

            // 2. Лексический анализ
            Lexer lexer = new Lexer(source);
            List<Token> tokens = lexer.Tokenize();
            Console.WriteLine($"Лексем распознано: {tokens.Count}");

            // 3. Синтаксический анализ — построение AST
            Parser parser = new Parser(tokens);
            ProgramNode ast = parser.ParseProgram();

            // 4. Сохранение AST в файл ast.json
            string json = AstJsonWriter.ToJson(ast);
            File.WriteAllText("ast.json", json);
            Console.WriteLine("AST сохранено в ast.json");

            // 5. Чтение AST из файла (демонстрация работы кросс-транслятора)
            string loadedJson = File.ReadAllText("ast.json");
            ProgramNode loadedAst = AstJsonReader.Read(loadedJson);
            Console.WriteLine("AST прочитано из ast.json");

            // 6. Генерация программы на Си
            CGenerator generator = new CGenerator();
            string cCode = generator.Generate(loadedAst);
            File.WriteAllText("prog.c", cCode);
            Console.WriteLine("Программа на Си сохранена в prog.c");

            Console.ReadKey();
        }
    }
}