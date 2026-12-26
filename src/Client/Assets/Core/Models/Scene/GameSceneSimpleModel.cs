// PORTED_CLASS: Assets.Core.Models.Scene.GameSceneSimpleModel
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Scene.View;

namespace Assets.Core.Models.Scene
{
    public class GameSceneSimpleModel : GameSceneModelBase
    {
        private readonly GameSceneView _gameSceneView;

        // PORTED_RVA: 0x5c09cb8
        public override GameSceneView View => _gameSceneView;

        // PORTED_RVA: 0x5c0988c
        public GameSceneSimpleModel(GameManager manager, GameSceneView gameSceneView) : base(manager)
        {
            _gameSceneView = gameSceneView;
            SceneModelIDs = new List<string> { _gameSceneView.Id };
            SceneUnloadResolver = _manager.References.SceneUnloadResolvers[_gameSceneView.SceneUnloadResolverId];
        }

        // PORTED_RVA: 0x5c09cc0
        protected override IMainSceneController GetMainController()
        {
            return (IMainSceneController)GetSceneController();
        }
    }
}
