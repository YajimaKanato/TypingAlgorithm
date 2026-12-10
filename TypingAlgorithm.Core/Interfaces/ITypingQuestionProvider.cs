namespace TypingAlgorithm
{
    /// <summary>問題の提供機能を持つインターフェース</summary>
    public interface ITypingQuestionProvider
    {
        /// <summary>問題を取得するメソッド</summary>
        /// <param name="question">問題</param>
        /// <returns>問題を取得できたかどうか</returns>
        bool TryGetQuestion(out TypingQuestion question);
    }   
}
