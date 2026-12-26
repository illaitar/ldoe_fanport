// PORTED_CLASS: Client.Cheats.CheatCoroutine
using UnityEngine;

namespace Client.Cheats
{
    public class CheatCoroutine : MonoBehaviour
    {
        // PORTED_RVA: 0x5351a94
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        // PORTED_RVA: 0x5351b00
        public CheatCoroutine()
        {
        }
    }
}
