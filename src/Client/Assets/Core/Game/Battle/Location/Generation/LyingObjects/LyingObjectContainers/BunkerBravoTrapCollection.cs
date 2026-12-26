// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravoTrapCollection
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BunkerBravoTrapCollection : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IPlayerCollectionComponentContainer, global::Assets.Core.Game.Battle.Builder.ICollectionCompleteFx
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.MeshRenderer GreenLight;
        public global::UnityEngine.MeshRenderer RedLight;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> BrokenMeshes;
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> RepariedMeshes;
        private global::UnityEngine.MaterialPropertyBlock _lightningMPB;
        private global::UnityEngine.MaterialPropertyBlock _noLighntingMPB;

        // PORTED_RVA: 0x4aec184
        public override void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            ViewContext = viewContext;
            _lightningMPB = new global::UnityEngine.MaterialPropertyBlock();
            _noLighntingMPB = new global::UnityEngine.MaterialPropertyBlock();
            _lightningMPB.SetFloat("_EmitValue", 1f);
            _noLighntingMPB.SetFloat("_EmitValue", 0f);
        }

        // PORTED_RVA: 0x4aec270
        public void InitPlayerCollection(bool isCompleted, global::System.Collections.Generic.List<string> collectedItems)
        {
            SwitchCollection(isCompleted);
        }

        // PORTED_RVA: 0x4aec4b0
        public void CompleteFx(bool isCompleted, global::System.Collections.Generic.List<string> completedItem)
        {
            SwitchCollection(isCompleted);
            ViewContext.SoundManager.PlaySound("sounds_other_hard_craft_complete");
        }

        // PORTED_RVA: 0x4aec274
        private void SwitchCollection(bool state)
        {
            foreach (global::UnityEngine.GameObject brokenMesh in BrokenMeshes)
            {
                brokenMesh.SetSafeActive(!state);
            }
            foreach (global::UnityEngine.GameObject repairedMesh in RepariedMeshes)
            {
                repairedMesh.SetSafeActive(state);
            }
            GreenLight.SetPropertyBlock(state ? _lightningMPB : _noLighntingMPB);
            RedLight.SetPropertyBlock(state ? _noLighntingMPB : _lightningMPB);
        }

        // PORTED_RVA: 0x4aec5f8
        public BunkerBravoTrapCollection()
        {
        }
    }
}
