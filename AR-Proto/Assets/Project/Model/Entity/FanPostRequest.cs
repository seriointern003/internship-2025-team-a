using System;

namespace Intern2022_AR.Model.Entity
{
    /// <summary>
    /// ファンの状態を更新するリクエスト
    /// </summary>
    [Serializable]
    public class FanPostRequest
    {
        //ファンは回すかどうか
        public bool running;
    }
}
