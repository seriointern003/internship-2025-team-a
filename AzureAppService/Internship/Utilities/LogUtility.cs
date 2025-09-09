using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Internship.Utilities
{
    /// <summary>
    /// ログ出力
    /// </summary>
    public static class LogUtility
    {
        /// <summary>
        /// リクエストログ出力
        /// </summary>
        /// <param name="logger">ロガー</param>
        /// <param name="request">リクエスト</param>
        public static void WriteRequest(ILogger logger, HttpRequest request)
        {
            var messages = new List<string>();
            var headers = new List<string>();
            foreach (var header in request.Headers)
            {
                headers.Add($"{header.Key}:{header.Value}");
            }
            messages.Add($"Header:{string.Join(',', headers)}");
            messages.Add($"Path:{request.Path}");
            messages.Add($"Query:{request.QueryString}");
            logger.LogInformation($"[REQUEST] {string.Join(',', messages)}");
        }

        /// <summary>
        /// メソッド開始ログ出力
        /// </summary>
        /// <param name="logger">ロガー</param>
        /// <param name="className">クラス名</param>
        /// <param name="methodName">メソッド名</param>
        /// <param name="arguments">引数</param>
        public static void WriteMethodIn(ILogger logger, string className, string methodName, List<KeyValuePair<string, object>> arguments)
        {
            var parameters = new List<string>();
            foreach (var argument in arguments)
            {
                parameters.Add($"{argument.Key}={GetSerializeValue(argument.Value)}");
            }
            logger.LogInformation($"[IN] {className},{methodName},{string.Join(',', parameters)}");
        }

        /// <summary>
        /// メソッド終了ログ出力
        /// </summary>
        /// <param name="logger">ロガー</param>
        /// <param name="className">クラス名</param>
        /// <param name="methodName">メソッド名</param>
        /// <param name="result">戻り値</param>
        public static void WriteMethodOut(ILogger logger, string className, string methodName, object result)
        {
            logger.LogInformation($"[OUT] {className},{methodName},{GetSerializeValue(result)}");
        }

        /// <summary>
        /// 例外ログ出力
        /// </summary>
        /// <param name="logger">ロガー</param>
        /// <param name="className">クラス名</param>
        /// <param name="methodName">メソッド名</param>
        /// <param name="exception">例外</param>
        public static void WriteException(ILogger logger, string className, string methodName, Exception exception)
        {
            logger.LogError($"[EXCEPTION] {className},{methodName},{exception.Message}");
        }

        /// <summary>
        /// オブジェクトをシリアライズした文字列を返す
        /// </summary>
        /// <param name="value">変換後オブジェクト</param>
        /// <returns>変換後文字列</returns>
        private static string GetSerializeValue(object value)
        {
            if (value == null)
            {
                return string.Empty;
            }
            else if (value is string)
            {
                return value.ToString();
            }
            else if (value.GetType().IsPrimitive)
            {
                return value.ToString();
            }
            else
            {
                if (value is ContentResult contentResult)
                {

                    return $"StatusCode={contentResult.StatusCode},{JsonConvert.SerializeObject(contentResult.Content)}";
                }

                try
                {
                    return JsonConvert.SerializeObject(value);
                }
                catch
                {
                    return value.ToString();
                }
            }
        }
    }
}
