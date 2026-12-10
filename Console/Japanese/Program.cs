using TypingAlgorithm;

internal static class Program
{
    private static void Main()
    {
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
        ConsoleTypingGame.Run(dictionary, provider, new JapaneseDestinationSeparator(),
            (pattern, conversion, question) => new JapaneseTypingSession(pattern, conversion, question));
    }
}
