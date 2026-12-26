// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo.ReactorController
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo
{
    public class ReactorController : MonoBehaviour
    {
        public AnimationCurve Curve;
        public MeshRenderer GlowMesh;
        public ParticleSystem PartSystem;
        public List<ParticleSystem> SteamParts;
        public int DelayTime;
        public int CycleDelay;
        public int EmitParts;
        private float _burstValue;
        private Color _glowValue;
        private MaterialPropertyBlock _matBlock;
        private static string _emitShaderKey;
        private readonly WaitForSeconds _iterationDelay;

        // PORTED_RVA: 0x4b03f3c
        private void Start()
        {
            _matBlock = new MaterialPropertyBlock();
            GlowMesh.SetPropertyBlock(_matBlock);
            if (GlowMesh != null)
            {
                _glowValue = GlowMesh.material.GetColor(_emitShaderKey);
            }
            StartCoroutine(Flashes());
        }

        // PORTED_RVA: 0x4b04088
        private IEnumerator Flashes()
        {
            for (int i = 0; i < CycleDelay; i++)
            {
                float eval = Curve.Evaluate(Time.time);
                if (GlowMesh != null)
                {
                    _matBlock.SetColor(_emitShaderKey, new Color(_glowValue.r, _glowValue.g, _glowValue.b, _glowValue.a * eval * _glowValue.a));
                    GlowMesh.SetPropertyBlock(_matBlock);
                }
                if (PartSystem != null)
                {
                    ParticleSystem.EmissionModule emission = PartSystem.emission;
                    float mult = eval > 1f ? eval : 0.1f;
                    emission.rateMultiplier = mult * EmitParts;
                }
                if (SteamParts.Count > 0 && eval > 1.8f)
                {
                    foreach (ParticleSystem part in SteamParts)
                    {
                        if (!part.isEmitting)
                        {
                            part.Play();
                        }
                    }
                }
                yield return _iterationDelay;
            }
            StartCoroutine(Flashes());
        }

        // PORTED_RVA: 0x4b0411c
        public ReactorController()
        {
            Curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));
            CycleDelay = 8;
            EmitParts = 50;
            _iterationDelay = new WaitForSeconds(0.1f);
        }

        // PORTED_RVA: 0x4b042a0
        static ReactorController()
        {
            _emitShaderKey = "_TintColor";
        }
    }
}
