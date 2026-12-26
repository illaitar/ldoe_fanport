// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo.FrozenWallsBunkerBravo
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo
{
    public class FrozenWallsBunkerBravo : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::UnityEngine.MeshRenderer FrostMesh;
        public float FrostLevelTop;
        public float FrostLevelBottom;
        public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> FrostParticles;
        private global::UnityEngine.Coroutine _coroutine;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private global::UnityEngine.WaitForSeconds _delaytime;

        // PORTED_RVA: 0x4b03a00
        public void InitTrigger(bool state)
        {
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            _coroutine = StartCoroutine(UpdateFrostLevel(state));
            StartParticles(state);
        }

        // PORTED_RVA: 0x4b03c80
        public void UpdateTrigger(bool state)
        {
            StopCoroutine(_coroutine);
            _coroutine = StartCoroutine(UpdateFrostLevel(state));
            StartParticles(state);
        }

        // PORTED_RVA: 0x4b03b24
        private void StartParticles(bool state)
        {
            foreach (global::UnityEngine.ParticleSystem frostParticle in FrostParticles)
            {
                if (state)
                {
                    frostParticle.Play();
                }
                else
                {
                    frostParticle.Stop();
                }
            }
        }

        // PORTED_RVA: 0x4b03aa4
        private global::System.Collections.IEnumerator UpdateFrostLevel(bool state)
        {
            _materialPropertyBlock.GetFloat("_HeightControl");
            for (int i = 0; i < 50; i++)
            {
                float from = state ? FrostLevelBottom : FrostLevelTop;
                float to = state ? FrostLevelTop : FrostLevelBottom;
                float t = global::UnityEngine.Mathf.Clamp01(i / 50f);
                _materialPropertyBlock.SetFloat("_HeightControl", global::UnityEngine.Mathf.Lerp(from, to, t));
                FrostMesh.SetPropertyBlock(_materialPropertyBlock);
                yield return _delaytime;
            }
        }

        // PORTED_RVA: 0x4b03d0c
        public FrozenWallsBunkerBravo()
        {
            _delaytime = new global::UnityEngine.WaitForSeconds(0.1f);
        }
    }
}
