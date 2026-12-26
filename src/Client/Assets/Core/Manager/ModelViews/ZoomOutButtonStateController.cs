// PORTED_CLASS: Assets.Core.Manager.ModelViews.ZoomOutButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class ZoomOutButtonStateController : ButtonStateController<ButtonModelState>
    {
        private IPlayerPerkSlot _playerPerkSlot;
        private double _cooldownTime;

        // PORTED_RVA: 0x585770c
        public ZoomOutButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Container.AutoIcon.SetSafeActive(true);
            Container.PerkIcon.sprite = GameManager.Instance.LoadManager.GetSprite("UI/Icon_Searching");
            Container.PerkIcon.SetNativeSize();
            _playerPerkSlot = Context.Player.PerkSlots["left"];
            _cooldownTime = Context.Player.Get<PlayerPerks>("perks")[_playerPerkSlot.CurrentPerkId].CurrentGrade.CooldownAmount.Generate(Context.Player);
        }

        // PORTED_RVA: 0x5857a18
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5857ac4
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5857b50
        protected override void OnUpdate()
        {
            double num = (_playerPerkSlot.CooldownTs - Context.Player.TimeNow) / _cooldownTime;
            if (num <= 0.0)
            {
                Container.Cooldown.fillAmount = 1f;
            }
            else if (SystemRequirementHelper.IsLongScreen())
            {
                Container.Cooldown.fillAmount = 1f - (float)num;
            }
            else
            {
                Container.Cooldown.fillAmount = 0.25f - (float)num * 0.25f;
            }
        }

        // PORTED_RVA: 0x5857c9c
        protected override void OnDispose()
        {
            Container.AutoIcon.SetSafeActive(false);
        }
    }
}
