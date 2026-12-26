// PORTED_CLASS: Assets.Core.Game.Scenes.SceneControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Game.Scenes
{
    public abstract class SceneControllerBase : ControllerBase, ISceneController
    {
        protected GameManager _manager;
        protected readonly Dictionary<string, ISceneController> _childScenes = new Dictionary<string, ISceneController>();
        protected string _sceneName;

        public event Action OnInited;

        // PORTED_RVA: 0x48285cc
        public void Init(GameManager manager)
        {
            if (!InitedController)
            {
                CallInited();
                _manager = manager;
                OnInit(manager);
            }
        }

        protected abstract void OnInit(GameManager manager);

        // PORTED_RVA: 0x4828620
        public void AddChild(string id, ISceneController controller)
        {
            _childScenes.Add(id, controller);
        }

        // PORTED_RVA: 0x4828688
        public virtual void OnSceneLoad(GameManager manager, string sceneName)
        {
            _sceneName = sceneName;
        }

        // PORTED_RVA: 0x4828694
        public virtual IEither<Unit, ISceneController> GetChildSceneController(string id)
        {
            if (_childScenes.TryGetValue(id, out ISceneController controller))
            {
                return new Right<Unit, ISceneController>(controller);
            }

            return new Left<Unit, ISceneController>(Unit.unit);
        }

        // PORTED_RVA: 0x48287a0
        public virtual void OnSceneUnload()
        {
        }

        // PORTED_RVA: 0x4827920
        protected void CallInitCompleted()
        {
            OnInited?.Invoke();
        }

        // PORTED_RVA: 0x482797c
        protected SceneControllerBase()
        {
        }
    }
}
