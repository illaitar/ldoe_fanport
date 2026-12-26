// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.SoundTriggerViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds
{
    public class SoundTriggerViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4ac4f9c
        // PORTED_RVA: 0x4ac4fa4
        public global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction OnAction { get; private set; }

        // PORTED_RVA: 0x4ac4fac
        // PORTED_RVA: 0x4ac4fb4
        public global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction OffAction { get; private set; }

        // PORTED_RVA: 0x4ac44e4
        public SoundTriggerViewDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            global::System.Collections.Generic.IDictionary<string, object> onNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "on_action");
            OnAction = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction>(global::Extensions.RawNodeExtension.GetString(onNode, "type", string.Empty), onNode);
            global::System.Collections.Generic.IDictionary<string, object> offNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "off_action");
            OffAction = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction>(global::Extensions.RawNodeExtension.GetString(offNode, "type", string.Empty), offNode);
        }
    }
}
