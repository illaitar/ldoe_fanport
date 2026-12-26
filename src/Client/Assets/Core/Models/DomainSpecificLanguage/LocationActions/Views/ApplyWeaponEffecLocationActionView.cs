// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ApplyWeaponEffecLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ApplyWeaponEffecLocationActionView : LocationActionView<ApplyEffectLocationAction, WeaponPerkLocationActionViewDescription>
    {
        private ISoundUnit _sound;
        private double _elapsedTime;
        private bool _soundPlay;
        private double _delay;
        private CharacterController _character;

        // PORTED_RVA: 0x45ea948
        public ApplyWeaponEffecLocationActionView(GameManager manager, BattleController battleController, ApplyEffectLocationAction action)
            : base(manager, battleController, action)
        {
            _character = BattleController.Characters[Action.Character];
            Action.OnUpdate += OnUpdate;
            Action.OnCancelled += OnCancelled;
            StartAnimation();
        }

        // PORTED_RVA: 0x45eabe4
        protected override void OnInit()
        {
            _delay = Action.Delay;
        }

        // PORTED_RVA: 0x45eab38
        private void StartAnimation()
        {
            _character.CharacterContainer.AnimatorController.SpecialAttack(0, ViewDescription.SpecialIndex, ViewDescription.UseIK);
            if (ViewDescription.RunWeaponAnimation && _character.CharacterContainer.AnimatorController.WeaponContainer.WeaponAnimator != null)
            {
                _character.CharacterContainer.AnimatorController.WeaponContainer.WeaponAnimator.SetTrigger(ViewDescription.WeaponAnimationTrigger);
            }
        }

        // PORTED_RVA: 0x45eac0c
        private void OnUpdate(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!_soundPlay && _elapsedTime > _delay)
            {
                _soundPlay = true;
                if (ViewDescription.PlaySound && !string.IsNullOrEmpty(ViewDescription.Sound))
                {
                    PlaySound(ViewDescription.Sound);
                }
            }
        }

        // PORTED_RVA: 0x45eacf0
        private void OnCancelled()
        {
            StopSound();
        }

        // PORTED_RVA: 0x45eacbc
        private void PlaySound(string sound)
        {
            _sound = _character.PlaySound(sound);
        }

        // PORTED_RVA: 0x45eacf4
        private void StopSound()
        {
            _sound?.Stop(0.2f);
        }

        // PORTED_RVA: 0x45eada8
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
            Action.OnCancelled -= OnCancelled;
        }

        // PORTED_RVA: 0x45eaea8
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
        }

        // PORTED_RVA: 0x45eaeac
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
