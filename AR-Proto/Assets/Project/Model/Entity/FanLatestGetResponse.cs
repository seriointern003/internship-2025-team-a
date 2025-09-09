using System;

namespace Intern2022_AR.Model.Entity
{
    /// <summary>
    /// 最新ファンデータのレスポンス
    /// </summary>
    [Serializable]
    public class FanLatestGetResponse
    {
        //データのID
        public int dataId;

        //データのタイムスタンプ
        public DateTime? dataTime;

        //ファンは回すかどうか
        public bool running;
    }
}
