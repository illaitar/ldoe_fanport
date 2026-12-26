// PORTED_CLASS: Assets.Core.Manager.ModelViews.HealingButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class HealingButtonStateController : ButtonStateController<ButtonModelState>
    {
        private IPlayerPerkSlot _playerPerkSlot;
        private double _cooldownTime;

        // PORTED_RVA: 0x5840810
        public HealingButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Container.AutoIcon.SetSafeActive(true);
            Container.PerkIcon.sprite = GameManager.Instance.LoadManager.GetSprite("UI/Icon_Heal");
            Container.PerkIcon.SetNativeSize();
            _playerPerkSlot = Context.Player.PerkSlots["left"];
            _cooldownTime = Context.Player.Get<PlayerPerks>("perks")[_playerPerkSlot.CurrentPerkId].CurrentGrade.CooldownAmount.Generate(Context.Player);
        }

        // PORTED_RVA: 0x5840b1c
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5840bc8
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5840c54
        protected override void OnUpdate()
        {
            double progress = (_playerPerkSlot.CooldownTs - Context.Player.TimeNow) / _cooldownTime;
            if (progress <= 0.0)
            {
                Container.Cooldown.fillAmount = 1f;
            }
            else if (SystemRequirementHelper.IsLongScreen())
            {
                Container.Cooldown.fillAmount = 1f - (float)progress;
            }
            else
            {
                Container.Cooldown.fillAmount = 0.25f - (float)progress * 0.25f;
            }
        }

        // PORTED_RVA: 0x5840da0
        protected override void OnDispose()
        {
            Container.AutoIcon.SetSafeActive(false);
        }
    }
}
