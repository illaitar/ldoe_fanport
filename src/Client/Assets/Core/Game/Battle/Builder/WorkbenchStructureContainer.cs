// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class WorkbenchStructureContainer : BuilderStructureContainer
    {
        [Space]
        public List<ParticleSystem> WorkEffects;
        public List<GameObject> WorkInProgeressGameObjects;
        public float WorkEffectsRepeatDelay;
        [Space]
        public StateElementBase IsInWorkState;
        public WorkbenchEmissionBehaviour EmissionOverride;
        private static readonly int EmitValue;
        private MaterialPropertyBlock _previewPropertyBlock;

        // PORTED_RVA: 0x4c78768
        static WorkbenchStructureContainer()
        {
            EmitValue = Shader.PropertyToID("_EmitValue");
        }

        // PORTED_RVA: 0x4c77d34
        public override void SetEmission(float value)
        {
            if (EmissionOverride != null)
            {
                return;
            }

            var block = new MaterialPropertyBlock();
            block.SetFloat("_EmitValue", value);
            foreach (var renderer in Renderers)
            {
                renderer.SetPropertyBlock(block);
            }
        }

        // PORTED_RVA: 0x4c77dc4
        public override void ShowPreviewState(GameManager manager, string workbench)
        {
            base.ShowPreviewState(manager, workbench);
            if (IsInWorkState != null)
            {
                IsInWorkState.State = 1;
            }

            foreach (var effect in WorkEffects)
            {
                effect.Play();
            }

            foreach (var go in WorkInProgeressGameObjects)
            {
                go.SetSafeActive(true);
            }

            if (EmissionOverride != null)
            {
                EmissionOverride.Init(manager.DayNightTimeManager);
                EmissionOverride.SetVisible(true);
                EmissionOverride.SetWorking(true);
                return;
            }

            _previewPropertyBlock = new MaterialPropertyBlock();
            _previewPropertyBlock.SetFloat(EmitValue, 1f);
            foreach (var renderer in Renderers)
            {
                renderer.SetPropertyBlock(_previewPropertyBlock);
            }
        }

        // PORTED_RVA: 0x4c78268
        public override void HidePreviewState()
        {
            base.HidePreviewState();
            if (IsInWorkState != null)
            {
                IsInWorkState.State = 0;
            }

            foreach (var effect in WorkEffects)
            {
                effect.Stop();
            }

            foreach (var go in WorkInProgeressGameObjects)
            {
                go.SetSafeActive(false);
            }

            if (EmissionOverride != null)
            {
                EmissionOverride.Dispose();
                return;
            }

            if (_previewPropertyBlock != null)
            {
                _previewPropertyBlock.SetFloat(EmitValue, 0f);
                foreach (var renderer in Renderers)
                {
                    renderer.SetPropertyBlock(_previewPropertyBlock);
                }
            }
        }

        // PORTED_RVA: 0x4c7868c
        public WorkbenchStructureContainer()
        {
            WorkEffects = new List<ParticleSystem>();
            WorkInProgeressGameObjects = new List<GameObject>();
        }
    }
}
