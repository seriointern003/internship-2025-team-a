using Intern2022_AR.Model.Entity;
using Intern2022_AR.Utility;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace Intern2022_AR.Model.Logic
{
    /// <summary>
    /// 温度データを取得するクラス
    /// </summary>
    public class TemperatureLatestGet
    {
        //APIリクエストが完了した後の処理
        public event Action RequestCompletedAction;

        //APIリクエストがエラーが発生したの処理の処理
        public event Action RequestErrorAction;

        //温度データを取得するAPI
        public TemperatureLatestGetResponse TemperatureDataResult { get; private set; }

        //リクエストの状態のメッセージ
        public string StatusMessage { get; private set; } = "";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TemperatureLatestGet()
        {
        }

        /// <summary>
        /// リクエストの設定と実行
        /// </summary>
        public void RequestOperation()
        {
            //初期化
            TemperatureDataResult = null;
            StatusMessage = null;

            //URLを取得する
            string url = WebConfigurationUtility.WebConfiguration.TemperatureGetLatestUrl.ToString();

            //URLを確認する
            if (string.IsNullOrEmpty(url))
            {
                ErrorOperation(null, (int)WebConfigurationUtility.StatusCodeKey.TemperatureDataGetRequestExecutionFailed);
                return;
            }

            //リクエストの設定
            WebAPIExtension connector = new();
            connector.TimeoutSecond = (int)WebConfigurationUtility.WebConfiguration.TimeoutSeconds;
            connector.OnCompleteDownloadRequestEvent += (DownloadHandler downloadHandler) =>
            {
                //リクエストの送信ができた場合の処理
                switch (connector.GetResponseCode())
                {
                    //成功の場合
                    case (int)WebAPIExtension.ResponseCode.Success:

                        //温度データを取得する
                        TemperatureDataResult = JsonUtility.FromJson<TemperatureLatestGetResponse>(downloadHandler.text);

                        //WebAPIのコネクターを処分する
                        connector.Dispose();

                        //ファン状態を更新できたメッセージを設定する
                        StatusMessage = WebConfigurationUtility.StatusMessage((int)WebConfigurationUtility.StatusCodeKey.TemperatureDataGetSuccess);

                        //ファン状態を更新できた後の処理があれば、実行する
                        RequestCompletedAction?.Invoke();
                        break;

                    //温度データを取得できなかった場合
                    case (int)WebAPIExtension.ResponseCode.NoData:
                        ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.TemperatureDataGetFailed);
                        break;

                    //サーバエラーの場合
                    case (int)WebAPIExtension.ResponseCode.Error:
                        ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.TemperatureDataGetAccessFailed);
                        break;

                    //想定外エラーが発生する場合
                    default:
                        ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.TemperatureDataGetUnknownErrror);
                        break;
                }
            };

            //リクエストを実行する
            if (!WebRequestUtility.WebRequestExecute(connector.RequestGetJsonData(url, "")))
            {
                //リクエストの実行がエラーの場合、
                ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.TemperatureDataGetRequestCreationFailed);
            };
        }

        /// <summary>
        /// エラーの処理
        /// </summary>
        /// <param name="connector">コネクター</param>
        /// <param name="statusCode">ステータスコード</param>
        private void ErrorOperation(WebAPIExtension connector, int statusCode)
        {
            //ステータスのメッセージを設定する
            StatusMessage = WebConfigurationUtility.StatusMessage(statusCode);

            //コネクターが作成した場合
            if (connector != null)
            {
                //APIのエラーメッセージを追加する
                StatusMessage = !string.IsNullOrEmpty(connector.GetRequestErrorMessage()) ? StatusMessage + "\n" + connector.GetRequestErrorMessage() : StatusMessage;

                //WebAPIのコネクターを処分する
                connector.Dispose();
            }

            //APIリクエストがエラーが発生したの処理の処理を実行する
            RequestErrorAction?.Invoke();
        }
    }
}
