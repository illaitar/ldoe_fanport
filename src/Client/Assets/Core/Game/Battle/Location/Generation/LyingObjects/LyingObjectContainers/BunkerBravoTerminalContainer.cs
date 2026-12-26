// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravoTerminalContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BunkerBravoTerminalContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Texture> Textures;
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers;
        private static readonly int EmitTex;

        // PORTED_RVA: 0x4aebfe8
        public void SetState(int bulbIndex, int state)
        {
            global::UnityEngine.Renderer renderer = Renderers[bulbIndex];
            global::UnityEngine.MaterialPropertyBlock propBlock = new global::UnityEngine.MaterialPropertyBlock();
            renderer.GetPropertyBlock(propBlock);
            propBlock.SetTexture(EmitTex, Textures[state]);
            renderer.SetPropertyBlock(propBlock);
        }

        // PORTED_RVA: 0x4aec114
        public BunkerBravoTerminalContainer()
        {
        }

        // PORTED_RVA: 0x4aec11c
        static BunkerBravoTerminalContainer()
        {
            EmitTex = global::UnityEngine.Shader.PropertyToID("_EmitTex");
        }
    }
}
