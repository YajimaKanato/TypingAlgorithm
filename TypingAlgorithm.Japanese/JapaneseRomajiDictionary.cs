using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace TypingAlgorithm
{
    /// <summary>既存の対応表と、連続する「っ」から生成した候補を返す。</summary>
    public sealed class JapaneseRomajiDictionary : IConversionable
    {
        private readonly ConversionDictionary _dictionary = new(JapaneseRomajiMappings.Create());
        private readonly ConcurrentDictionary<string, string[]> _generated = new();

        public bool TryGetCandidate(string destination, out string[] source)
        {
            // 手書きの候補とその並び順を優先する。
            if (_dictionary.TryGetCandidate(destination, out source) ||
                _generated.TryGetValue(destination, out source))
                return true;

            int count = 0;
            while (count < destination.Length && destination[count] == 'っ')
                count++;

            if (count == 0)
                return false;

            // 「っ」だけで終わる単位では、末尾の1文字を基準にする。
            if (count == destination.Length)
                count--;

            string tail = destination.Substring(count);
            if (!_dictionary.TryGetCandidate(tail, out var tailCandidates))
                return false;

            var candidates = new List<string>();
            if (_dictionary.TryGetCandidate("っ" + tail, out var doubledCandidates))
            {
                // 既存の「っぱ」→ ppa などを基準に、残りの「っ」の分を重ねる。
                foreach (string candidate in doubledCandidates)
                    candidates.Add(new string(candidate[0], count - 1) + candidate);
            }
            else
            {
                foreach (string candidate in tailCandidates)
                {
                    char first = candidate[0];
                    if (tail != "ん" && first >= 'a' && first <= 'z' && !"aiueo".Contains(first))
                        candidates.Add(new string(first, count) + candidate);
                }

                // 子音を重ねられない場合は、小さい「っ」を個別に打つ。
                if (candidates.Count == 0)
                {
                    string prefix = string.Concat(Enumerable.Repeat("ltu", count));
                    foreach (string candidate in tailCandidates)
                        candidates.Add(prefix + candidate);
                }
            }

            source = _generated.GetOrAdd(destination, candidates.ToArray());
            return true;
        }
    }
}
