using TypingAlgorithm;

internal static class Program
{
    private static void Main()
    {
        ConsoleTypingGame.Run(
            CustomLanguage.CreateDictionary(),
            new SequentialTypingQuestionProvider(new[]
            {
                new TypingQuestion("αβ・γ（朝の光）", "αβ・γ"),
                new TypingQuestion("γ・δ（風の音）", "γ・δ"),
                new TypingQuestion("δ・αβ（夜の空）", "δ・αβ")
            }),
            new CustomLanguage.Separator(),
            (pattern, dictionary, question) => new CustomLanguage.Session(pattern, dictionary, question));
    }
}
