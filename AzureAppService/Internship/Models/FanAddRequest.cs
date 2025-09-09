using Newtonsoft.Json;

namespace Internship.Models
{
    /// <summary>
    /// ファン追加のリクエスト
    /// </summary>
    public class FanAddRequest
    {
        /// <summary>
        /// 実行中
        /// </summary>
        [JsonProperty("running")]
        public bool Running { get; set; }
    }
}
