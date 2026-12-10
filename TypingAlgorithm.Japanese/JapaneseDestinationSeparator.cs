using System.Collections.Generic;

namespace TypingAlgorithm
{
    /// <summary>日本語の分割ルールによって文字列を分割するクラス</summary>
    public class JapaneseDestinationSeparator : IDestinationSeparator
    {
        const string SMALLKANA = "ゃゅょぁぃぅぇぉ";

        public List<string> SeparateDestination(string destination)
        {
            // 入力途中ですべての文字を分けても収まる容量を確保する
            var segments = new List<string>(destination.Length);

            // カウンタ変数を使って分割する
            for (int index = 0; index < destination.Length;)
            {
                // 連続する「っ」をすべて直後のかなとまとめる。
                int end = index;
                while (end < destination.Length && destination[end] == 'っ')
                    end++;
                if (end < destination.Length)
                    end++;

                // 小さいかなを含めてから、まとまりを一度だけ切り出す
                while (end < destination.Length && SMALLKANA.Contains(destination[end]))
                    end++;

                // 切り出した文字列を格納する
                segments.Add(destination.Substring(index, end - index));
                index = end;
            }

            return segments;
        }
    }
}

