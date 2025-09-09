using Newtonsoft.Json;
using System;

namespace Internship.Models
{
    /// <summary>
    /// 環境のレスポンス
    /// </summary>
    public class EnvironmentResponse
    {
        /// <summary>
        /// データID
        /// </summary>
        [JsonProperty("dataId")]
        public int DataId { get; set; }

        /// <summary>
        /// データ取得日時
        /// </summary>
        [JsonProperty("dataTime")]
        public DateTimeOffset DataTime { get; set; }

        /// <summary>
        /// 温度
        /// </summary>
        [JsonProperty("temperature")]
        public decimal Temperature { get; set; }

        /// <summary>
        /// 湿度
        /// </summary>
        [JsonProperty("humidity")]
        public decimal Humidity { get; set; }

        /// <summary>
        /// 不快感
        /// </summary>
        [JsonProperty("discomfort")]
        public decimal Discomfort { get; set; }
    }
}
