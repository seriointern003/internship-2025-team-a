using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

namespace Intern2022_AR.View
{
    /// <summary>
    /// 通知ウィンドウのロジック
    /// </summary>
    public class NotificationWindowView : MonoBehaviour, IPointerClickHandler
    {
        //ダブルクリックを認識する変数
        private int _clicks = 0; //クリック数
        private float _clickTime = 0f; //クリックした時刻

        //～～ダブルクリックではなくても、大丈夫～～
        private readonly float _doubleClickInterval = 0.25f; //ダブルクリックの間隔　

        //通知ウィンドウを操作するフラグ
        private bool _isExpanded = false; //通知ウィンドウは拡大するかどうか

        //通知ウィンドウをカスタマイズする用の変数
        [SerializeField] private GameObject _messagePrefab; //通知メッセージのPrefab
        [SerializeField] private float _normalWindowLength = 140; //通常の場合の通知ウィンドウの長さ
        [SerializeField] private float _expandWindowLength = 1500;  //拡張する場合の通知ウィンドウの長さ

        //----------------------------------------------------------------------------------
        //コード開発
        //　→　[SerializeField]がついている変数にUnity側のInspectorから設定するのを、忘れないで！
        //     今回は特に _messagePrefabのこと
        //----------------------------------------------------------------------------------

        //通知ウィンドウの表示を操作するための要素
        private readonly string _contentGameObject = ""; //コンテンツの相対位置
        private RectTransform _content; //コンテンツ
        private RectTransform _rectTransform; //通知ウィンドウのメインコンポーネント
        private ScrollRect _scrollRect; //通知ウィンドウのスクロールコンポーネント
        private float _windowWidth; //ウィンドウの幅
        private Text _messages; //通知メッセージコンポーネント

        /// <summary>
        /// 通知ウィンドウにクリックされることを認識用のイベント
        /// </summary>
        /// <param name="eventData">イベントデータ</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //  （通知ウィンドウがクリックされた際に、↓が実行される）
            //　→　_clicksを増やす
            //　→　_clickTimeが現時点を記録する
            //----------------------------------------------------------------------------------
        }

        /// <summary>
        ///起動する処理
        /// </summary>
        void Start()
        {
            //初期化処理
            //----------------------------------------------------------------------------------
            //コード開発
            //　→　全ての変数に初期値を設定する
            //　　　・_content
            //　　　・_rectTransform
            //　　　・_windowWidth
            //　　　・_scrollRect
            //　　　・_scrollRect.verticalScrollbarVisibilityをAutohideに設定する
            //----------------------------------------------------------------------------------

            //コンテンツを初期化する
            if(_content != null)
            {
                if (_content.transform.childCount > 0 && _content != null)
                {
                    foreach (Transform child in _content.transform)
                    {
                        GameObject.Destroy(child.gameObject);
                    }
                }
                _messages = Instantiate(_messagePrefab, _content).GetComponent<Text>();
                _messages.text = "";
            }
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
            //----------------------------------------------------------------------------------
            //コード開発
            //　（今回のタッチ処理は、シングル：拡大　ダブル：縮小　                                                     ）
            //　（　→　↓に行く前に、どうやってシングルとダブルを判定するのかを考えてください　                               ）
            //　（　＊ヒント：クリック数　 _click、　クリックした時刻　_clickTime、ダブルクリックの間隔　_doubleClickInterval）
            //　→　シングルクリックを判定する処理
            //　　　・　_isExpandedをチェックする
            //　　　・　_isExpandedを直す
            //　　　・　通知ウィンドウの表示のロジック　NotificationWindowOperationを実行する
            //　　　・　クリック数を「0」に初期化する
            //　→　ダブルクリック・他のクリックを判定する処理
            //　　　・　_isExpandedをチェックする
            //　　　・　_isExpandedを直す
            //　　　・　通知ウィンドウの表示のロジック　NotificationWindowOperationを実行する
            //　　　・　クリック数を「0」に初期化する
            //----------------------------------------------------------------------------------
        }

        /// <summary>
        /// 通知ウィンドウの表示のロジック
        /// </summary>
        /// <param name="isExpand"></param>
        private void NotificationWindowOperation(bool isExpand)
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //　→　通知ウィンドウのサイズ　_rectTransform.sizeDelta　を変更する（_expandWindowLength　か　_normalWindowLength）
            //　→　縦のスクロール　_scrollRect.vertical　を有効・無効する
            //　→　縦スクロールバー　 _scrollRect.verticalScrollbarVisibility　を　permanent　か　autohide
            //----------------------------------------------------------------------------------
        }

        /// <summary>
        /// メッセージを追加する処理
        /// </summary>
        public void AddMessage(string message)
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //　→　メッセージが空かどうかをチェックする　→　空の場合　return;
            //　→　_messagesの量を制限する処理 （多すぎると、ゲームはクラッシュする）
            //　　　→　_messagesを分割して、リストとしてチェックする　（どうやって分割するか、考えてください）
            //　　　→　リストの長さを数えて、制限量（1000ぐらい）をチェックする
            //　　　　　→　メッセージのリストを少なくする　（後ろ半分の古いメッセージを削除する）
            //　　　　　→　メッセージのリストの値を_messagesに設定する
            //　→　新しいメッセージを_messagesの最前列に追加する
            //----------------------------------------------------------------------------------
        }
    }
}