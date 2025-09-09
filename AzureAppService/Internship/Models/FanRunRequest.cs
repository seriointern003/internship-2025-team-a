using Newtonsoft.Json;

namespace Internship.Models
{
    /// <summary>
    /// ファン操作のリクエスト
    /// </summary>
    public class FanRunRequest
    {
        /// <summary>
        /// 実行中
        /// </summary>
        [JsonProperty("running")]
        public bool Running { get; set; }
    }
}
