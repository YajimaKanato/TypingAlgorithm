using System;

using TypingAlgorithm;

public static class Program
{
    public static void Main(string[] args)
    {
        const string reading = "きゃく";
        var dictionary = new ConversionDictionary(new[]
        {
            new ConversionDestinationToSource("きゃ", "kya"),
            new ConversionDestinationToSource("き", "ki"),
            new ConversionDestinationToSource("ゃ", "lya", "xya"),
            new ConversionDestinationToSource("く", "ku", "cu", "qu")
        });
        var pattern = new TypingPattern(dictionary, reading, new JapaneseDestinationSeparator());
        var session = new JapaneseTypingSession(pattern, dictionary);

        Console.WriteLine($"問題: {reading} [{pattern.Hint}]");
        Console.WriteLine("Esc で終了");

        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Escape)
                return;

            var result = session.Input(key.KeyChar);
            if (result == TypingResult.Completed)
            {
                Console.WriteLine($"完了: {pattern.Hint}");
                return;
            }

            string message = result == TypingResult.Miss ? "ミス" : "入力 OK";
            Console.WriteLine($"{message} [{pattern.Hint}]");
        }
    }
}
