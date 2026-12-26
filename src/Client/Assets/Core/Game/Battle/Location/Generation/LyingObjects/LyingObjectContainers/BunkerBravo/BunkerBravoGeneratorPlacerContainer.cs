// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo.BunkerBravoGeneratorPlacerContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo
{
    public class BunkerBravoGeneratorPlacerContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation.GasStationPalletContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::UnityEngine.MeshRenderer Renderer;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private static readonly int EmitValue;

        // PORTED_RVA: 0x4b037c4
        public override void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            ViewContext = viewContext;
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4b03840
        public void SetProgress(float progress)
        {
            Renderer.GetPropertyBlock(_materialPropertyBlock);
            _materialPropertyBlock.SetFloat(EmitValue, progress);
            Renderer.SetPropertyBlock(_materialPropertyBlock);
        }

        // PORTED_RVA: 0x4b038e8
        public void InitTrigger(bool state)
        {
            if (state)
            {
                SetProgress(1f);
            }
        }

        // PORTED_RVA: 0x4b038f8
        public void UpdateTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4b038fc
        public BunkerBravoGeneratorPlacerContainer()
        {
        }

        // PORTED_RVA: 0x4b03904
        static BunkerBravoGeneratorPlacerContainer()
        {
            EmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
        }
    }
}
