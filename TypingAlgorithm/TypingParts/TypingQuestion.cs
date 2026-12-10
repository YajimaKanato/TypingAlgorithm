namespace TypingAlgorithm
{
    /// <summary>タイピングの問題に関するオブジェクト</summary>
    public readonly struct TypingQuestion
    {
        /// <summary>表示用テキスト</summary>
        public readonly string DisplayText;
        /// <summary>読み方</summary>
        public readonly string Reading;

        public TypingQuestion(string displayText, string reading)
        {
            DisplayText = displayText;
            Reading = reading;
        }
    }   
}

