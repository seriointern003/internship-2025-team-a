using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace Intern2022_AR.View
{
    /// <summary>
    /// ARパネルのViewの処理
    /// </summary>
    public class ARPanelView : MonoBehaviour
    {
        //ARパネルの表示が更新されたかどうか
        public bool IsUpdated { get; private set; } = false;

        //温度
        private float _temperature;
        public float Temperature
        {
            get => _temperature;
            set
            {
                if (_temperature != value)
                {
                    _temperature = value;
                    IsUpdated = true;
                }
            }
        }

        //湿度
        private float _humidity;
        public float Humidity
        {
            get => _humidity;
            set
            {
                if (_humidity != value)
                {
                    _humidity = value;
                    IsUpdated = true;
                }
            }
        }

        //ファンの状態
        private bool _isFanRunning = false;
        public bool IsFanRunning
        {
            get => _isFanRunning;
            set
            {
                if (_isFanRunning != value)
                {
                    _isFanRunning = value;
                    IsUpdated = true;
                }
            }
        }

        //不快指数
        private float _discomfortIndex;
        public float DiscomfortIndex
        {
            get => _discomfortIndex;
            set
            {
                if (_discomfortIndex != value)
                {
                    _discomfortIndex = value;
                    IsUpdated = true;
                }
            }
        }

        //ARパネルの表示を操作するための要素
        private Image _arPanelBackground; //ARパネルのバックグラウンドのイメージ
        private TextMeshProUGUI _statusText; //温度・湿度・ファンの状態のデータのテキスト
        private TextMeshProUGUI _discomfortText; //不快指数のデータのテキスト
        private Image _discomfortImage; //不快のイメージ
        private TextMeshProUGUI _discomfortMessageText; //不快のメッセージ
        private TextMeshProUGUI _buttonText; //ボタンのテキスト

        [Tooltip("不快指数によって、UIの変化の設定")]
        [SerializeField]
        private List<DiscomfortUISetting> _discomfortIndexUISettings;

        [Tooltip("パネルを更新する頻度（秒）")]
        [SerializeField]
        private float _panelUpdateFrequency = 2.0f;

        //----------------------------------------------------------------------------------
        //コード開発
        //　→　[SerializeField]がついている変数にUnity側のInspectorから設定するのを、忘れないで！
        //     今回は特に _discomfortIndexUISettings のこと
        //----------------------------------------------------------------------------------

        //タイマー
        private float _timer;

        //温度・湿度・ファンの状況・不快指数を取得する処理のイベント
        public Action GetData;

        //ファンを制御するイベント
        public Action<bool> FanControl;

        /// <summary>
        /// ゲームオブジェクトができてからの起動の処理
        /// </summary>
        private void Start()
        {
            //カメライベントの設定
            GetComponent<Canvas>().worldCamera = Camera.main;

            //初期化処理
            //----------------------------------------------------------------------------------
            //コード開発
            //　→　全ての変数に初期値を設定する
            //     ・　_arPanelBackground
            //     ・　_statusText
            //     ・　_discomfortText
            //     ・　_discomfortImage
            //     ・　_discomfortMessageText
            //     ・　_buttonText
            //     ・　_timer　（_panelUpdateFrequencyの値に設定する。なぜか考えてください。）
            //----------------------------------------------------------------------------------

            //最初のARパネルの更新
            UpdateARPanelDisplay();
        }

        /// <summary>
        /// フレーム事の処理
        /// </summary>
        private void Update()
        {
            //定期的にデータを取得する処理
            //----------------------------------------------------------------------------------
            //コード開発
            //　→　_timerを用いて、フレーム毎の間隔時間を引き、値がマイナスになったら、
            //     ・　データを取得するイベントを実行する
            //     ・　_timerを元の値に戻す
            //----------------------------------------------------------------------------------

            //パネルの表示も更新する
            if (IsUpdated) UpdateARPanelDisplay();
        }

        /// <summary>
        /// ARパネルを更新する処理
        /// </summary>
        public void UpdateARPanelDisplay()
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //  →　Unity側から、_discomfortIndexUISettingsを設定したかどうかを確認する
            //　→　_discomfortIndexにどっちの_discomfortIndexUISettingsの項目が入っているかどうかを確認する
            //　　（確認するためのヒント：_discomfortIndexUISettingsの項目毎に、設定した不快指数の上限と下限を使う）
            //　→　確認出来てから、ARパネルのデザインを変更する
            //　　　・　バックグラウンドの色
            //　　　・　データの更新（温度、湿度、ファンの状態、不快指数） ー　（おすすめ）ARPanelConfigurationのStatusTextを利用する
            //                                                            →　StatusTextの中身を書かないと
            //　　　・　不快のイメージ
            //　　　・　不快のメッセージ　 ー　（おすすめ）ARPanelConfigurationのDiscomfortTextを利用する
            //                               →　DiscomfortTextの中身を書かないと
            //　　　・　ファンボタンのテキスト　 ー　（おすすめ）ARPanelConfigurationのButtonTextを利用する
            //                                    →　DiscomfortTextの中身を書かないと
            //　→　IsUpdated　を　更新する
            //----------------------------------------------------------------------------------
        }

        /// <summary>
        /// ファンボタンをクリックする処理
        /// </summary>
        public void FanButtonClick()
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //  →　Unity側から、ARパネルのボタンがこれの処理を実行するように、設定する
            //----------------------------------------------------------------------------------
            FanControl?.Invoke(!IsFanRunning);
        }
    }
}
