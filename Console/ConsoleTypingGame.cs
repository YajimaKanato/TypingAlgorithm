using System;
using TypingAlgorithm;

internal static class ConsoleTypingGame
{
    public static void Run(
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
            Console.WriteLine($"問題: {question.DisplayText} [{session.Hint}]");

            if (!PlayQuestion(session))
                return;
        }

        Console.WriteLine("すべての問題が完了しました。");
    }

    private static bool PlayQuestion(TypingSession session)
    {
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Escape)
                return false;

            var result = session.Input(key.KeyChar);
            if (result == TypingResult.Completed)
            {
                Console.WriteLine($"完了: {session.Hint}");
                return true;
            }

            string message = result == TypingResult.Miss ? "ミス" : "入力 OK";
            Console.WriteLine($"{message} [{session.Hint}]");
        }
    }
}
