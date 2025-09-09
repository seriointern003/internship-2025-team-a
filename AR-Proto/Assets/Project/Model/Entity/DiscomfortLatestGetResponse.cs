using System;

namespace Intern2022_AR.Model.Entity
{
    /// <summary>
    /// 最新不快指数データのレスポンス
    /// </summary>
    [Serializable]
    public class DiscomfortLatestGetResponse
    {
        //データのID
        public int dataId;

        //データのタイムスタンプ
        public DateTime dataTime;

        //不快指数
        public float discomfort;
    }
}
