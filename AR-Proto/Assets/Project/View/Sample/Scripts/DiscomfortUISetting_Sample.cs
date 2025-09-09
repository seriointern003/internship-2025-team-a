using UnityEngine;
using System;

namespace Intern2022_AR.View
{
    /// <summary>
    /// 不快指数でARパネルをカストマイズする要素
    /// </summary>
    [Serializable]
    public class DiscomfortUISetting_Sample
    {
        [Tooltip("不快指数の下限")]
        public float LowerDiscomfortIndex;

        [Tooltip("不快指数の上限")]
        public float UpperDiscomfortIndex;

        [Tooltip("パネル背景の色")]
        public Color PanelBackgroundColor;

        [Tooltip("不快の画像")]
        public Sprite DiscomfortImage;

        [Tooltip("不快メッセージ")]
        public string DiscomfortMessage;
    }
}
