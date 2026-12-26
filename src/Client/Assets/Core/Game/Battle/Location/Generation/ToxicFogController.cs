// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.ToxicFogController
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class ToxicFogController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private const float AmimationSpeed = 0.1f;
        private bool _animate;
        private float _lerpValue;
        private int _propertyColor;
        private global::UnityEngine.Color _fromColor;
        private global::UnityEngine.MaterialPropertyBlock _propertyBlock;
        private global::Assets.Core.Game.Battle.Location.Generation.ToxicFogContainer _container;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver _observer;

        // PORTED_RVA: 0x4ae0ae8
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _container = (ToxicFogContainer)Container;
            _propertyColor = Shader.PropertyToID("_Color");
            _fromColor = _container.FogRenderer.sharedMaterial.GetColor(_propertyColor);
            _propertyBlock = new MaterialPropertyBlock();
            base.Init(manager, battleController, location, view);
            IRequirement requirement = GameManager.References.Requirements["witch_zombie_kill"].Requirement;
            _observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, GameManager.Player, requirement);
            _observer.Attach();
            _animate = _observer.Check();
            _lerpValue = _animate ? 0.999f : 0f;
            if (!_animate)
            {
                _observer.Completed += OnObserverCompleted;
            }
        }

        // PORTED_RVA: 0x4ae1084
        private void OnObserverCompleted(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            DetachObserver();
            _animate = true;
        }

        // PORTED_RVA: 0x4ae1208
        private void Update()
        {
            if (!_animate)
            {
                return;
            }
            if (_lerpValue < 1f)
            {
                _lerpValue += Time.deltaTime * 0.1f;
                _propertyBlock.SetColor(_propertyColor, Color.Lerp(_fromColor, Color.black, _lerpValue));
                _container.FogRenderer.SetPropertyBlock(_propertyBlock);
            }
            else
            {
                _animate = false;
            }
        }

        // PORTED_RVA: 0x4ae10a0
        private void DetachObserver()
        {
            if (_observer != null)
            {
                _observer.Completed -= OnObserverCompleted;
                _observer.Detach();
            }
        }

        // PORTED_RVA: 0x4ae12d0
        public override void Dispose()
        {
            DetachObserver();
            base.Dispose();
        }

        // PORTED_RVA: 0x4ae12ec
        public ToxicFogController()
        {
        }
    }
}
