// PORTED_CLASS: Assets.Core.Models.Scene.GameSceneModelBase
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using Assets.Core.Models.Scene.View;
using UnityEngine;

namespace Assets.Core.Models.Scene
{
    public abstract class GameSceneModelBase : IScene
    {
        public Action<GameSceneModelBase> OnShown;
        protected readonly GameManager _manager;
        private IDictionary<string, object> _param = new Dictionary<string, object>(0);
        private bool _inited;

        // PORTED_RVA: 0x5c0928c
        public bool IsShown { get; private set; }

        // PORTED_RVA: 0x5c0929c
        public bool IsInited => _inited;

        // PORTED_RVA: 0x5c092a4
        public IMainSceneController SceneController { get; private set; }

        // PORTED_RVA: 0x5c092b4
        public List<string> SceneModelIDs { get; protected set; }

        // PORTED_RVA: 0x5c092c4
        public SceneUnloadResolver SceneUnloadResolver { get; protected set; }

        public abstract GameSceneView View { get; }

        // PORTED_RVA: 0x5c08e84
        protected GameSceneModelBase(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5c092d4
        public IEnumerator Show()
        {
            _inited = false;
            SceneController = GetMainController();
            SceneController.OnInited += OnSceneInited;
            SceneController.Init(_manager);
            IsShown = true;
            while (!_inited)
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x5c09368
        public void Dispose()
        {
            IsShown = false;
            Clear();
        }

        // PORTED_RVA: 0x5c09218
        public ISceneController GetSceneController()
        {
            return GameObject.Find(View.MainScene.ControllerName).GetComponent<ISceneController>();
        }

        // PORTED_RVA: 0x5c09428
        public void SetParam(IDictionary<string, object> param)
        {
            _param = param;
        }

        // PORTED_RVA: 0x5c09430
        public virtual string GetSceneName()
        {
            return View.MainScene.Name;
        }

        // PORTED_RVA: 0x5c09370
        private void Clear()
        {
            ClearParams();
            SceneController?.Dispose();
            SceneController = null;
        }

        // PORTED_RVA: 0x5c094dc
        private void OnSceneInited()
        {
            _inited = true;
            SceneController.OnInited -= OnSceneInited;
            ClearParams();
            CallShow();
        }

        // PORTED_RVA: 0x66cf698
        protected T GetParam<T>(string key)
        {
            if (_param.TryGetValue(key, out object value))
            {
                return (T)value;
            }
            return default;
        }

        // PORTED_RVA: 0x5c0960c
        private void CallShow()
        {
            OnShown?.Invoke(this);
        }

        // PORTED_RVA: 0x5c0945c
        private void ClearParams()
        {
            _param = new Dictionary<string, object>(0);
        }

        protected abstract IMainSceneController GetMainController();
    }
}
