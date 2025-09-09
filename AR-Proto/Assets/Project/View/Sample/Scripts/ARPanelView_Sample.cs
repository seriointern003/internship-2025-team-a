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
    public class ARPanelView_Sample : MonoBehaviour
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
        private List<DiscomfortUISetting_Sample> _discomfortIndexUISettings;

        [Tooltip("パネルを更新する頻度（秒）")]
        [SerializeField]
        private float _panelUpdateFrequency = 2.0f;
        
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
            _arPanelBackground = transform.Find(ARPanelConfiguration_Sample.PanelGameObject).GetComponent<Image>();
            _statusText = transform.Find(ARPanelConfiguration_Sample.StatusTextGameObject).GetComponent<TextMeshProUGUI>();
            _discomfortText = transform.Find(ARPanelConfiguration_Sample.DiscomfortIndexTextGameObject).GetComponent<TextMeshProUGUI>();
            _discomfortImage = transform.Find(ARPanelConfiguration_Sample.ImageGameObject).GetComponent<Image>();
            _discomfortMessageText = transform.Find(ARPanelConfiguration_Sample.MessageTextGameObject).GetComponent<TextMeshProUGUI>();
            _buttonText = transform.Find(ARPanelConfiguration_Sample.ButtonTextGameObject).GetComponent<TextMeshProUGUI>();
            _timer = _panelUpdateFrequency;

            //最初のARパネルの更新
            UpdateARPanelDisplay();
        }

        /// <summary>
        /// フレーム事の処理
        /// </summary>
        private void Update()
        {
            //定期的にデータを取得する処理
            _timer -= Time.deltaTime;
            if (_timer < 0)
            {
                GetData?.Invoke();
                _timer = _panelUpdateFrequency;
            }

            //パネルの表示も更新する
            if (IsUpdated) UpdateARPanelDisplay();
        }

        /// <summary>
        /// ARパネルを更新する処理
        /// </summary>
        public void UpdateARPanelDisplay()
        {
            //不快指数は、設定する範囲に入っているかどうかの確認
            bool validDiscomfortIndex = false;

            //不快指数による、パネルの変化の処理
            foreach (var setting in _discomfortIndexUISettings)
            {
                //不快指数は設定範囲内ならば、UIの設定変化を行う
                if (setting.LowerDiscomfortIndex < _discomfortIndex && setting.UpperDiscomfortIndex >= _discomfortIndex)
                {
                    _arPanelBackground.color = setting.PanelBackgroundColor;
                    _discomfortImage.sprite = setting.DiscomfortImage;
                    _discomfortMessageText.text = setting.DiscomfortMessage;
                    _buttonText.text = ARPanelConfiguration_Sample.ButtonText(_isFanRunning);
                    validDiscomfortIndex = true;
                    break;
                }
            }

            //不快指数が設定範囲に入っていない場合、処理を行わない
            if (!validDiscomfortIndex) return;

            //パネル上の温度と湿度とファンの状態を更新する
            _statusText.text = ARPanelConfiguration_Sample.StatusText(_temperature, _humidity, _isFanRunning);

            //パネル上の不快指数を更新する
            _discomfortText.text = ARPanelConfiguration_Sample.DiscomfortText(_discomfortIndex);

            IsUpdated = false;
        }

        /// <summary>
        /// ファンボタンをクリックする処理
        /// </summary>
        public void FanButtonClick()
        {
            FanControl?.Invoke(!_isFanRunning);
        }
    }
}
