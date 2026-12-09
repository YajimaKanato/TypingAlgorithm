using System.Collections.Generic;

namespace TypingAlgorithm
{
    /// <summary>変換先の文字列を入力単位に分割するインターフェース</summary>
    public interface IDestinationSeparator
    {
        /// <summary>
        /// 変換言語の分割を行うメソッド
        /// </summary>
        /// <param name="destination">分割したい変換言語</param>
        /// <returns>分割結果を順番に格納したリスト</returns>
        List<string> SeparateDestination(string destination);
    }
}
