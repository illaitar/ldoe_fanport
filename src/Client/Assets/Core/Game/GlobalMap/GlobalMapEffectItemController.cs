// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapEffectItemController
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapEffectItemController : BaseCoreController
    {
        private readonly GameManager _manager;

        private readonly GlobalMapLocationVisualEffectDescription _viewDescription;

        private readonly Transform _effectsRoot;

        private readonly IRequirement _requirement;

        private IRequirementObserver _requirementObserver;

        private SinglePoolItemController _effect;

        // PORTED_RVA: 0x48348a8
        public GlobalMapEffectItemController(GameManager manager, GlobalMapLocationVisualEffectDescription viewDescription, Transform effectsRoot)
        {
            _manager = manager;
            _viewDescription = viewDescription;
            _requirement = _viewDescription.Requirement;
            _effectsRoot = effectsRoot;
        }

        // PORTED_RVA: 0x4834928
        protected override void OnActivate()
        {
            if (_requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                SpawnEffect();
            }
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(_requirement.Type, new object[] { _manager.Player, _requirement });
            _requirementObserver.Attach();
            _requirementObserver.Changed += OnRequirementChanged;
        }

        // PORTED_RVA: 0x4834ce8
        private void SpawnEffect()
        {
            if (!(_effect != null))
            {
                _effect = _manager.CacheManager.Take<SinglePoolItemController>(CacheType.Object, _viewDescription.PoolKeeperId);
                Transform transform = _effect.transform;
                transform.parent = _effectsRoot;
                transform.localPosition = _viewDescription.Position;
                transform.localRotation = Quaternion.Euler(_viewDescription.Rotation);
                transform.localScale = _viewDescription.Scale;
            }
        }

        // PORTED_RVA: 0x4834e54
        private void ReleaseEffect()
        {
            if (!(_effect == null))
            {
                _manager.CacheManager.Release(_effect);
                _effect = null;
            }
        }

        // PORTED_RVA: 0x4834ef8
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            if (_requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                SpawnEffect();
            }
            else
            {
                ReleaseEffect();
            }
        }

        // PORTED_RVA: 0x4835000
        protected override void OnDeactivate()
        {
            _requirementObserver.Detach();
            _requirementObserver.Changed -= OnRequirementChanged;
            ReleaseEffect();
        }
    }
}
