// PORTED_CLASS: Assets.Core.Manager.ModelViews.HasWeaponPerkButtonStateController
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class HasWeaponPerkButtonStateController : ButtonStateController<HasWeaponPerkButtonModelState>
    {
        private readonly WeaponPerkContainer _weaponPerkContainer;
        private bool _messageShow;
        private double _showTime;

        // PORTED_RVA: 0x5840160
        public HasWeaponPerkButtonStateController(HasWeaponPerkButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Container.Root.SetSafeActive(true);
            Container.PerkIcon.sprite = battleController.Manager.LoadManager.GetSprite(state.Icon);
            Container.PerkIcon.SetNativeSize();
            _weaponPerkContainer = (WeaponPerkContainer)Container;
            _weaponPerkContainer.LockedGo.SetSafeActive(true);
            Container.PerkIcon.SetAlpha(_weaponPerkContainer.IconAlpha);
            Container.Cooldown.fillAmount = 0f;
        }

        // PORTED_RVA: 0x5840358
        protected override void OnPush()
        {
            if (!_messageShow)
            {
                _messageShow = true;
                _showTime = Context.TsNow.Now + State.MessageTime;
                _weaponPerkContainer.NeedModuleText.text = LocalizationManager.GetTermTranslation(State.MessageKey);
                _weaponPerkContainer.NeedModuleGo.SetActive(true);
            }

            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5840548
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x58405d4
        protected override void OnUpdate()
        {
            if (_messageShow && Context.TsNow.Now > _showTime)
            {
                HideMessage();
                _messageShow = false;
            }
        }

        // PORTED_RVA: 0x58406a0
        private void HideMessage()
        {
            _weaponPerkContainer.NeedModuleGo.SetActive(false);
        }

        // PORTED_RVA: 0x58406c8
        protected override void OnDispose()
        {
            HideMessage();
        }
    }
}
