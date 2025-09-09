using Internship.Controllers.Base;
using Internship.Exceptions;
using Internship.Models;
using Internship.Repositories;
using Internship.Utilities;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using System;
using System.Net;

namespace Internship.Controllers
{
    /// <summary>
    /// 環境コントローラ
    /// </summary>
    [Route("environment")]
    [ApiController]
    public class EnvironmentController : BaseController
    {
        /// <summary>
        /// リポジトリ
        /// </summary>
        private readonly RepositoryBase RepositoryBase = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="repositoryBase">リポジトリ</param>
        public EnvironmentController(RepositoryBase repositoryBase)
        {
            this.RepositoryBase = repositoryBase;
        }

        /// <summary>
        /// 環境の最新を取得
        /// </summary>
        /// <returns>レスポンス</returns>
        [HttpGet]
        [Route("latest")]
        [SwaggerResponse(HttpStatusCode.OK, typeof(EnvironmentResponse), Description = "正常終了")]
        [SwaggerResponse(HttpStatusCode.NotFound, typeof(ErrorResponse), Description = "データが存在しない")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(ErrorResponse), Description = "異常終了")]
        public ActionResult GetLatest()
        {
            var response = this.GetLatestEnvironment();

            return ResponseUtility.Ok(response);
        }

        /// <summary>
        /// 環境を追加
        /// </summary>
        /// <param name="request">リクエスト</param>
        /// <returns>レスポンス</returns>
        [HttpPost]
        [Route("add")]
        [SwaggerResponse(HttpStatusCode.OK, typeof(EnvironmentResponse), Description = "正常終了")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(ErrorResponse), Description = "異常終了")]
        public ActionResult Add(EnvironmentAddRequest request)
        {
            // 最新データを取得
            var latest = this.RepositoryBase.EnvironmentRepository.FindLatest();

            // 登録
            var entity = new Repositories.Entities.Environment()
            {
                DataId = latest == null ? 0 : latest.DataId + 1,
                DataTime = DateTimeOffset.Now,
                Temperature = request.Temperature,
                Humidity = request.Humidity,
                Discomfort = request.Discomfort,
            };
            this.RepositoryBase.EnvironmentRepository.Add(entity);

            // 登録後の最新データを取得してレスポンスを返す
            var response = this.GetLatestEnvironment();

            return ResponseUtility.Ok(response);
        }

        /// <summary>
        /// 環境の最新データを取得
        /// </summary>
        /// <returns>レスポンス</returns>
        private EnvironmentResponse GetLatestEnvironment()
        {
            // 最新データを取得
            var latest = this.RepositoryBase.EnvironmentRepository.FindLatest();

            if (latest == null)
            {
                throw new NotFoundException("E404001", "データが存在しません");
            }

            // レスポンスに入れ替え
            var response = new EnvironmentResponse()
            {
                DataId = latest.DataId,
                DataTime = latest.DataTime,
                Temperature = latest.Temperature,
                Humidity = latest.Humidity,
                Discomfort = latest.Temperature * latest.Humidity,
            };

            return response;
        }
    }
}
