using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

namespace Intern2022_AR.View
{
    /// <summary>
    /// 通知ウィンドウのロジック
    /// </summary>
    public class NotificationWindowView_Sample : MonoBehaviour, IPointerClickHandler
    {
        //ダブルクリックを認識する変数
        private int _clicks = 0; //クリック数
        private float _clickTime = 0f; //クリックした時刻
        private readonly float _doubleClickInterval = 0.25f; //ダブルクリックの間隔

        //通知ウィンドウのサイズのフラグ
        private bool _isExpanded = false;

        //通知ウィンドウをカスタマイズする用の変数
        [SerializeField] private GameObject _messagePrefab; //通知メッセージのPrefab
        [SerializeField] private float _normalWindowLength = 140; //通常の場合の通知ウィンドウの長さ
        [SerializeField] private float _expandWindowLength = 1500;  //拡張する場合の通知ウィンドウの長さ

        //通知ウィンドウの表示を操作するための要素
        private readonly string _contentGameObject = "Viewport/Content"; //コンテンツの相対位置
        private RectTransform _content; //コンテンツ
        private RectTransform _rectTransform; //通知ウィンドウのメインコンポネント
        private ScrollRect _scrollRect; //通知ウィンドウのスクロールコンポネント
        private float _windowWidth; //ウィンドウの幅
        private Text _messages; //通知メッセージコンポーネント

        /// <summary>
        /// 通知ウィンドウにクリッククリックされることを認識用のイベント
        /// </summary>
        /// <param name="eventData">イベントデータ</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            _clicks++; //クリック数を増やす
            _clickTime = Time.time; //クリックのタイムスタンプを記録する
        }

        /// <summary>
        ///起動する処理
        /// </summary>
        void Start()
        {
            //初期化処理
            _content = transform.Find(_contentGameObject).GetComponent<RectTransform>();
            _rectTransform = GetComponent<RectTransform>();
            _windowWidth = _rectTransform.sizeDelta.x;
            _scrollRect = GetComponent<ScrollRect>();
            _scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            //コンテンツを初期化する
            if(_content.transform.childCount > 0)
            {
                foreach(Transform child in _content.transform)
                {
                    GameObject.Destroy(child.gameObject);
                }
            }
            _messages = Instantiate(_messagePrefab, _content).GetComponent<Text>();
            _messages.text = "";
        }

        /// <summary>
        /// 各フレームで実行する処理
        /// </summary>
        private void Update()
        {
            ClickCheck();
        }

        /// <summary>
        /// 通知ウィンドウにクリックの種類を判定する処理
        /// </summary>
        private void ClickCheck()
        {
            //シングルクリックの場合
            if (_clicks == 1 && Time.time - _clickTime > _doubleClickInterval)
            {
                if (!_isExpanded)
                {
                    _isExpanded = true;
                    NotificationWindowOperation(_isExpanded);
                }
                _clicks = 0;
            }

            //ダブルクリックの場合
            else if (_clicks == 2)
            {
                if (_isExpanded)
                {
                    _isExpanded = false;
                    NotificationWindowOperation(_isExpanded);
                }
                _clicks = 0;
            }
        }

        /// <summary>
        /// 通知ウィンドウの表示のロジック
        /// </summary>
        /// <param name="isExpand">拡大かどうか</param>
        private void NotificationWindowOperation(bool isExpand)
        {
            //通知ウィンドウの長さの変化する
            _rectTransform.sizeDelta = new Vector2(_windowWidth, isExpand ? _expandWindowLength : _normalWindowLength);

            //縦のスクロールを有効・無効にする
            _scrollRect.vertical = isExpand;

            //縦スクロールバーを表示・非表示する
            _scrollRect.verticalScrollbarVisibility = isExpand ? ScrollRect.ScrollbarVisibility.Permanent : ScrollRect.ScrollbarVisibility.AutoHide;
        }

        /// <summary>
        /// メッセージを追加する処理
        /// </summary>
        public void AddMessage(string message)
        {
            //メッセージの空かどうかの確認
            if (string.IsNullOrEmpty(message)) return;

            //メッセージ量を制限する処理
            string[] messagesList = _messages.text.Split(Environment.NewLine);
            if(messagesList.Length > 1000)
            {
                Array.Resize(ref messagesList, 500);
                _messages.text = string.Join(Environment.NewLine, messagesList);
            }

            //メッセージを追加する
            if(_messages != null) _messages.text = _messages.text.Insert(0, message + "\n");
        }
    }
}