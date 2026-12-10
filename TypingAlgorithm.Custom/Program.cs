using TypingAlgorithm;

internal static class Program
{
    private static void Main()
    {
        ConsoleTypingGame.Run(
            CustomLanguageSample.CreateDictionary(),
            CustomLanguageSample.CreateQuestionProvider(),
            new CustomLanguageSample.Separator(),
            (pattern, dictionary) => new CustomLanguageSample.Session(pattern, dictionary));
    }
}
