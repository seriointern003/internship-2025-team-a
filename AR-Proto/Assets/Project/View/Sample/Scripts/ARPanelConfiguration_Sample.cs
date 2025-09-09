namespace Intern2022_AR.View
{
    /// <summary>
    /// ARパネルの設定する用の変数とテンプレート
    /// </summary>
    public static class ARPanelConfiguration_Sample
    {
        //UIのゲームオブジェクト名とARPanelのゲームオブジェクトに対する相対位置
        public readonly static string PanelGameObject = "Panel";
        public readonly static string StatusTextGameObject = "Panel/StatusText";
        public readonly static string DiscomfortIndexTextGameObject = "Panel/DiscomfortIndexText";
        public readonly static string ImageGameObject = "Panel/Image";
        public readonly static string MessageTextGameObject = "Panel/MessageText";
        public readonly static string ButtonTextGameObject = "Panel/Button/Text (TMP)";

        /// <summary>
        /// ARパネルのボタンのテキストのテンプレート
        /// </summary>
        /// <param name="isFanActive">ファンの状態</param>
        /// <returns>ボタンのテキスト</returns>
        public static string ButtonText (bool isFanActive)
        {
            string fanStatusText = isFanActive ? "消す" : "点ける";
            return "ファンを" + fanStatusText;
        }

        /// <summary>
        /// ARパネルの温度・湿度・ファンの状態のテキストテンプレート
        /// </summary>
        /// <param name="temperature">温度</param>
        /// <param name="humidity">湿度</param>
        /// <param name="isFanActive">ファンの状態</param>
        /// <returns>温度・湿度・ファンの状態のテキストテンプレート</returns>
        public static string StatusText(float temperature, float humidity, bool isFanActive)
        {
            string fanCondition = isFanActive ? "ON" : "OFF";
            string status = "温度　：" + temperature + "℃<br>"
                + "湿度　：" + humidity + "%<br>"
                + "ファン：" + fanCondition;
            return status;
        }

        /// <summary>
        /// ARパネルの不快指数のテキストのテンプレート
        /// </summary>
        /// <param name="discomfort">不快指数</param>
        /// <returns>不快指数のテキストのテンプレート</returns>
        public static string DiscomfortText(float discomfort)
        {
            return "不快指数　" + discomfort;
        }
    }
}
