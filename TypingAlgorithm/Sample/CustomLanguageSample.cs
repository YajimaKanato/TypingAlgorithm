using System;
using System.Collections.Generic;

namespace TypingAlgorithm
{
    internal static class CustomLanguageSample
    {
        public static IConversionable CreateDictionary()
        {
            return new ConversionDictionary(new[]
            {
                new ConversionDestinationToSource("αβ", "lum"),
                new ConversionDestinationToSource("α", "la"),
                new ConversionDestinationToSource("β", "mi"),
                new ConversionDestinationToSource("γ", "so"),
                new ConversionDestinationToSource("δ", "ta", "da")
            });
        }

        public static ITypingQuestionProvider CreateQuestionProvider()
        {
            return new SequentialTypingQuestionProvider(new[]
            {
                new TypingQuestion("αβ・γ（朝の光）", "αβ・γ"),
                new TypingQuestion("γ・δ（風の音）", "γ・δ"),
                new TypingQuestion("δ・αβ（夜の空）", "δ・αβ")
            });
        }

        public sealed class Separator : IDestinationSeparator
        {
            public List<string> SeparateDestination(string destination)
            {
                // 「・」で語を区切り、区切り記号は入力対象から外す。
                var segments = new List<string>(destination.Length);
                segments.AddRange(destination.Split('・', StringSplitOptions.RemoveEmptyEntries));
                return segments;
            }
        }

        public sealed class Session : TypingSession
        {
            public Session(TypingPattern pattern, IConversionable dictionary)
                : base(pattern, dictionary)
            {
            }

            protected override bool CheckCandidate(char key, out string candidate)
            {
                string input = _pendingInput + key;
                if (!TryApplyCandidate(_currentSegmentIndex, input, out candidate))
                    return false;

                _pendingInput = input;
                return true;
            }
        }
    }
}
