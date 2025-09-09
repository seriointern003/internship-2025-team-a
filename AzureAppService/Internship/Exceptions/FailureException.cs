using Internship.Exceptions.Base;

namespace Internship.Exceptions
{
    /// <summary>
    /// InternalServerErrorの例外
    /// </summary>
    public class FailureException : BaseException
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="errorCode">エラーコード</param>
        /// <param name="errorMessage">エラーメッセージ</param>
        public FailureException(string errorCode, string errorMessage) : base(errorCode, errorMessage)
        {
        }
    }
}
