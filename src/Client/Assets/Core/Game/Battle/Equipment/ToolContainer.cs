// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.ToolContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class ToolContainer : global::UnityEngine.MonoBehaviour, global::UnityEngine.ISerializationCallbackReceiver
    {
        [global::System.Serializable]
        private class IdSfxPair
        {
            // PORTED_RVA: 0x4aad2fc
            // PORTED_RVA: 0x4aad304
            [field: global::UnityEngine.SerializeField]
            public string Id { get; private set; }

            // PORTED_RVA: 0x4aad30c
            // PORTED_RVA: 0x4aad314
            [field: global::UnityEngine.SerializeField]
            public global::Assets.Core.Any.SfxController Sfx { get; private set; }

            // PORTED_RVA: 0x4aad31c
            public IdSfxPair()
            {
            }
        }

        public enum ToolWorkAnimation
        {
            Hatchet = 0,
            Pickaxe = 1,
            C4 = 2,
            Drill = 3,
            Shovel = 4,
            Guitar = 5,
            FishingRod = 6,
            TitanDrill = 7,
            Crowbar = 8,
            Chainsaw = 9,
            TwoHands = 10,
        }

        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Transform LeftHand0TargetIK;
        public global::UnityEngine.Transform LeftHand1TargetIK;
        public global::UnityEngine.GameObject ToolObject;
        public global::Assets.Core.Game.Battle.Equipment.ToolContainer.ToolWorkAnimation WorkAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.SfxController ToolWorkSfx;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.ToolContainer.IdSfxPair> _overwriteToolWorkSfxs;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.SfxController ToolBreakSfx;
        public global::Assets.Core.Any.SfxController ProcessSfx;

        // PORTED_RVA: 0x4aad118
        // PORTED_RVA: 0x4aad120
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Any.SfxController> OverwriteToolWorkSfxs { get; private set; }

        // PORTED_RVA: 0x4aad128
        public void OnAfterDeserialize()
        {
            OverwriteToolWorkSfxs = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Any.SfxController>(_overwriteToolWorkSfxs.Count);
            foreach (global::Assets.Core.Game.Battle.Equipment.ToolContainer.IdSfxPair pair in _overwriteToolWorkSfxs)
            {
                OverwriteToolWorkSfxs[pair.Id] = pair.Sfx;
            }
        }

        // PORTED_RVA: 0x4aad2f0
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4aad2f4
        public ToolContainer()
        {
        }
    }
}
