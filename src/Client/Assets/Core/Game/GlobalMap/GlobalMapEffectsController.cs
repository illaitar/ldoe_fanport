// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapEffectsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapEffectsController : BaseCoreController
    {
        private readonly GameManager _manager;

        private readonly GlobalMapLocationViewDescription _viewDescription;

        private readonly List<GlobalMapEffectItemController> _effects = new List<GlobalMapEffectItemController>();

        private readonly Transform _effectsRoot;

        // PORTED_RVA: 0x4835160
        public GlobalMapEffectsController(GameManager manager, GlobalMapLocationViewDescription viewDescription, Transform effectsRoot)
        {
            _manager = manager;
            _viewDescription = viewDescription;
            _effectsRoot = effectsRoot;
        }

        // PORTED_RVA: 0x483522c
        protected override void OnActivate()
        {
            foreach (GlobalMapLocationVisualEffectDescription globalMapEffect in _viewDescription.GlobalMapEffects)
            {
                GlobalMapEffectItemController globalMapEffectItemController = new GlobalMapEffectItemController(_manager, globalMapEffect, _effectsRoot);
                globalMapEffectItemController.Activate();
                _effects.Add(globalMapEffectItemController);
            }
        }

        // PORTED_RVA: 0x48355b8
        protected override void OnDeactivate()
        {
            foreach (GlobalMapEffectItemController effect in _effects)
            {
                effect.Deactivate();
            }
            _effects.Clear();
        }
    }
}
