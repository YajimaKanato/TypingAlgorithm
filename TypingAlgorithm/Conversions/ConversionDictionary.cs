using System.Collections.Generic;

namespace TypingAlgorithm
{
    /// <summary>入力言語と変換言語の対応表クラス</summary>
    public sealed class ConversionDictionary : IConversionable
    {
        /// <summary>変換言語から入力言語への変換情報を保持する辞書</summary>
        readonly Dictionary<string, string[]> _conversions;

        public ConversionDictionary(params ConversionDestinationToSource[] conversions)
        {
            // 対応表の作成
            _conversions = new();
            foreach (var conversion in conversions)
            {
                var destination = conversion.Destination;
                var sources = conversion.Source;
                // すでに変換言語が登録されている場合はスキップ
                if (_conversions.ContainsKey(destination)) continue;

                _conversions.Add(destination, sources.Clone() as string[]);
            }
        }

        public bool TryGetCandidate(string destination, out string[] source)
        {
            return _conversions.TryGetValue(destination, out source);
        }
    }
}

