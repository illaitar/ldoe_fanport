using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Core.Game.Input.View
{
    public class ControlsGroupViewDescription : Description
    {
        public Dictionary<string, SingleControlViewDescription> ControlViews { get; }

        public ControlsGroupViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ControlViews = new Dictionary<string, SingleControlViewDescription>();
            IList<object> controls = descrNode.GetArray("controls");
            for (int i = 0; i < controls.Count; i++)
            {
                SingleControlViewDescription view = new SingleControlViewDescription(controls.GetNode(i));
                ControlViews[view.ActionMapName + "/" + view.ActionName + "/" + view.CompositePart] = view;
            }
        }
    }
}
