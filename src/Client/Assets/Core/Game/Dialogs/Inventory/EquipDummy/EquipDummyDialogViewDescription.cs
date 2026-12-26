// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipDummy.EquipDummyDialogViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Dialogs;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EquipDummy
{
    public class EquipDummyDialogViewDescription
    {
        public Dictionary<int, DummyPoseViewDescription> DummyPoseViewDescriptions { get; private set; }
        public Dictionary<int, int> PosesOrder { get; private set; }
        public string Name { get; private set; }
        public string Sprite { get; private set; }

        // PORTED_RVA: 0x50eabb8
        public EquipDummyDialogViewDescription(DialogDescription dialogDescription)
        {
            DummyPoseViewDescriptions = new Dictionary<int, DummyPoseViewDescription>();
            PosesOrder = new Dictionary<int, int>();
            Name = dialogDescription.Name;
            Sprite = dialogDescription.Sprite;
            var poses = dialogDescription.Params.GetNodeList("poses");
            for (int i = 0; i < poses.Count; i++)
            {
                var poseView = new DummyPoseViewDescription(poses[i]);
                DummyPoseViewDescriptions[i] = poseView;
                PosesOrder[poseView.Index] = i;
            }
        }
    }
}
