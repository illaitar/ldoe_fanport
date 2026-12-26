// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MissArrowLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MissArrowLocationAction : ArrowLocationAction
    {
        // PORTED_RVA: 0x4572b14
        public MissArrowLocationAction(ArrowLocationActionDescription description, Player player, LocationModel location, CharacterModel owner, float speed)
            : base(description, player, location, owner, null, speed)
        {
        }

        // PORTED_RVA: 0x4572b20
        private Vector3 CalculateTargetDirection()
        {
            return Quaternion.Euler(OwnerCharacterModel.Rotation) * Vector3.forward;
        }

        // PORTED_RVA: 0x4572be4
        protected override void OnInit()
        {
            base.OnInit();
            TargetPosition = CalculateTargetDirection() * 15f + OwnerCharacterModel.Position;
        }

        // PORTED_RVA: 0x4572c60
        protected override void OnUpdate(double delta)
        {
        }

        // PORTED_RVA: 0x4572c64
        protected override void TargetReached()
        {
        }

        // PORTED_RVA: 0x4572c68
        protected override void Disposed()
        {
        }
    }
}
