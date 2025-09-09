namespace Intern2022_AR.View
{
    /// <summary>
    /// ARパネルの設定する用の変数とテンプレート
    /// </summary>
    public static class ARPanelConfiguration
    {
        //!!!次の項目の値を修正しないといけない！！！
        //UIのゲームオブジェクト名とARPanelのゲームオブジェクトに対する相対位置
        public readonly static string PanelGameObject = "";
        public readonly static string StatusTextGameObject = "";
        public readonly static string DiscomfortIndexTextGameObject = "";
        public readonly static string ImageGameObject = "";
        public readonly static string MessageTextGameObject = "";
        public readonly static string ButtonTextGameObject = "";

        /// <summary>
        /// ARパネルのボタンのテキストのテンプレート
        /// </summary>
        /// <param name="isFanActive">ファンの状態</param>
        /// <returns>ボタンのテキスト</returns>
        public static string ButtonText(bool isFanActive)
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //  →　isFanActiveによって、ファンを消すか点けるかを判定する
            //　→　判定した結果：「ファンを消す・点ける」　を　returnする（↓のReturnを修正して下さい）
            //----------------------------------------------------------------------------------
            return "";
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
            //----------------------------------------------------------------------------------
            //コード開発
            //  →　isFanActiveによって、ONかOFFの状態を判定する
            //　→　温度、湿度、ファンのテキストを作成する　（ヒント：改行は<br>）
            //　→　テキスト　を　returnする（↓のReturnを修正して下さい）
            //----------------------------------------------------------------------------------
            return "";
        }

        /// <summary>
        /// ARパネルの不快指数のテキストのテンプレート
        /// </summary>
        /// <param name="discomfort">不快指数</param>
        /// <returns>不快指数のテキストのテンプレート</returns>
        public static string DiscomfortText(float discomfort)
        {
            //----------------------------------------------------------------------------------
            //コード開発
            //  →　不快イメージの上にあるテキストを作成する
            //　→　テキスト を returnする（↓のReturnを修正して下さい）
            //----------------------------------------------------------------------------------
            return "";
        }
    }
}
