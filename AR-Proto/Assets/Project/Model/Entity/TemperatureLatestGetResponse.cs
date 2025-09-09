using System;

namespace Intern2022_AR.Model.Entity
{
    /// <summary>
    /// 最新温度データのレスポンス
    /// </summary>
    [Serializable]
    public class TemperatureLatestGetResponse
    {
        //データのID
        public int dataId;

        //データのタイムスタンプ
        public DateTime dataTime;

        //温度
        public float temperature;
    }
}
