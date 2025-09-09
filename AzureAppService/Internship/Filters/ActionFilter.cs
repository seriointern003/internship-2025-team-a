using Internship.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Internship.Filters
{
    /// <summary>
    /// アクションフィルタ
    /// </summary>
    public class ActionFilter : IActionFilter
    {
        /// <summary>
        /// ロガー
        /// </summary>
        private readonly ILogger<ActionFilter> Logger = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="logger">ロガー</param>
        public ActionFilter(ILogger<ActionFilter> logger)
        {
            this.Logger = logger;
        }

        /// <summary>
        /// アクション実行前
        /// </summary>
        /// <param name="context">コンテキスト</param>
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // リクエストログ出力
            if (context.Controller is ControllerBase controller)
            {
                LogUtility.WriteRequest(this.Logger, controller.Request);
            }

            // メソッド開始ログ出力
            var parameters = new List<KeyValuePair<string, object>>();
            foreach (var parameter in context.ActionDescriptor.Parameters)
            {
                if (!context.ActionArguments.TryGetValue(parameter.Name, out object value))
                {
                    value = null;
                }

                parameters.Add(new KeyValuePair<string, object>(parameter.Name, value));
            }

            var descriptor = (ControllerActionDescriptor)context.ActionDescriptor;
            LogUtility.WriteMethodIn(this.Logger, descriptor.ControllerTypeInfo.Name, descriptor.ActionName, parameters);
        }

        /// <summary>
        /// アクション実行後
        /// </summary>
        /// <param name="context">コンテキスト</param>
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // メソッド終了ログ出力
            var descriptor = (ControllerActionDescriptor)context.ActionDescriptor;

            if (context.Exception == null)
            {
                LogUtility.WriteMethodOut(this.Logger, descriptor.ControllerTypeInfo.Name, descriptor.ActionName, context.Result);
            }
            else
            {
                LogUtility.WriteException(this.Logger, descriptor.ControllerTypeInfo.Name, descriptor.ActionName, context.Exception);
            }
        }
    }
}
