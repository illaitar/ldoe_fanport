// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EmptyThrowItemLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EmptyThrowItemLocationActionView : ThrowItemLocationActionView
    {
        // PORTED_RVA: 0x4604354
        public EmptyThrowItemLocationActionView(GameManager manager, BattleController battleController, ThrowItemLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x460435c
        protected override Vector3 GetVelocity()
        {
            ThrowDataDescription throwData = Action.InventoryStackDescription.ThrowData;
            if (_dpadSpeed >= 0.1f)
            {
                float speed = Mathf.Lerp(throwData.ThrowMinDistance, throwData.ThrowMaxDistance, _dpadSpeed);
                Vector3 velocity = _dpadDirection * speed;
                velocity.y = velocity.magnitude * Mathf.Tan(throwData.ThrowAngle * Mathf.Deg2Rad);
                return velocity;
            }
            Vector3 direction = Quaternion.AngleAxis(Action.CharacterModel.Rotation.y - 90f, Vector3.up) * Vector3.right;
            Vector3 emptyVelocity = direction * throwData.SneakThrowDistance;
            emptyVelocity.y = emptyVelocity.magnitude * Mathf.Tan(throwData.SneakThrowAngle * Mathf.Deg2Rad);
            return emptyVelocity;
        }
    }
}
