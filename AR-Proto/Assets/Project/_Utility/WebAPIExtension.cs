using System;
using System.Text;
using System.Collections;
using UnityEngine.Networking;
using UnityEngine;

namespace Intern2022_AR.Utility
{
    /// <summary>
    /// WebAPIサーバー接続基本クラス
    /// </summary>
    public class WebAPIExtension : IDisposable
    {
        // タイムアウト設定（秒）
        public int TimeoutSecond { get; set; }

        // ダウンロードリクエスト完了通知 イベント
        public event Action<DownloadHandler> OnCompleteDownloadRequestEvent;

        /// Unity標準 Webサーバー接続用リクエストクラス
        protected UnityWebRequest _uwr;

        // 不正な入力だったか
        protected bool _isInvalidInput = false;

        // Disposeが呼ばれたか
        private bool _disposed = false;
        
        /// <summary>
        /// 破棄
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 本クラスの破棄処理
        /// </summary>
        /// <param name="isDisposing">破棄中か</param>
        protected virtual void Dispose(bool isDisposing)
        {
            if (!_disposed)
            {
                if (isDisposing && _uwr != null)
                {
                    // サブスクライブ解除
                    if (OnCompleteDownloadRequestEvent != null)
                    {
                        foreach (var delegator in OnCompleteDownloadRequestEvent.GetInvocationList())
                        {
                            OnCompleteDownloadRequestEvent -= (Action<DownloadHandler>)delegator;
                        }
                    }
                    _uwr.Dispose();
                    _uwr = null;
                }
                _disposed = true;
            }
        }

        /// <summary>
        /// JSONデータを使ったGETを送信する。
        /// </summary>
        /// <param name="url">API Url</param>
        /// <param name="json">JSONデータ</param>
        public IEnumerator RequestGetJsonData(string url, string json)
        {
            if (_uwr != null)
            {
                Dispose();
            }
            if (string.IsNullOrEmpty(url))
            {   // 不正入力
                _isInvalidInput = true;
                yield break;
            }
            // GET用Webリクエスト作成
            _uwr = UnityWebRequest.Get(url);
            _uwr.timeout = TimeoutSecond;
            if (!string.IsNullOrEmpty(json))
            {
                _uwr.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                _uwr.SetRequestHeader("Content-Type", "application/json");
            }
            // Webリクエスト送信
            var asyncOperation = _uwr.SendWebRequest();
            asyncOperation.completed += OnCompletedWebRequestEventHandler;
            yield return asyncOperation;
        }

        /// <summary>
        /// JSONデータを使ったPOSTを送信する。
        /// </summary>
        /// <param name="url">API Url</param>
        /// <param name="json">JSONデータ</param>
        public IEnumerator RequestPostJsonData(string url, string json)
        {
            if (_uwr != null)
            {
                Dispose();
            }
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(json))
            {   // 不正入力
                _isInvalidInput = true;
                yield break;
            }
            // POST用Webリクエスト作成
            _uwr = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
            {
                timeout = TimeoutSecond,
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json))
            };
            _uwr.SetRequestHeader("Content-Type", "application/json");
            // Webリクエスト送信
            var asyncOperation = _uwr.SendWebRequest();
            asyncOperation.completed += OnCompletedWebRequestEventHandler;
            yield return asyncOperation;
        }
        
        /// <summary>
        /// リクエスト結果のエラーメッセージを取得する。
        /// </summary>
        /// <returns>エラーメッセージ</returns>
        /// <remarks>
        /// UnityWebRequestのerrorを戻す。
        /// </remarks>
        public string GetRequestErrorMessage()
        {
            return _uwr?.error;
        }

        /// <summary>
        /// リクエスト結果のレスポンスコードを取得する。
        /// </summary>
        /// <returns>レスポンスコード</returns>
        /// <remarks>
        /// <para>リクエストしていない場合、-1を返す。</para>
        /// </remarks>
        public long GetResponseCode()
        {
            return (_uwr != null) ? (int)_uwr.responseCode : -1;
        }

        /// <summary>
        /// レスポンスコードの意味
        /// </summary>
        public enum ResponseCode
        {
            RequestCreationFailed = -1,
            Success = 200,
            NoData = 404,
            Error = 500
        }

        /// <summary>
        /// Webリクエスト完了 イベントハンドラー
        /// </summary>
        /// <param name="operation">非同期オペレーション</param>
        private void OnCompletedWebRequestEventHandler(AsyncOperation operation)
        {
            if (operation.isDone && _uwr != null)
            {
                OnCompleteDownloadRequestEvent?.Invoke(_uwr.downloadHandler);
            }
        }


    }
}