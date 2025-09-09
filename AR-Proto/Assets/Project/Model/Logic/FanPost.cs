using Intern2022_AR.Utility;
using Intern2022_AR.Model.Entity;
using Newtonsoft.Json;
using System;
using UnityEngine.Networking;

namespace Intern2022_AR.Model.Logic
{
    /// <summary>
    /// ファンの状態を更新するクラス
    /// </summary>
    public class FanPost
    {
        //APIリクエストが完了した処理
        public event Action RequestCompletedAction;

        //APIリクエストがエラーが発生した処理
        public event Action RequestErrorAction;

        //リクエストの状態のメッセージ
        public string StatusMessage { get; private set; } = "";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FanPost()
        {
        }

        /// <summary>
        /// リクエストの設定と実行
        /// </summary>
        public void RequestOperation(bool fanRunning)
        {
            //ステータスメッセージを初期化する
            StatusMessage = null;

            //URLを取得する
            string url = WebConfigurationUtility.WebConfiguration.FanPostUrl.ToString();

            //URLを確認する
            if (string.IsNullOrEmpty(url))
            {
                ErrorOperation(null, (int)WebConfigurationUtility.StatusCodeKey.FanDataGetRequestExecutionFailed);
                return;
            }

            //リクエストjsonのボディの作成
            string jsonBody = JsonConvert.SerializeObject(new FanPostRequest() { running = fanRunning });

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

                        //WebAPIのコネクターを処分する
                        connector.Dispose();

                        //ファン状態を更新できたメッセージを設定する
                        StatusMessage = WebConfigurationUtility.StatusMessage((int)WebConfigurationUtility.StatusCodeKey.FanStatusPostSuccess);

                        //ファン状態を更新できた後の処理があれば、実行する
                        RequestCompletedAction?.Invoke();
                        break;

                    //サーバエラーの場合
                    case (int)WebAPIExtension.ResponseCode.Error:
                        ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.FanStatusPostAccessFailed);
                        break;

                    //想定外エラーが発生する場合
                    default:
                        ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.FanStatusPostUnknownErrror);
                        break;
                }
            };

            //リクエストを実行する
            if (!WebRequestUtility.WebRequestExecute(connector.RequestPostJsonData(url, jsonBody)))
            {
                //リクエストの実行がエラーの場合、
                ErrorOperation(connector, (int)WebConfigurationUtility.StatusCodeKey.FanStatusPostRequestExecutionFailed);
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
