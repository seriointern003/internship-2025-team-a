using System.Collections;
using UnityEngine;

namespace Intern2022_AR.Utility
{
    /// <summary>
    /// ウェブリクエストのユーティリティ
    /// </summary>
    public static class WebRequestUtility
    {
        /// <summary>
        /// ウェブリクエストを実行する処理
        /// </summary>
        /// <param name="coroutine">実行したいウェブリクエストの処理</param>
        /// <returns>true = 実行できた、false = 実行できなかった</returns>
        public static bool WebRequestExecute(IEnumerator coroutine)
        {
            //UnityからWebRequestReceiverのコンポネントを取得する
            var webRequestReceiver = GameObject.Find("Utilities").GetComponent<WebRequestReceiver>();
            
            //コンポネントはみつかった場合
            if (webRequestReceiver != null)
            {
                //ウェブリクエストを実行する
                webRequestReceiver.Execute(coroutine);
                return true;
            }

            //コンポネントは見つからない場合
            return false;
        }
    }
}
