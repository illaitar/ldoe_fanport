// PORTED_CLASS: Assets.Core.Manager.ModelViews.AutoButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Characters;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class AutoButtonStateController : ButtonStateController<ButtonModelState>
    {
        private CharacterModel _playerCharacter;
        private IPlayerPerkSlot _playerPerkSlot;
        private double _cooldownTime;
        private IState _autoState;

        // PORTED_RVA: 0x5835b30
        public AutoButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _playerCharacter = context.Player.Character;
            _autoState = _playerCharacter.States["auto"];
            _autoState.Changed += OnAutoChanged;
            Container.AutoIcon.SetSafeActive(true);
            Container.PerkIcon.sprite = GameManager.Instance.LoadManager.GetSprite("UI/Icon_Auto");
            Container.PerkIcon.SetNativeSize();
            Container.AutoTitle.SetSafeActive(true);
            _playerPerkSlot = Context.Player.PerkSlots["left"];
            var perks = Context.Player.Get<PlayerPerks>("perks");
            _cooldownTime = perks[_playerPerkSlot.CurrentPerkId].CurrentGrade.CooldownAmount.Generate(Context.Player);
            OnAutoChanged(_autoState);
        }

        // PORTED_RVA: 0x5835fe8
        private void OnAutoChanged(IState state)
        {
            if (state.Activated)
            {
                Container.RotateAnimation.Play();
            }
            else
            {
                Container.RotateAnimation.StopAndReset();
            }
        }

        // PORTED_RVA: 0x58360dc
        protected override void OnSelfEnable()
        {
            base.OnSelfEnable();
            OnAutoChanged(_autoState);
        }

        // PORTED_RVA: 0x5836130
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x58361dc
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5836268
        protected override void OnUpdate()
        {
            var progress = (_playerPerkSlot.CooldownTs - Context.Player.TimeNow) / _cooldownTime;
            if (progress <= 0.0)
            {
                Container.Cooldown.fillAmount = 1f;
            }
            else
            {
                Container.Cooldown.fillAmount = SystemRequirementHelper.IsLongScreen()
                    ? 1f - (float)progress
                    : 0.25f - (float)progress * 0.25f;
            }
        }

        // PORTED_RVA: 0x58363b4
        protected override void OnDispose()
        {
            if (_autoState != null)
            {
                _autoState.Changed -= OnAutoChanged;
            }

            Container.RotateAnimation.StopAndReset();
            Container.AutoIcon.SetSafeActive(false);
            Container.AutoTitle.SetSafeActive(false);
        }
    }
}
