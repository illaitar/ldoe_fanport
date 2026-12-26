// PORTED_CLASS: Assets.Core.Manager.ModelViews.SneakButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Characters;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class SneakButtonStateController : ButtonStateController<ButtonModelState>
    {
        private bool _isActive;
        private IState _state;

        // PORTED_RVA: 0x584caf0
        public SneakButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _state = ((CharacterModel)locationObject).States["player_stealth"];
            _state.Changed += OnStealthStateChanged;
            Container.Cooldown.fillAmount = 1f;
            Container.AutoIcon.SetSafeActive(true);
            SetActive(_state.Activated);
        }

        // PORTED_RVA: 0x584cdc4
        private void SetActive(bool state)
        {
            _isActive = state;
            Container.PerkIcon.sprite = state
                ? GameManager.Instance.LoadManager.GetSprite("UI/Icon_SneakingOff")
                : GameManager.Instance.LoadManager.GetSprite("UI/Icon_SneakingOn");
            Container.PerkIcon.SetNativeSize();
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x584cf3c
        private void OnStealthStateChanged(IState state)
        {
            SetActive(state.Activated);
        }

        // PORTED_RVA: 0x584cff0
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x584d09c
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x584d128
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x584d12c
        protected override void OnDispose()
        {
            _state.Changed -= OnStealthStateChanged;
            Container.AutoIcon.SetSafeActive(false);
        }
    }
}
