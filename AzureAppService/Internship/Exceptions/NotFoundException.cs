using Internship.Exceptions.Base;

namespace Internship.Exceptions
{
    /// <summary>
    /// NotFoundの例外
    /// </summary>
    public class NotFoundException : BaseException
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="errorCode">エラーコード</param>
        /// <param name="errorMessage">エラーメッセージ</param>
        public NotFoundException(string errorCode, string errorMessage) : base(errorCode, errorMessage)
        {
        }
    }
}
