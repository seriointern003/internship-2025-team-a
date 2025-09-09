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
    /// 不快指数コントローラ
    /// </summary>
    [Route("xxxxxx")] // TODO: ここにプログラムを書く
    [ApiController]
    public class DiscomfortController : BaseController
    {
        /// <summary>
        /// リポジトリ
        /// </summary>
        private readonly RepositoryBase RepositoryBase = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="repositoryBase">リポジトリ</param>
        public DiscomfortController(RepositoryBase repositoryBase)
        {
            this.RepositoryBase = repositoryBase;
        }


        /// <summary>
        /// 不快指数の最新を取得
        /// </summary>
        /// <returns>レスポンス</returns>
        /// TODO: ここにプログラムを書く
        public ActionResult GetLatest()
        {
            // TODO: ここにプログラムを書く
        }

        /// <summary>
        /// 不快指数の最新データを取得
        /// </summary>
        /// <returns>レスポンス</returns>
        private DiscomfortResponse GetLatestDiscomfort()
        {
            // TODO: ここにプログラムを書く
        }
    }
}
