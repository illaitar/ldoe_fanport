// PORTED_CLASS: Assets.Core.Models.Scene.GameSceneRequirementNameModel
using System;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Scene.View;

namespace Assets.Core.Models.Scene
{
    public class GameSceneRequirementNameModel : GameSceneSimpleModel
    {
        private readonly GameSceneRequirementNameView _requirementNameView;

        // PORTED_RVA: 0x5c09860
        public GameSceneRequirementNameModel(GameManager manager, GameSceneRequirementNameView gameSceneView) : base(manager, gameSceneView)
        {
            _requirementNameView = gameSceneView;
        }

        // PORTED_RVA: 0x5c09a0c
        public override string GetSceneName()
        {
            foreach (Tuple<IRequirement, string> item in _requirementNameView.SceneNames)
            {
                if (item.Item1.Check(_manager.Player))
                {
                    return item.Item2;
                }
            }
            throw new Exception("scene " + View.Id + " type requirement_name all requirement return false");
        }
    }
}
