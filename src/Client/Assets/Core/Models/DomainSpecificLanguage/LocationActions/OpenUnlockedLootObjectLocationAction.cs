// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenUnlockedLootObjectLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenUnlockedLootObjectLocationAction : UnlockLootObjectLocationAction
    {
        public bool IsUnlocked
        {
            // PORTED_RVA: 0x45822f4
            get => _unlockModel.IsUnlocked || IsHome;
        }

        public bool IsHome
        {
            // PORTED_RVA: 0x458232c
            get => _context.LocationModel.Id == _context.Player.GlobalMapMovement.HomeLocationId;
        }

        // PORTED_RVA: 0x45822ec
        public OpenUnlockedLootObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4582368
        protected override void OnStart()
        {
            if (IsUnlocked)
            {
                Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
                _character.SetRotation(direction.RotationVector());
                _character.States.Deactivate("player_stealth");
                Complete();
                return;
            }

            base.OnStart();
        }

        // PORTED_RVA: 0x45826bc
        public override void Update(double deltaTime)
        {
            if (IsUnlocked)
            {
                return;
            }

            base.Update(deltaTime);
        }
    }
}
