using Internship.Exceptions;
using Internship.Models;
using Internship.Utilities;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Internship.Filters
{
    /// <summary>
    /// 例外フィルタ
    /// </summary>
    public class ExceptionFilter : IExceptionFilter
    {
        /// <summary>
        /// 例外のフィルタ
        /// </summary>
        /// <param name="context">コンテキスト</param>
        public void OnException(ExceptionContext context)
        {
            // BadRequestの例外
            if (context.Exception is BadRequestException)
            {
                var exception = (BadRequestException)context.Exception;
                context.Result = ResponseUtility.BadRequest(this.CreateErrorResponse(exception.ErrorCode, exception.ErrorMessage));
            }
            // NotFoundの例外
            if (context.Exception is NotFoundException)
            {
                var exception = (NotFoundException)context.Exception;
                context.Result = ResponseUtility.NotFound(this.CreateErrorResponse(exception.ErrorCode, exception.ErrorMessage));
            }
            // InternalServerErrorの例外
            else if (context.Exception is FailureException)
            {
                var exception = (FailureException)context.Exception;
                context.Result = ResponseUtility.Failure(this.CreateErrorResponse(exception.ErrorCode, exception.ErrorMessage));
            }
            // 未定義の例外
            else
            {
                context.Result = ResponseUtility.Failure(this.CreateErrorResponse("E999001", context.Exception.Message));
            }
        }

        /// <summary>
        /// エラーレスポンスの作成
        /// </summary>
        /// <param name="errorCode">エラーコード</param>
        /// <param name="errorMessage">エラーメッセージ</param>
        /// <returns>エラーレスポンス</returns>
        public ErrorResponse CreateErrorResponse(string errorCode, string errorMessage)
        {
            var response = new ErrorResponse()
            {
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };

            return response;
        }
    }
}
