// PORTED_CLASS: Assets.Core.Manager.ModelViews.WeaponPerkButtonStateController
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class WeaponPerkButtonStateController : ButtonStateController<WeaponPerkButtonModelState>
    {
        private readonly IPlayerPerkSlot _weaponSlot;
        private readonly Player _player;
        private double _lastCooldown;

        // PORTED_RVA: 0x5856ff0
        public WeaponPerkButtonModelState WeaponPerkButtonModelState { get; private set; }

        // PORTED_RVA: 0x5857000
        public WeaponPerkButtonStateController(WeaponPerkButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Container.Root.SetSafeActive(true);
            Container.PerkIcon.SetAlpha(1f);
            Container.PerkIcon.sprite = battleController.Manager.LoadManager.GetSprite(state.Icon);
            Container.PerkIcon.SetNativeSize();
            WeaponPerkButtonModelState = state;
            _player = context.Player;
            _weaponSlot = _player.PerkSlots["weapon"];
            _weaponSlot.SetPerk(_player, WeaponPerkButtonModelState.PerkId);
            ((WeaponPerkContainer)Container).LockedGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5857280
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x585732c
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x58573b8
        protected override void OnUpdate()
        {
            double num = CalculateCooldownDiff();
            Container.Cooldown.fillAmount = (num > 0.0) ? (float)num : 0f;
        }

        // PORTED_RVA: 0x5857430
        private double CalculateCooldownDiff()
        {
            double num = _weaponSlot.CurrentPerkColdown(_player);
            double cooldownTs = _weaponSlot.CooldownTs;
            double now = Context.TsNow.Now;
            if (num <= 0.0 || cooldownTs - now < 0.0)
            {
                num = _lastCooldown;
            }
            else
            {
                _lastCooldown = num;
            }
            if (!(num > 0.0))
            {
                return 0.0;
            }
            return (cooldownTs - now) / num;
        }

        // PORTED_RVA: 0x5857608
        protected override void OnDispose()
        {
        }
    }
}
