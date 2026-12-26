// PORTED_CLASS: I2.Loc.CoroutineManager
using System.Collections;
using UnityEngine;

namespace I2.Loc
{
    public class CoroutineManager : MonoBehaviour
    {
        private static CoroutineManager mInstance;

        // PORTED_RVA: 0x8c91a1c
        private static CoroutineManager pInstance
        {
            get
            {
                if (mInstance == null)
                {
                    GameObject gameObject = new GameObject("_Coroutiner");
                    gameObject.hideFlags = HideFlags.HideAndDontSave;
                    mInstance = gameObject.AddComponent<CoroutineManager>();
                    if (Application.isPlaying)
                    {
                        DontDestroyOnLoad(gameObject);
                    }
                }
                return mInstance;
            }
        }

        // PORTED_RVA: 0x8c91b88
        private void Awake()
        {
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        // PORTED_RVA: 0x8c8afc8
        public static Coroutine Start(IEnumerator coroutine)
        {
            return pInstance.StartCoroutine(coroutine);
        }

        // PORTED_RVA: 0x8c91c30
        public CoroutineManager()
        {
        }
    }
}
