namespace TypingAlgorithm
{
    /// <summary>変換機能を提供するインターフェース</summary>
    public interface IConversionable
    {
        /// <summary>変換言語から入力言語の候補を取得するメソッド</summary>
        /// <param name="destination">変換言語</param>
        /// <param name="source">入力言語の候補</param>
        /// <returns>取得に成功したかどうか</returns>
        bool TryGetCandidate(string destination, out string[] source);
    }
}
