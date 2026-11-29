using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace RandomLab
{
    /// <summary>
    /// 第 2 章示範用：場景一開始就 Random.InitState(seed)。按 R 重新載入場景，
    /// 用同一個 seed、照同樣的順序開槍，暴擊順序會完全一樣。
    /// 把 RandomThief 打開，就會發現「同一個 seed」不夠——任何人都可以從全域 Random 偷抽一張。
    /// </summary>
    [DefaultExecutionOrder(-1000)] // 比其他所有東西都早，seed 才會在任何人抽之前設好
    public class SeedController : MonoBehaviour
    {
        [SerializeField] private bool useSeed = true;
        [SerializeField] private int seed = 12345;

        public int Seed => seed;
        public bool UseSeed => useSeed;

        private void Awake()
        {
            if (useSeed)
                Random.InitState(seed);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
