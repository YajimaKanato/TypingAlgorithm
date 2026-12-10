using System;

namespace TypingAlgorithm
{
    /// <summary>日本語の入力の管理をするクラス</summary>
    public class JapaneseTypingSession : TypingSession
    {
        public JapaneseTypingSession(TypingPattern typingPattern, IConversionable conversionable, TypingQuestion typingQuestion)
            : base(typingPattern, conversionable, typingQuestion)
        {
        }

        protected override bool CheckCandidate(char key, out string candidate)
        {
            string input = _pendingInput + key;
            if (TryApplyCandidate(_currentSegmentIndex, input, out candidate))
            {
                _pendingInput = input;
                return true;
            }

            // 「んか」に n → k と打ったら、同じ k を次の単位で試す。
            int nextIndex = _currentSegmentIndex + 1;
            string segment = GetSegment(_currentSegmentIndex);
            if (segment != "ん" || _pendingInput != "n" ||
                nextIndex >= SegmentCount)
            {
                return false;
            }

            string nextInput = key.ToString();
            if (!TryApplyCandidate(nextIndex, nextInput, out candidate))
                return false;

            UpdateCandidate(_currentSegmentIndex, segment.Length, _pendingInput);
            _currentSegmentIndex = nextIndex;
            _pendingInput = nextInput;
            return true;
        }
    }
}