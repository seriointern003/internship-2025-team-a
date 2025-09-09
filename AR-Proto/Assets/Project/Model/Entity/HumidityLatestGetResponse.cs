using System;

namespace Intern2022_AR.Model.Entity
{
    /// <summary>
    /// 最新湿度データのレスポンス
    /// </summary>
    [Serializable]
    public class HumidityLatestGetResponse
    {
        //データのID
        public int dataId;

        //データのタイムスタンプ
        public DateTime dataTime;

        //湿度
        public float humidity;
    }
}

