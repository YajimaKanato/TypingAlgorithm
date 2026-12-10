using System;

using TypingAlgorithm;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--custom")
        {
            RunQuestions(
                CustomLanguageSample.CreateDictionary(),
                CustomLanguageSample.CreateQuestionProvider(),
                new CustomLanguageSample.Separator(),
                (pattern, dictionary) => new CustomLanguageSample.Session(pattern, dictionary));
            return;
        }

        var dictionary = new ConversionDictionary(JapaneseRomajiMappings.Create());
        ITypingQuestionProvider provider = new SequentialTypingQuestionProvider(new[]
        {
            new TypingQuestion("客", "きゃく"),
            new TypingQuestion("聞く", "きく"),
            new TypingQuestion("抹茶", "まっちゃ"),
            new TypingQuestion("切手", "きって"),
            new TypingQuestion("写真", "しゃしん"),
            new TypingQuestion("電車", "でんしゃ"),
            new TypingQuestion("図書館", "としょかん"),
            new TypingQuestion("散歩道", "さんぽみち"),
            new TypingQuestion("学校へ行く", "がっこうへいく"),
            new TypingQuestion("きょうは晴れ", "きょうははれ")
        });
        RunQuestions(dictionary, provider, new JapaneseDestinationSeparator(),
            (pattern, conversion) => new JapaneseTypingSession(pattern, conversion));
    }

    private static void RunQuestions(
        IConversionable dictionary,
        ITypingQuestionProvider provider,
        IDestinationSeparator separator,
        Func<TypingPattern, IConversionable, TypingSession> createSession)
    {
        Console.WriteLine("Esc で終了");

        while (provider.TryGetQuestion(out var question))
        {
            var pattern = new TypingPattern(dictionary, question.Reading, separator);
            var session = createSession(pattern, dictionary);
            Console.WriteLine($"問題: {question.DisplayText} [{pattern.Hint}]");

            if (!PlayQuestion(pattern, session))
                return;
        }

        Console.WriteLine("すべての問題が完了しました。");
    }

    private static bool PlayQuestion(TypingPattern pattern, TypingSession session)
    {
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Escape)
                return false;

            var result = session.Input(key.KeyChar);
            if (result == TypingResult.Completed)
            {
                Console.WriteLine($"完了: {pattern.Hint}");
                return true;
            }

            string message = result == TypingResult.Miss ? "ミス" : "入力 OK";
            Console.WriteLine($"{message} [{pattern.Hint}]");
        }
    }
}
