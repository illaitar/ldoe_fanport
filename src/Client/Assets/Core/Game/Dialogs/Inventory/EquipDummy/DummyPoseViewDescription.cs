// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipDummy.DummyPoseViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EquipDummy
{
    public class DummyPoseViewDescription
    {
        // PORTED_RVA: 0x50ea9b4
        // PORTED_RVA: 0x50ea9bc
        public string Name { get; private set; }

        // PORTED_RVA: 0x50ea9c4
        // PORTED_RVA: 0x50ea9cc
        public int Index { get; private set; }

        // PORTED_RVA: 0x50ea9d4
        public DummyPoseViewDescription(IDictionary<string, object> descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Index = descrNode.GetInt("index", 0);
        }
    }
}
