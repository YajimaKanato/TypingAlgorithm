using System;

namespace TypingAlgorithm
{
    /// <summary>タイピングゲームに必要な機能を提供する機能を持つクラス</summary>
    public static class TypingGameService
    {
        /// <summary>
        /// タイピングゲームのセッションインスタンスを生成するメソッド
        /// </summary>
        /// <param name="conversionable">変換機能</param>
        /// <param name="typingQuestion">問題</param>
        /// <param name="destinationSeparator">分割ルール</param>
        /// <param name="createSession">セッション生成メソッド</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentNullException">引数がnull</exception>
        public static TypingSession GenerateTypingPattern(
            IConversionable conversionable,
            TypingQuestion typingQuestion,
            IDestinationSeparator destinationSeparator,
            Func<TypingPattern, IConversionable, TypingQuestion, TypingSession> createSession)
        {
            if (conversionable == null)
                throw new ArgumentNullException(nameof(conversionable));
            if (destinationSeparator == null)
                throw new ArgumentNullException(nameof(destinationSeparator));

            // タイピングの分割状態を担当するクラスのインスタンス
            var pattern = new TypingPattern(conversionable, typingQuestion.Reading, destinationSeparator);

            return createSession(pattern, conversionable, typingQuestion);
        }
    }
}
