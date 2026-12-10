using System.Collections.Generic;

namespace TypingAlgorithm
{
    /// <summary>登録された順番に、一度ずつ問題を提供する。</summary>
    public sealed class SequentialTypingQuestionProvider : ITypingQuestionProvider
    {
        private readonly Queue<TypingQuestion> _questions;

        public SequentialTypingQuestionProvider(IEnumerable<TypingQuestion> questions)
        {
            _questions = new Queue<TypingQuestion>(questions);
        }

        public bool TryGetQuestion(out TypingQuestion question)
        {
            return _questions.TryDequeue(out question);
        }
    }
}
