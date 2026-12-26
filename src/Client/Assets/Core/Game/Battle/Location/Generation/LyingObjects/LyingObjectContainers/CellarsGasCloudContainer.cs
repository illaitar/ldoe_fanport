// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.CellarsGasCloudContainer
using System.Collections;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class CellarsGasCloudContainer : ChemicalShowerContainer, IScaleObjectContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public ParticleSystem ParticleSystem;
        public BoxCollider InitSpace;
        [Space]
        public GameObject Root;
        private Coroutine _PSStoper;
        private ParticleSystem.EmissionModule _emit;
        private float _PSMult;

        // PORTED_RVA: 0x4aec718
        public void SetScale(Vector3 space)
        {
            InitSpace.size = space;
            ParticleSystem.ShapeModule shape = ParticleSystem.shape;
            shape.scale = space;
            ParticleSystem.EmissionModule emission = ParticleSystem.emission;
            emission.rateOverTimeMultiplier = Mathf.Sqrt(space.x * space.y) * 10f;
        }

        // PORTED_RVA: 0x4aec810
        public void SetColor(Color color)
        {
            ParticleSystem.ColorOverLifetimeModule col = ParticleSystem.colorOverLifetime;
            col.color = color;
        }

        // PORTED_RVA: 0x4aec8b4
        public void InitTrigger(bool state)
        {
            _emit = ParticleSystem.emission;
            _PSMult = _emit.rateOverTimeMultiplier;
            if (Root != null)
            {
                Root.SetSafeActive(state);
            }
            SwitchParts(state);
        }

        // PORTED_RVA: 0x4aeca60
        public void UpdateTrigger(bool state)
        {
            if (Root != null)
            {
                Root.SetSafeActive(state);
            }
            SwitchParts(state);
        }

        // PORTED_RVA: 0x4aec978
        private void SwitchParts(bool state)
        {
            if (_PSStoper != null)
            {
                StopCoroutine(_PSStoper);
            }
            if (ParticleSystem == null)
            {
                return;
            }
            if (state)
            {
                ParticleSystem.Play();
                return;
            }
            _PSStoper = StartCoroutine(StopPS(5f));
        }

        // PORTED_RVA: 0x4aecaec
        private IEnumerator StopPS(float time)
        {
            while (time > 0f)
            {
                time -= Time.deltaTime;
                _emit.rateOverTimeMultiplier = Mathf.Lerp(_emit.rateOverTimeMultiplier, 0f, Mathf.Clamp01(Time.deltaTime));
                yield return new WaitForEndOfFrame();
            }
            ParticleSystem.Stop();
            _emit.rateOverTimeMultiplier = _PSMult;
        }

        // PORTED_RVA: 0x4aecb90
        public CellarsGasCloudContainer()
        {
        }
    }
}
