// PORTED_CLASS: Assets.Core.Game.Battle.Location.PhysicalCollisionController
using System;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class PhysicalCollisionController : ControllerBase
    {
        // PORTED_RVA: 0x4abc960
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x4abca98
        public event LocationObjectHandler OnPreExit;

        // PORTED_RVA: 0x4abcbd0
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x4abcd08
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x4abce40
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x4abcf78
        public event Action<int> OnEnterCollision;

        // PORTED_RVA: 0x4abd0d8
        public ILocationObject LocationObject { get; private set; }

        // PORTED_RVA: 0x4abd0e8
        public void Init(ILocationObject locationObject)
        {
            LocationObject = locationObject;
        }

        // PORTED_RVA: 0x4abd0f0
        public void OnTriggerEnter(Collider collision)
        {
            if (LocationObject != null)
            {
                GameObject go = collision.attachedRigidbody != null ? collision.attachedRigidbody.gameObject : collision.gameObject;
                ILocationObject locationObjectTargetController = GetLocationObjectTargetController(go);
                if (OnPreEnter != null && locationObjectTargetController != null)
                {
                    OnPreEnter(locationObjectTargetController);
                }
            }
        }

        // PORTED_RVA: 0x4abd2f8
        public void OnTriggerExit(Collider collision)
        {
            if (LocationObject != null)
            {
                GameObject go = collision.attachedRigidbody != null ? collision.attachedRigidbody.gameObject : collision.gameObject;
                ILocationObject locationObjectTargetController = GetLocationObjectTargetController(go);
                if (OnPreExit != null && locationObjectTargetController != null)
                {
                    OnPreExit(locationObjectTargetController);
                }
            }
        }

        // PORTED_RVA: 0x4abd3c8
        public void OnCollisionEnter(Collision collision)
        {
            if (LocationObject != null)
            {
                ILocationObject locationObjectTargetController = GetLocationObjectTargetController(collision.gameObject);
                if (OnEnter != null && locationObjectTargetController != null)
                {
                    OnEnter(locationObjectTargetController);
                }
                OnEnterCollision?.Invoke(collision.gameObject.layer);
            }
        }

        // PORTED_RVA: 0x4abd464
        public void OnCollisionStay(Collision collision)
        {
            if (LocationObject != null)
            {
                ILocationObject locationObjectTargetController = GetLocationObjectTargetController(collision.gameObject);
                if (OnStay != null && locationObjectTargetController != null)
                {
                    OnStay(locationObjectTargetController);
                }
            }
        }

        // PORTED_RVA: 0x4abd1c0
        private ILocationObject GetLocationObjectTargetController(GameObject go)
        {
            if (go.TryGetComponent(out PhysicalCollisionController component))
            {
                return component.LocationObject;
            }
            if (go.TryGetComponent(out DoorTriggerController component2) && component2.CharacterController != null)
            {
                return component2.CharacterController.Model;
            }
            if (go.TryGetComponent(out Character.CharacterController component3))
            {
                return component3.Model;
            }
            return null;
        }

        // PORTED_RVA: 0x4abd4bc
        public void OnCollisionExit(Collision other)
        {
            if (LocationObject != null)
            {
                ILocationObject locationObjectTargetController = GetLocationObjectTargetController(other.gameObject);
                if (OnExit != null && locationObjectTargetController != null)
                {
                    OnExit(locationObjectTargetController);
                }
            }
        }

        // PORTED_RVA: 0x4abd514
        public override void Dispose()
        {
            LocationObject = null;
            OnPreEnter = null;
            OnEnter = null;
            OnStay = null;
            OnExit = null;
            OnEnterCollision = null;
        }

        // PORTED_RVA: 0x4abd57c
        public PhysicalCollisionController()
        {
        }
    }
}
