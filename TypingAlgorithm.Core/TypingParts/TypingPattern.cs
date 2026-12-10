using System;
using System.Collections.Generic;

namespace TypingAlgorithm
{
    /// <summary>一つの文字列の分割パターンの管理を担当するクラス</summary>
    public sealed class TypingPattern
    {
        /// <summary>言語の変換を担当するオブジェクト</summary>
        readonly IConversionable _conversionable;
        /// <summary>変換先の言語を分割したリスト</summary>
        readonly List<string> _destinationSeparated;
        /// <summary>変換候補のリスト</summary>
        readonly List<string> _sourceCandidates;
        /// <summary>変換先の言語</summary>
        readonly string _destination;

        /// <summary>変換候補のヒントを取得するプロパティ</summary>
        public string Hint => string.Concat(_sourceCandidates);
        /// <summary>分割数を取得するプロパティ</summary>
        public int SegmentCount => _destinationSeparated.Count;

        /// <summary>指定した入力単位で選ばれている候補を取得する。</summary>
        public string GetCandidate(int index) => _sourceCandidates[index];

        public TypingPattern(IConversionable conversionable,
            string destination,
            IDestinationSeparator destinationSeparator)
        {
            _conversionable = conversionable
                ?? throw new ArgumentNullException(nameof(conversionable));
            _destination = destination
                ?? throw new ArgumentNullException(nameof(destination));
            if (destinationSeparator == null)
                throw new ArgumentNullException(nameof(destinationSeparator));

            // 変換先の言語を分割する
            _destinationSeparated = destinationSeparator.SeparateDestination(_destination);

            // 変換候補のリストをつくる
            _sourceCandidates = new(destination.Length);
            foreach (var segment in _destinationSeparated)
            {
                var candidate = GetFirstCandidate(segment);
                _sourceCandidates.Add(candidate);
            }
        }

        /// <summary>
        /// 指定したインデックスの変換先の言語の分割文字列を取得するメソッド
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <returns>分割文字列</returns>
        /// <exception cref="ArgumentOutOfRangeException">範囲外</exception>
        public string GetSegment(int index)
        {
            if (index < 0 || _destinationSeparated.Count <= index)
                throw new ArgumentOutOfRangeException(nameof(index));

            return _destinationSeparated[index];
        }

        /// <summary>
        /// 指定したインデックスの変換候補の更新と分割の更新を行うメソッド
        /// </summary>
        /// <param name="index">インデックス</param>
        /// <param name="separateLength">分割サイズ</param>
        /// <param name="newCandidate">新しい候補</param>
        /// <exception cref="ArgumentOutOfRangeException">範囲外</exception>
        public void UpdateCandidate(int index, int separateLength, string newCandidate)
        {
            var segment = GetSegment(index);

            // 分割文字列より長い変換先文字列の長さが指定された場合は例外
            if (segment.Length < separateLength)
                throw new ArgumentOutOfRangeException(nameof(separateLength));

            // 新規分割でなければ上書き
            if (segment.Length == separateLength)
            {
                _sourceCandidates[index] = newCandidate;
                return;
            }

            // 新規分割が発生
            // 分割文字列の後半を切り出す
            var tailSegment = segment.Substring(separateLength);
            // 現在指定している要素を分割した前半で上書き
            _destinationSeparated[index] = segment.Substring(0, separateLength);
            // 分割した後半を次の要素として挿入
            _destinationSeparated.Insert(index + 1, tailSegment);

            // 分割した後半に対応する候補を取得
            var tailCandidate = GetFirstCandidate(tailSegment);
            // 現在指定している要素を新しい候補で上書き
            _sourceCandidates[index] = newCandidate;
            // 分割した後半に対応する候補を次の要素として挿入
            _sourceCandidates.Insert(index + 1, tailCandidate);
        }
        
        /// <summary>
        /// 変換候補のうち最初のものを取得するメソッド
        /// </summary>
        /// <param name="destinationSegment">変換言語</param>
        /// <returns>候補</returns>
        string GetFirstCandidate(string destinationSegment)
        {
            return _conversionable.TryGetCandidate(destinationSegment, out var sources)
                ? sources[0]
                : string.Empty;
        }
    }
}

