using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;

namespace Internship.Utilities
{
    /// <summary>
    /// レスポンス
    /// </summary>
    public class ResponseUtility
    {
        /// <summary>
        /// OK(200)のレスポンス
        /// </summary>
        /// <returns>レスポンス</returns>
        public static ActionResult Ok()
        {
            return CreateResponse(HttpStatusCode.OK);
        }

        /// <summary>
        /// OK(200)のレスポンス
        /// </summary>
        /// <typeparam name="T">モデルの型</typeparam>
        /// <param name="content">モデル</param>
        /// <returns>レスポンス</returns>
        public static ActionResult Ok<T>(T content)
        {
            return CreateResponse(HttpStatusCode.OK, content);
        }

        /// <summary>
        /// BadRequest(400)のレスポンス
        /// </summary>
        /// <typeparam name="T">モデルの型</typeparam>
        /// <param name="content">モデル</param>
        /// <returns>レスポンス</returns>
        public static ActionResult BadRequest<T>(T content)
        {
            return CreateResponse(HttpStatusCode.BadRequest, content);
        }

        /// <summary>
        /// NotFound(404)のレスポンス
        /// </summary>
        /// <typeparam name="T">モデルの型</typeparam>
        /// <param name="content">モデル</param>
        /// <returns>レスポンス</returns>
        public static ActionResult NotFound<T>(T content)
        {
            return CreateResponse(HttpStatusCode.NotFound, content);
        }

        /// <summary>
        /// InternalServerError(500)のレスポンス
        /// </summary>
        /// <typeparam name="T">モデルの型</typeparam>
        /// <param name="content">モデル</param>
        /// <returns>レスポンス</returns>
        public static ActionResult Failure<T>(T content)
        {
            return CreateResponse(HttpStatusCode.InternalServerError, content);
        }

        /// <summary>
        /// レスポンス作成
        /// </summary>
        /// <param name="statusCode">HTTPステータスコード</param>
        /// <returns>レスポンス</returns>
        private static ActionResult CreateResponse(HttpStatusCode statusCode)
        {
            var response = new ContentResult()
            {
                StatusCode = (int)statusCode,
                ContentType = "application/json; charset=utf-8"
            };

            return response;
        }

        /// <summary>
        /// レスポンス作成
        /// </summary>
        /// <typeparam name="T">モデルの型</typeparam>
        /// <param name="statusCode">HTTPステータスコード</param>
        /// <param name="content">モデル</param>
        /// <returns>レスポンス</returns>
        private static ActionResult CreateResponse<T>(HttpStatusCode statusCode, T content)
        {
            var response = new ContentResult()
            {
                StatusCode = (int)statusCode,
                ContentType = "application/json; charset=utf-8",
                Content = (content == null) ? null : JsonConvert.SerializeObject(content)
            };

            return response;
        }
    }
}
