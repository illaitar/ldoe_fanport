// PORTED_CLASS: Assets.Core.Game.UI.State.StateMaterialVariant
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Client.Game.Visual;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateMaterialVariant : StateElement<StateMaterialVariant, StateMaterialVariantInfo>
    {
        [SerializeField]
        private List<Renderer> _renderers = new List<Renderer>();

        [SerializeField]
        private bool _overrideTintColor;

        // PORTED_RVA: 0x4802aec
        public IEnumerable<Renderer> Renderers => _renderers;

        // PORTED_RVA: 0x4802af4
        public bool OverrideTintColor => _overrideTintColor;

        // PORTED_RVA: 0x4802afc
        // PORTED_RVA: 0x4802b44
        public override int State
        {
            get => base.State;
            set
            {
                if (State == value)
                {
                    return;
                }

                StateMaterialVariantInfo current = Current;
                int clamped = value >= MaxState ? MaxState : value;
                if (value < 0)
                {
                    clamped = 0;
                }

                StateMaterialVariantInfo next = States[clamped];
                current.CancelPendingLoad();
                next.AddPendingRelease(current.ActiveVariants);
                current.ActiveVariants.Clear();
                base.State = value;
            }
        }

        // PORTED_RVA: 0x4802d84
        protected virtual void Awake()
        {
            MaterialVariantStorage.Register(this);
        }

        // PORTED_RVA: 0x4802ddc
        protected override void OnDestroy()
        {
            foreach (StateMaterialVariantInfo state in States)
            {
                state.ReleaseLoadedAddon();
                foreach (Material material in state.ActiveVariants)
                {
                    MaterialVariantStorage.ReleaseMaterial(material);
                }

                state.ActiveVariants.Clear();
            }

            MaterialVariantStorage.UnRegister(this);
        }

        // PORTED_RVA: 0x48031e4
        public void SetToDefaultState()
        {
            int index = States.FindIndex(state => state.IsBaseState);
            if (index >= 0)
            {
                State = index;
                return;
            }

            Debug.LogWarning("[StateMaterialVariant] There isn't base state with empty material on game object '" + gameObject.name + "'");
        }

        // PORTED_RVA: 0x480339c
        public override void Reset()
        {
            Target = this;
        }

        // PORTED_RVA: 0x48033e0
        private void ClearCash()
        {
            MaterialVariantStorage.ReleaseAllMaterials();
        }

        // PORTED_RVA: 0x4803430
        public void SetAllChildrenRenderersToRendererList()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (ShouldIncludeRenderer(renderer) && !_renderers.Contains(renderer))
                {
                    _renderers.Add(renderer);
                }
            }
        }

        // PORTED_RVA: 0x4803584
        private bool ShouldIncludeRenderer(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            return renderer.sharedMaterials.Any(mat =>
                mat != null
                && mat.shader != null
                && (mat.shader.keywordSpace.keywordNames.Contains("SNOWCOVERAGE")
                    || mat.shader.keywordSpace.keywordNames.Contains("FOLIAGE_COVERAGE")
                    || mat.IsKeywordEnabled("COVERAGE_SIMPLE")));
        }

        // PORTED_RVA: 0x48036e8
        public StateMaterialVariant()
        {
        }
    }
}
