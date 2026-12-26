// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ChargeThrowItem
using Assets.Core.Models.ThrowableItems;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class ChargeThrowItem
    {
        public ThrowableItem Item
        {
            // PORTED_RVA: 0x453a85c
            get;
        }

        public Vector3 TargetPosition
        {
            // PORTED_RVA: 0x453a864
            get;
        }

        public float ReleaseTime
        {
            // PORTED_RVA: 0x453a870
            get;
        }

        public float FlightTime
        {
            // PORTED_RVA: 0x453a878
            get;
        }

        public string PoolItemId
        {
            // PORTED_RVA: 0x453a880
            get;
        }

        public bool IsReleased
        {
            // PORTED_RVA: 0x453a888
            get;
            // PORTED_RVA: 0x453a890
            private set;
        }

        public bool IsGrounded
        {
            // PORTED_RVA: 0x453a898
            get;
            // PORTED_RVA: 0x453a8a0
            private set;
        }

        public bool IsCancelled
        {
            // PORTED_RVA: 0x453a8a8
            get;
            // PORTED_RVA: 0x453a8b0
            private set;
        }

        // PORTED_RVA: 0x453a8b8
        public float TelegraphDuration => ReleaseTime + FlightTime;

        // PORTED_RVA: 0x453a8c4
        public ChargeThrowItem(ThrowableItem item, Vector3 targetPosition, float releaseTime, float flightTime, string poolItemId)
        {
            Item = item;
            PoolItemId = poolItemId;
            TargetPosition = targetPosition;
            ReleaseTime = releaseTime;
            FlightTime = flightTime;
        }

        // PORTED_RVA: 0x453a940
        public void MarkReleased()
        {
            IsReleased = true;
        }

        // PORTED_RVA: 0x453a94c
        public void MarkGrounded()
        {
            IsGrounded = true;
        }

        // PORTED_RVA: 0x453a958
        public void MarkCancelled()
        {
            IsCancelled = true;
        }
    }
}
