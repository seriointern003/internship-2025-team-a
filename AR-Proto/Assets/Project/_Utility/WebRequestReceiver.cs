using System.Collections;
using UnityEngine;

namespace Intern2022_AR.Utility
{
    /// <summary>
    /// ウェブリクエストの処理
    /// </summary>
    class WebRequestReceiver : MonoBehaviour
    {
        /// <summary>
        /// ウェブリクエストを実行する
        /// </summary>
        /// <param name="coroutine">リクエストの処理</param>
        public void Execute(IEnumerator coroutine)
        {
            StartCoroutine(coroutine);
        }
    }
}
