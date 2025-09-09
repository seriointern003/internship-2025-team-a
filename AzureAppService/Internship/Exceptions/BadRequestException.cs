using Internship.Exceptions.Base;

namespace Internship.Exceptions
{
    /// <summary>
    /// BadRequestの例外
    /// </summary>
    public class BadRequestException : BaseException
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="errorCode">エラーコード</param>
        /// <param name="errorMessage">エラーメッセージ</param>
        public BadRequestException(string errorCode, string errorMessage) : base(errorCode, errorMessage)
        {
        }
    }
}
