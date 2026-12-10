using System;

namespace TypingAlgorithm
{
    /// <summary>日本語の入力の管理をするクラス</summary>
    public class JapaneseTypingSession : TypingSession
    {
        public JapaneseTypingSession(TypingPattern typingPattern, IConversionable conversionable) : base(typingPattern, conversionable)
        {
        }

        protected override bool CheckCandidate(char key, out string candidate)
        {
            string input = _pendingInput + key;
            string segment = _typingPattern.GetSegment(_currentSegmentIndex);
            if (TrySplitSmallTsu(segment, input, out candidate) ||
                TryApplyCandidate(_currentSegmentIndex, input, out candidate))
            {
                _pendingInput = input;
                return true;
            }

            // 「んか」に n → k と打ったら、同じ k を次の単位で試す。
            int nextIndex = _currentSegmentIndex + 1;
            if (segment != "ん" || _pendingInput != "n" ||
                nextIndex >= _typingPattern.SegmentCount)
            {
                return false;
            }

            string nextInput = key.ToString();
            if (!TryApplyCandidate(nextIndex, nextInput, out candidate))
                return false;

            _typingPattern.UpdateCandidate(_currentSegmentIndex, segment.Length, _pendingInput);
            _currentSegmentIndex = nextIndex;
            _pendingInput = nextInput;
            return true;
        }

        private bool TrySplitSmallTsu(string segment, string input, out string candidate)
        {
            candidate = string.Empty;
            if (segment.Length < 2 || segment[0] != 'っ' ||
                !_conversionable.TryGetCandidate("っ", out var spellings))
                return false;

            foreach (string spelling in spellings)
            {
                if (!spelling.StartsWith(input, StringComparison.Ordinal))
                    continue;

                // l や lt の段階では区切りもヒントも維持する。
                if (input == spelling)
                {
                    if (!_conversionable.TryGetCandidate(segment.Substring(1), out var tail) ||
                        tail.Length == 0)
                        return false;

                    // 先頭の「っ」だけを確定し、残りは辞書から候補を引き直す。
                    _typingPattern.UpdateCandidate(_currentSegmentIndex, 1, spelling);
                }

                candidate = spelling;
                return true;
            }

            return false;
        }
    }
}
