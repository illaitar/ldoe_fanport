// PORTED_CLASS: Assets.Core.Manager.ModelViews.RollButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class RollButtonStateController : ButtonStateController<ButtonModelState>
    {
        private readonly IPlayerPerkSlot _playerPerkSlot;
        private readonly double _cooldownTime;

        // PORTED_RVA: 0x5848614
        public RollButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Container.AutoIcon.SetSafeActive(true);
            Container.PerkIcon.sprite = GameManager.Instance.LoadManager.GetSprite("UI/Icon_Somersault");
            Container.PerkIcon.SetNativeSize();
            _playerPerkSlot = Context.Player.PerkSlots["right"];
            _cooldownTime = Context.Player.Get<PlayerPerks>("perks")[_playerPerkSlot.CurrentPerkId].CurrentGrade.CooldownAmount.Generate(Context.Player);
        }

        // PORTED_RVA: 0x5848920
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x58489cc
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5848a58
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

        // PORTED_RVA: 0x5848ba4
        protected override void OnDispose()
        {
            Container.AutoIcon.SetSafeActive(false);
        }
    }
}
