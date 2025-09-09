using Intern2022_AR.View;
using Intern2022_AR.Model.Logic;

namespace Intern2022_AR.Presenter
{
    //ARアプリのプレゼンターの処理
    public class ARAppPresenter_Sample
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ARAppPresenter_Sample()
        {
        }

        /// <summary>
        /// ARアプリのプレゼンターの初期化の処理
        /// </summary>
        public void Inititialize()
        {
            if (ViewFacade_Sample.Instance.GetData == null) ViewFacade_Sample.Instance.GetData += UpdateData;
            if (ViewFacade_Sample.Instance.FanControl == null) ViewFacade_Sample.Instance.FanControl += PostFanData;
        }

        /// <summary>
        /// データを更新する処理
        /// </summary>
        private void UpdateData()
        {
            GetFanLatestData();
        }

        /// <summary>
        /// ファンのデータを取得する
        /// </summary>
        private void GetFanLatestData()
        {
            //最新のファンデータを取得するリクエストの作成
            FanLatestGet fanLatestGet = new();

            //ファンデータを取得できたの処理
            fanLatestGet.RequestCompletedAction += () =>
            {
                ViewFacade_Sample.Instance.ARPanelUpdateFanStatus(fanLatestGet.FanDataResult.running);
                ViewFacade_Sample.Instance.AddNotificationMessage(fanLatestGet.StatusMessage);
            };

            //ファンデータを取得できなかったの処理
            fanLatestGet.RequestErrorAction += () =>
            {
                ViewFacade_Sample.Instance.AddNotificationMessage(fanLatestGet.StatusMessage);
            };

            //最新のファンデータを取得するリクエストを実行する
            fanLatestGet.RequestOperation();
        }

        /// <summary>
        /// ファンの状態変更を送信する処理
        /// </summary>
        private void PostFanData(bool fanRunning)
        {
            //ファン状態を更新するリクエストの作成
            FanPost fanPost = new();

            //ファン状態を更新できたの処理
            fanPost.RequestCompletedAction += () =>
            {
                ViewFacade_Sample.Instance.AddNotificationMessage(fanPost.StatusMessage);
            };

            //ファン状態を更新できなかったの処理
            fanPost.RequestErrorAction += () =>
            {
                ViewFacade_Sample.Instance.AddNotificationMessage(fanPost.StatusMessage);
            };

            //ファン状態を更新するリクエストを実行する
            fanPost.RequestOperation(fanRunning);
        }
    }
}
