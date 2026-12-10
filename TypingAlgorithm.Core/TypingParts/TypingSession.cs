using System;

namespace TypingAlgorithm
{
    /// <summary>入力の管理をするクラス</summary>
    public abstract class TypingSession
    {
        /// <summary>変換パターンを管理するオブジェクト</summary>
        protected readonly TypingPattern _typingPattern;
        /// <summary>言語の変換を担当するオブジェクト</summary>
        protected readonly IConversionable _conversionable;
        /// <summary>保留中の入力</summary>
        protected string _pendingInput = string.Empty;
        /// <summary>現在指定している変換言語のインデックス</summary>
        protected int _currentSegmentIndex = 0;
        string _displayText;

        /// <summary>問題表示用テキスト</summary>
        public string DisplayText => _displayText;
        /// <summary>変換候補のヒントを取得するプロパティ</summary>
        public string Hint => _typingPattern?.Hint;
        /// <summary>現在の入力単位の位置。完了時は分割数と同じ値になる。</summary>
        public int CurrentSegmentIndex => _currentSegmentIndex;
        /// <summary>現在の入力単位で受理済みの文字列。</summary>
        public string PendingInput => _pendingInput;
        public int SegmentCount => _typingPattern.SegmentCount;

        public string GetSegment(int index) => _typingPattern.GetSegment(index);

        public string GetCandidate(int index) => _typingPattern.GetCandidate(index);

        protected void UpdateCandidate(int index, int length, string candidate) =>
            _typingPattern.UpdateCandidate(index, length, candidate);

        public TypingSession(
            TypingPattern typingPattern,
            IConversionable conversionable,
            TypingQuestion typingQuestion)
        {
            _typingPattern = typingPattern
                ?? throw new ArgumentNullException(nameof(typingPattern));
            _conversionable = conversionable
                ?? throw new ArgumentNullException(nameof(conversionable));
            _displayText = typingQuestion.DisplayText;
        }

        public TypingResult Input(char key)
        {
            // 入力完了でreturn
            if (_currentSegmentIndex >= _typingPattern.SegmentCount)
                return TypingResult.Completed;

            if (!CheckCandidate(key, out var candidate))
                return TypingResult.Miss;

            if (_pendingInput == candidate)
            {
                // 入力文字列と変換候補が一致したら次の分割文字列に進む
                _currentSegmentIndex++;
                _pendingInput = string.Empty;
            }

            return _currentSegmentIndex == _typingPattern.SegmentCount
                ? TypingResult.Completed
                : TypingResult.Accepted;
        }

        /// <summary>
        /// 現在の入力に一致する変換候補を探して更新するメソッド
        /// </summary>
        /// <param name="index">候補を探す入力単位のインデックス</param>
        /// <param name="input">現在の入力</param>
        /// <param name="newCandidate">新しい変換候補</param>
        /// <returns>変換候補を更新できたかどうか</returns>
        protected bool TryApplyCandidate(int index, string input, out string newCandidate)
        {
            // 現在見ている変換言語の分割文字列を取得する
            var segment = _typingPattern.GetSegment(index);

            // 分割文字列全体から少しずつ短くしながら候補を探す
            for (int length = segment.Length; length > 0; length--)
            {
                // 分割文字列の先頭から指定した長さの文字列を取得する
                var head = segment.Substring(0, length);

                // 変換候補リストが見つからなかったらスキップ
                if (!_conversionable.TryGetCandidate(head, out var candidates))
                    continue;

                // 変換候補リストの中から入力文字列に一致するものを探す
                foreach (var candidate in candidates)
                {
                    if (!candidate.StartsWith(input, StringComparison.Ordinal))
                        continue;

                    // 一致する候補が見つかったら更新してreturn
                    _typingPattern.UpdateCandidate(index, length, candidate);
                    newCandidate = candidate;
                    return true;
                }
            }
            
            newCandidate = string.Empty;
            return false;
        }

        /// <summary>
        /// 指定したキーに合う変換候補を探し、成功時は保留中の入力を更新する。
        /// </summary>
        /// <param name="key">今回入力されたキー</param>
        /// <param name="candidate">変換候補</param>
        /// <returns>一致する候補が見つかったかどうか</returns>
        protected abstract bool CheckCandidate(char key, out string candidate);
    }
}
