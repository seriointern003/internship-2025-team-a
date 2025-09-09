using UnityEngine;

namespace Intern2022_AR.Presenter
{
    /// <summary>
    /// ARアプリを起動する用
    /// </summary>
    public class ARAppInitializer : MonoBehaviour
    {
        /// <summary>
        /// シーンの初期起動
        /// </summary>
        void Start()
        {
            //アプリは、入力が無くても、スリープしないように
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            //ARアプリのプレゼンターを起動する
            ARAppPresenter arAppPresenter = new();
            arAppPresenter.Inititialize();
        }
    }
}
