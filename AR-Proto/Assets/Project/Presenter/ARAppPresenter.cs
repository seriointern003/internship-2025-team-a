using Intern2022_AR.View;
using Intern2022_AR.Model.Logic;

namespace Intern2022_AR.Presenter
{
    //ARアプリのプレゼンターの処理
    public class ARAppPresenter{

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ARAppPresenter()
        {
        }

        /// <summary>
        /// ARアプリのプレゼンターの初期化の処理
        /// </summary>
        public void Inititialize()
        {
            if (ViewFacade.Instance.GetData == null) ViewFacade.Instance.GetData += UpdateData;
            if (ViewFacade.Instance.FanControl == null) ViewFacade.Instance.FanControl += PostFanData;
        }

        /// <summary>
        /// ARパネルデータを更新する処理
        /// </summary>
        private void UpdateData()
        {
            GetTemperatureLatestData();
            GetHumidityLatestData();
            GetDiscomfortLatestData();
            GetFanLatestData();
        }

        /// <summary>
        /// 温度データを取得する
        /// </summary>
        private void GetTemperatureLatestData()
        {
            //最新の温度データを取得するリクエストの作成
            TemperatureLatestGet temperatureLatestGet = new();

            //温度データを取得できたの処理
            temperatureLatestGet.RequestCompletedAction += () =>
            {
                ViewFacade.Instance.ARPanelUpdateTemperature(temperatureLatestGet.TemperatureDataResult.temperature);
                ViewFacade.Instance.AddNotificationMessage(temperatureLatestGet.StatusMessage);
            };

            //温度データを取得できなかったの処理
            temperatureLatestGet.RequestErrorAction += () =>
            {
                ViewFacade.Instance.AddNotificationMessage(temperatureLatestGet.StatusMessage);
            };

            //最新の温度データを取得するリクエストを実行する
            temperatureLatestGet.RequestOperation();
        }

        /// <summary>
        /// 湿度データを取得する
        /// </summary>
        private void GetHumidityLatestData()
        {
            //最新の湿度データを取得するリクエストの作成
            HumidityLatestGet humidityLatestGet = new();

            //湿度データを取得できたの処理
            humidityLatestGet.RequestCompletedAction += () =>
            {
                ViewFacade.Instance.ARPanelUpdateHumidity(humidityLatestGet.HumidityDataResult.humidity);
                ViewFacade.Instance.AddNotificationMessage(humidityLatestGet.StatusMessage);
            };

            //湿度データを取得できなかったの処理
            humidityLatestGet.RequestErrorAction += () =>
            {
                ViewFacade.Instance.AddNotificationMessage(humidityLatestGet.StatusMessage);
            };

            //最新の湿度データを取得するリクエストを実行する
            humidityLatestGet.RequestOperation();
        }

        /// <summary>
        /// 不快指数データを取得する
        /// </summary>
        private void GetDiscomfortLatestData()
        {
            //最新の不快指数データを取得するリクエストの作成
            DiscomfortLatestGet discomfortLatestGet = new();

            //不快指数データを取得できたの処理
            discomfortLatestGet.RequestCompletedAction += () =>
            {
                ViewFacade.Instance.ARPanelUpdateDiscomfortIndex(discomfortLatestGet.DiscomfortDataResult.discomfort);
                ViewFacade.Instance.AddNotificationMessage(discomfortLatestGet.StatusMessage);
            };

            //不快指数データを取得できなかったの処理
            discomfortLatestGet.RequestErrorAction += () =>
            {
                ViewFacade.Instance.AddNotificationMessage(discomfortLatestGet.StatusMessage);
            };

            //不快指数のデータを取得するリクエストを実行する
            discomfortLatestGet.RequestOperation();
        }

        /// <summary>
        /// ファンのデータを取得する
        /// </summary>
        private void GetFanLatestData()
        {
            //最新のファンデータを取得するリクエストの作成
            FanLatestGet fanLatestGet = new();

            //ファンのデータを取得できたの処理
            fanLatestGet.RequestCompletedAction += () =>
            {
                ViewFacade.Instance.ARPanelUpdateFanStatus(fanLatestGet.FanDataResult.running);
                ViewFacade.Instance.AddNotificationMessage(fanLatestGet.StatusMessage);
            };

            //ファンデータを取得できなかったの処理
            fanLatestGet.RequestErrorAction += () =>
            {
                ViewFacade.Instance.AddNotificationMessage(fanLatestGet.StatusMessage);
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
                ViewFacade.Instance.AddNotificationMessage(fanPost.StatusMessage);
            };

            //ファン状態を更新できなかったの処理
            fanPost.RequestErrorAction += () =>
            {
                ViewFacade.Instance.AddNotificationMessage(fanPost.StatusMessage);
            };

            //ファン状態を更新するリクエストを実行する
            fanPost.RequestOperation(fanRunning);
        }
    }
}
