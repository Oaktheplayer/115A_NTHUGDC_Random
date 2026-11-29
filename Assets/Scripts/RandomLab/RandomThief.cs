using UnityEngine;

namespace RandomLab
{
    /// <summary>
    /// 第 2 章的「小偷」：每一幀從全域 Random 抽一個數（像是隨機飄動的粒子、隨機閒置動畫）。
    /// 每一幀的時間長度不一樣，所以開槍前被偷抽了幾次也不一樣——同一個 seed，暴擊順序就對不起來了。
    /// 解法：重要的系統用自己的 System.Random（或自己存一份 Random.State），不要跟別人共用。
    /// </summary>
    public class RandomThief : MonoBehaviour
    {
        [SerializeField] private bool stealEveryFrame = true;

        private void Update()
        {
            if (stealEveryFrame)
                Random.value.GetHashCode();
        }
    }
}
