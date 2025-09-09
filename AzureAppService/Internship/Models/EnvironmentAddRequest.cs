using Newtonsoft.Json;

namespace Internship.Models
{
    /// <summary>
    /// 環境追加のリクエスト
    /// </summary>
    public class EnvironmentAddRequest
    {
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
