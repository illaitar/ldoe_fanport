// PORTED_CLASS: Assets.Core.Game.UI.UISubSceneController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    public abstract class UISubSceneController : ControllerBase, ISceneController
    {
        // PORTED_RVA: 0x47fe62c
        // PORTED_RVA: 0x47fe6c8
        public event Action OnInited;

        public abstract Canvas SceneUICanvas { get; }

        // PORTED_RVA: 0x47fe764
        public void Init(GameManager manager)
        {
            if (!InitedController)
            {
                CallInited();
                OnInit(manager);
                OnInited?.Invoke();
            }
        }

        // PORTED_RVA: 0x47fe7c8
        public override void Dispose()
        {
            if (InitedController)
            {
                CallDisposed();
                OnDispose();
            }
        }

        protected abstract void OnInit(GameManager manager);
        protected abstract void OnDispose();
        public abstract void AddChild(string id, ISceneController controller);
        public abstract void OnSceneLoad(GameManager manager, string sceneName);
        public abstract void OnSceneUnload();

        // PORTED_RVA: 0x47fe7fc
        protected UISubSceneController()
        {
        }
    }
}
