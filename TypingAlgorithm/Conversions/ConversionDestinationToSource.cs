namespace TypingAlgorithm
{
    /// <summary>変換言語から入力言語への変換情報を保持する構造体</summary>
    public readonly struct ConversionDestinationToSource
    {
        /// <summary>変換言語情報</summary>
        public readonly string Destination;
        /// <summary>変換可能な入力言語群</summary>
        public readonly string[] Source;

        public ConversionDestinationToSource(string destination, params string[] source)
        {
            Destination = destination;
            Source = source.Clone() as string[];
        }
    }
}
