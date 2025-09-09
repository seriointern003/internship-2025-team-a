using Internship.Controllers.Base;
using Internship.Exceptions;
using Internship.Models;
using Internship.Repositories;
using Internship.Utilities;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using System;
using System.Net;
using Microsoft.Azure.Devices;
using System.Threading.Tasks;
using System.Text;

namespace Internship.Controllers
{
    /// <summary>
    /// ファンコントローラ
    /// </summary>
    [Route("xxx")] // TODO: ここにプログラムを書く
    [ApiController]
    public class FanController : BaseController
    {
        /// <summary>
        /// リポジトリ
        /// </summary>
        private readonly RepositoryBase RepositoryBase = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="repositoryBase">リポジトリ</param>
        public FanController(RepositoryBase repositoryBase)
        {
            this.RepositoryBase = repositoryBase;
        }

        /// <summary>
        /// ファンの最新を取得
        /// </summary>
        /// <returns>レスポンス</returns>
        // TODO: ここにプログラムを書く
        public ActionResult GetLatest()
        {
            // TODO: ここにプログラムを書く
        }


        /// <summary>
        /// ファンの最新データを取得
        /// </summary>
        /// <returns>レスポンス</returns>
        private FanResponse GetLatestFan()
        {
            // TODO: ここにプログラムを書く
        }

        /// ------------------------------------------------------------------------------------------------
        /// 以下、ファン操作
        /// ------------------------------------------------------------------------------------------------
        static ServiceClient serviceClient;
        static string connectionString = "HostName=internship2022-demo.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=xxxxxxxxxxxxxxxxxxxxxxxxxxxx";
        static string targetDevice = "testdevice";

        /// <summary>
        /// ファンを追加
        /// </summary>
        /// <param name="request">リクエスト</param>
        /// <returns>レスポンス</returns>
        [HttpPost]
        [Route("add")]
        [SwaggerResponse(HttpStatusCode.OK, typeof(FanResponse), Description = "正常終了")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(ErrorResponse), Description = "異常終了")]
        public ActionResult Add(FanAddRequest request)
        {
            // 最新データを取得
            var latest = this.RepositoryBase.FanRepository.FindLatest();

            // 登録
            var entity = new Repositories.Entities.Fan()
            {
                DataId = latest == null ? 0 : latest.DataId + 1,
                DataTime = DateTimeOffset.Now,
                Running = request.Running
            };
            this.RepositoryBase.FanRepository.Add(entity);

            // 登録後の最新データを取得してレスポンスを返す
            var response = this.GetLatestFan();

            return ResponseUtility.Ok(response);
        }

        static ServiceClient serviceClient;
        static string connectionString = "HostName=internship2022-demo.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=pPqrtS2w2CFrO//iueoQy88zPpKtaoZ/QpDBzxwGJ0E=";
        static string targetDevice = "testdevice";
        private async static Task SendCloudToDeviceMessageAsync(bool turnon)
        {
            Message commandMessage;
            if (turnon)
            {
                commandMessage = new Message(Encoding.ASCII.GetBytes("turnon"));
            }
            else
            {
                commandMessage = new Message(Encoding.ASCII.GetBytes("turnoff"));
            }
            await serviceClient.SendAsync(targetDevice, commandMessage);
        }

        /// <summary>
        /// ファンを操作
        /// </summary>
        /// <param name="request">リクエスト</param>
        /// <returns>レスポンス</returns>
        [HttpPost]
        [Route("run")]
        [SwaggerResponse(HttpStatusCode.OK, null, Description = "正常終了")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, typeof(ErrorResponse), Description = "異常終了")]
        public ActionResult Run(FanRunRequest request)
        {

            serviceClient = ServiceClient.CreateFromConnectionString(connectionString);
            SendCloudToDeviceMessageAsync(request.Running).Wait();
            return ResponseUtility.Ok();
        }

        /// <summary>
        /// ファンの最新データを取得
        /// </summary>
        /// <returns>レスポンス</returns>
        private FanResponse GetLatestFan()
        {
            // 最新データを取得
            var latest = this.RepositoryBase.FanRepository.FindLatest();

            if (latest == null)
            {
                throw new NotFoundException("E404001", "データが存在しません");
            }

            // レスポンスに入れ替え
            var response = new FanResponse()
            {
                DataId = latest.DataId,
                DataTime = latest.DataTime,
                Running = latest.Running
            };

            return response;
        }
    }
}
