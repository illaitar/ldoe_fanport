// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.SoundActions.CompositeSoundAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds.SoundActions
{
    public class CompositeSoundAction : global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction
    {
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction> _actions;

        // PORTED_RVA: 0x4ac4fbc
        public CompositeSoundAction(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> nodeList = global::Extensions.RawNodeExtension.GetNodeList(descrNode, "actions");
            _actions = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction>(nodeList.Count);
            foreach (global::System.Collections.Generic.IDictionary<string, object> actionNode in nodeList)
            {
                _actions.Add(global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction>(global::Extensions.RawNodeExtension.GetString(actionNode, "type", string.Empty), actionNode));
            }
        }

        // PORTED_RVA: 0x4ac550c
        public void Use(global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController locationSoundsController)
        {
            foreach (global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction action in _actions)
            {
                action.Use(locationSoundsController);
            }
        }
    }
}
