// PORTED_CLASS: Assets.Core.Models.Scene.View.GameSceneRequirementNameView
using System;
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Models.Scene.View
{
    public class GameSceneRequirementNameView : GameSceneView
    {
        public readonly List<Tuple<IRequirement, string>> SceneNames;

        // PORTED_RVA: 0x5c0a328
        public GameSceneRequirementNameView(string id, IDictionary<string, object> node) : base(id, node)
        {
            IList<IDictionary<string, object>> nodeList = node.GetNodeList("scene_names");
            SceneNames = new List<Tuple<IRequirement, string>>(nodeList.Count);
            foreach (IDictionary<string, object> item in nodeList)
            {
                IRequirement requirement = BuildTypedDescription<IRequirement>(item.TryGetNode("requirement"));
                string name = item.GetString("name", "");
                SceneNames.Add(new Tuple<IRequirement, string>(requirement, name));
            }
        }
    }
}
