using Newtonsoft.Json;

namespace Internship.Models
{
    /// <summary>
    /// エラーのレスポンス
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// エラーコード
        /// </summary>
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
}
