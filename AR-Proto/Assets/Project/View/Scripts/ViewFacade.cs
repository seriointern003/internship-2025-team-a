using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace Intern2022_AR.View
{
    /// <summary>
    /// ビューファサード(Singleton)
    /// </summary>
    public sealed class ViewFacade
    {
        //Singletonの設定
        private static ViewFacade _instance;
        public static ViewFacade Instance
        {
            get
            {
                if (_instance == null) _instance = new ViewFacade();
                return _instance;
            }
        }

        //通知ウィンドウコンポネント
        private readonly NotificationWindowView _notificationWindowView;
        
        //ARイメージトラッキングのコンポネント
        private readonly ARTrackedImageManager _arTrackedImageManager;

        //生成するARパネルのコンポネント
        private ARPanelView _arPanelView = null;

        //データ（温度・湿度・不快指数・ファンの状態）を取得する用のイベント
        public Action GetData = null;

        //ファンのデータをポストする用のイベント
        public Action<bool> FanControl = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        private ViewFacade()
        {
            //初期化
            _notificationWindowView = GameObject.Find("UI/Canvas-Overlay/NotificationWindow").GetComponent<NotificationWindowView>();
            _arTrackedImageManager = GameObject.Find("XR Origin").GetComponent<ARTrackedImageManager>();

            //イメージトラッキングのイベント
            _arTrackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }

        /// <summary>
        /// トラッキングイメージの変化のイベント
        /// </summary>
        /// <param name="eventArgs">トラッキングイメージの変化の情報</param>
        private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
        {
            //トラッキングしたイメージを認知して、生成したARパネルのコンポネントを設定する
            if (eventArgs.added.Count > 0 && _arPanelView == null)
            {
                // ARパネルコンポーネントを検索してイベントフック
                _arPanelView = eventArgs.added[0].transform.Find("ARPanel").gameObject.GetComponent<ARPanelView>();

                //ARパネルのイベントをビューファインダーのイベントとフックする
                _arPanelView.GetData += RequestGetData;
                _arPanelView.FanControl += RequestFanControl;

                //ARパネルが生成してから、初めのデータの取得
                RequestGetData();
            }
        }

        /// <summary>
        /// データを取得するリクエスト
        /// </summary>
        private void RequestGetData()
        {
            GetData?.Invoke();
        }

        /// <summary>
        /// ファンを制御するリクエスト
        /// </summary>
        private void RequestFanControl(bool fanRunning)
        {
            FanControl?.Invoke(fanRunning);
        }

        /// <summary>
        /// 通知メッセージを追加する処理
        /// </summary>
        /// <param name="message">通知メッセージ</param>
        public void AddNotificationMessage (string message)
        {
            _notificationWindowView.AddMessage(message);
        }

        /// <summary>
        /// ARパネルの温度データを更新する処理
        /// </summary>
        /// <param name="temperature">温度データ</param>
        public void ARPanelUpdateTemperature(float temperature)
        {
            if (_arPanelView == null) return;
            _arPanelView.Temperature = temperature;
        }

        /// <summary>
        /// ARパネルの湿度データを更新する処理
        /// </summary>
        /// <param name="humidity">湿度のデータ</param>
        public void ARPanelUpdateHumidity(float humidity)
        {
            if (_arPanelView == null) return;
            _arPanelView.Humidity = humidity;
        }

        /// <summary>
        /// ARパネルのファンの状況データを更新する処理
        /// </summary>
        /// <param name="fanStatus">ファンの状況のデータ</param>
        public void ARPanelUpdateFanStatus(bool fanStatus)
        {
            if (_arPanelView == null) return;
            _arPanelView.IsFanRunning = fanStatus;
        }

        /// <summary>
        /// ARパネルの不快指数データを更新する処理
        /// </summary>
        /// <param name="discomfortIndex">不快指数のデータ</param>
        public void ARPanelUpdateDiscomfortIndex(float discomfortIndex)
        {
            if (_arPanelView == null) return;
            _arPanelView.DiscomfortIndex = discomfortIndex;
        }

    }
}
