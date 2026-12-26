// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ImpactAreaLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ImpactAreaLocationActionView : LocationActionView<ImpactAreaLocationAction, ImpactAreaLocationActionViewDescription>
    {
        private GameObject _effect;

        // PORTED_RVA: 0x4611488
        public ImpactAreaLocationActionView(GameManager manager, BattleController battleController, ImpactAreaLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46114f8
        protected override void OnInit()
        {
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
            _effect = Object.Instantiate(prefab);
            UpdateEffectPosition();

            if (Action.Owner != null && BattleController.Characters.TryGetValue(Action.Owner, out CharacterController controller))
            {
                if (!string.IsNullOrEmpty(ViewDescription.Animation))
                {
                    controller.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(ViewDescription.Animation), ViewDescription.AnimationIndex, 1f);
                    controller.CharacterContainer.AnimatorController.SetActionStopTrigger();
                }

                if (!string.IsNullOrEmpty(ViewDescription.Sound))
                {
                    controller.PlaySound(ViewDescription.Sound);
                }
            }

            Attach();
        }

        // PORTED_RVA: 0x4611868
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x461190c
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x46119b0
        private void DetachAll()
        {
            Detach();
            if (_effect != null)
            {
                Object.Destroy(_effect);
                _effect = null;
            }
        }

        // PORTED_RVA: 0x4611a58
        private void OnUpdate(double obj)
        {
            UpdateEffectPosition();
        }

        // PORTED_RVA: 0x4611780
        private void UpdateEffectPosition()
        {
            _effect.transform.position = Action.Owner.Position + new Vector3(0f, ViewDescription.AdditionalHeight, 0f);
        }

        // PORTED_RVA: 0x4611a5c
        protected override void OnActionComplete(ILocationAction action)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4611a60
        protected override void OnDispose()
        {
            DetachAll();
        }
    }
}
