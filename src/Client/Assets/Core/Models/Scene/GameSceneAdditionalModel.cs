// PORTED_CLASS: Assets.Core.Models.Scene.GameSceneAdditionalModel
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Scenes;
using Assets.Core.Manager;
using Assets.Core.Models.Scene.View;
using UnityEngine;

namespace Assets.Core.Models.Scene
{
    public class GameSceneAdditionalModel : GameSceneModelBase
    {
        private readonly GameSceneAdditiveView _gameSceneView;

        // PORTED_RVA: 0x5c08b74
        public override GameSceneView View => _gameSceneView;

        // PORTED_RVA: 0x5c08b7c
        public GameSceneAdditiveView AdditiveView => _gameSceneView;

        // PORTED_RVA: 0x5c08b84
        public GameSceneAdditionalModel(GameManager manager, GameSceneAdditiveView view) : base(manager)
        {
            _gameSceneView = view;
            SceneModelIDs = new List<string> { _gameSceneView.Id };
            foreach (KeyValuePair<string, string> pair in _gameSceneView.Scenes)
            {
                SceneModelIDs.Add(pair.Value);
            }
            SceneUnloadResolver = _manager.References.SceneUnloadResolvers[_gameSceneView.SceneUnloadResolverId];
        }

        // PORTED_RVA: 0x5c08f24
        protected override IMainSceneController GetMainController()
        {
            IMainSceneController mainController = (IMainSceneController)GetSceneController();
            foreach (KeyValuePair<string, string> pair in _gameSceneView.Scenes)
            {
                GameSceneView sceneView = _manager.References.SceneViews[pair.Value];
                ISceneController childController = GameObject.Find(sceneView.MainScene.ControllerName).GetComponent<ISceneController>();
                mainController.AddChild(pair.Key, childController);
            }
            return mainController;
        }
    }
}
