// PORTED_CLASS: Assets.Core.GameStart
using System;
using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Utils.Runtime;

namespace Assets.Core
{
    public class GameStart : MonoBehaviour
    {
        [SerializeField]
        private float _kefirLogoShowTimeout;

        // PORTED_RVA: 0x53e2ca8
        private void Awake()
        {
            MainThreadSynchronizer.Init();
        }

        // PORTED_RVA: 0x53e2cf8
        public IEnumerator Start()
        {
            GameManager.StartTs = DateTime.Now;
            yield return null;
            Check();
            AsyncOperationHandle handle = Addressables.InitializeAsync();
            yield return new WaitUntil(() => !handle.IsValid() || handle.Status == AsyncOperationStatus.Succeeded || handle.Status == AsyncOperationStatus.Failed);
            yield return SceneLoader.LoadStartSceneAsync(_kefirLogoShowTimeout).WaitByRoutine();
        }

        // PORTED_RVA: 0x53e2d8c
        public void Update()
        {
            MainThreadSynchronizer.CompleteInMainThread();
        }

        // PORTED_RVA: 0x53e2ddc
        private bool Check()
        {
            CheatsChecker.FullCheck();
            return true;
        }

        // PORTED_RVA: 0x53e2e34
        public GameStart()
        {
        }
    }
}
