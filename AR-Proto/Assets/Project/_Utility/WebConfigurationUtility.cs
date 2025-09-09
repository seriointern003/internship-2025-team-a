using System;
using UnityEngine;

namespace Intern2022_AR.Utility
{
    /// <summary>
    /// ウェブ設定のユーティリティ
    /// </summary>
    public static class WebConfigurationUtility
    {
        //ウェブ設定の変数
        public static Configuration WebConfiguration;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        static WebConfigurationUtility()
        {
            WebConfiguration = Configuration.FromJson(Resources.Load<TextAsset>("Configuration").text);
        }

        /// <summary>
        /// ステータスメッセージを生成する処理
        /// </summary>
        /// <param name="statusCode">ステータスコード</param>
        /// <returns>ステータスメッセージ</returns>
        public static string StatusMessage(int statusCode)
        {
            //Configuration.jsonから、合っているステータスコードを検討する
            foreach(Status status in WebConfiguration.Statuses)
            {
                if ((int)status.StatusCode == statusCode) return DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss　") + status.StatusMessage;
            }

            //Configuration.jsonから、合っているステータスコードが無ければ、
            return "想定外のエラー";
        }

        //Configuration.jsonに設定したステータスコード
        public enum StatusCodeKey
        {
            //温度データを取得するステータス
            TemperatureDataGetSuccess = 100,
            TemperatureDataGetRequestExecutionFailed = 101,
            TemperatureDataGetAccessFailed = 102,
            TemperatureDataGetFailed = 103,
            TemperatureDataGetRequestCreationFailed = 104,
            TemperatureDataGetUnknownErrror = 199,

            //湿度データを取得するステータス
            HumidityDataGetSuccess = 200,
            HumidityDataGetRequestExecutionFailed = 201,
            HumidityDataGetAccessFailed = 202,
            HumidityDataGetFailed = 203,
            HumidityDataGetRequestCreationFailed = 204,
            HumidityDataGetUnknownErrror = 299,

            //不快指数データを取得するステータス
            DiscomfortDataGetSuccess = 300,
            DiscomfortDataGetRequestExecutionFailed = 301,
            DiscomfortDataGetAccessFailed = 302,
            DiscomfortDataGetFailed = 303,
            DiscomfortDataGetRequestCreationFailed = 304,
            DiscomfortDataGetUnknownErrror = 399,

            //ファンデータを取得するステータス
            FanDataGetSuccess = 400,
            FanDataGetRequestExecutionFailed = 401,
            FanDataGetAccessFailed = 402,
            FanDataGetFailed = 403,
            FanDataGetRequestCreationFailed = 404,
            FanDataGetUnknownErrror = 499,

            //ファンの状態を更新するステータス
            FanStatusPostSuccess = 500,
            FanStatusPostRequestExecutionFailed = 501,
            FanStatusPostAccessFailed = 502,
            FanStatusPostRequestCreationFailed = 503,
            FanStatusPostUnknownErrror = 599,
        }
    }
}
