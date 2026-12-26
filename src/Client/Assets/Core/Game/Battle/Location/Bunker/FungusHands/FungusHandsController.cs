// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.FungusHands.FungusHandsController
using Assets.Core.Game.Battle.Target;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.FungusHands
{
    public class FungusHandsController : MonoBehaviour
    {
        public FungusHandsContainer Container;
        private Transform _characterTransform;
        private float _handsSpeedCurrent;

        // PORTED_RVA: 0x4b8b168
        public void FixedUpdate()
        {
            foreach (FungusHandController hand in Container.Hands)
            {
                Vector3 b = hand.DefaultTarget.position;
                if (_characterTransform != null)
                {
                    b = new Vector3(_characterTransform.position.x, hand.ActiveTargetHeight, _characterTransform.position.z);
                    float num = hand.ShakeDesync + Time.time * hand.ShakeSpeed;
                    b += new Vector3(Mathf.PerlinNoise(num, 0.5f) - 0.5f, Mathf.PerlinNoise(0.5f, num) - 0.5f, 0f) * hand.ShakeAmplitude;
                }
                hand.Target.position = Vector3.Lerp(hand.Target.position, b, Time.deltaTime * _handsSpeedCurrent);
            }
            _handsSpeedCurrent = Mathf.MoveTowards(_handsSpeedCurrent, Container.HandsSpeed, Time.deltaTime * Container.HandsSpeedAcceleration);
        }

        // PORTED_RVA: 0x4b8b4c4
        public void OnTriggerEnter(Collider otherCollider)
        {
            if (!(_characterTransform != null))
            {
                DoorTriggerController component = otherCollider.GetComponent<DoorTriggerController>();
                if (!(component == null))
                {
                    _characterTransform = (component.CharacterController != null && component.CharacterController.CharacterContainer != null)
                        ? component.CharacterController.CharacterContainer.Transfrom
                        : component.transform;
                    _handsSpeedCurrent = 0f;
                }
            }
        }

        // PORTED_RVA: 0x4b8b624
        public void OnTriggerExit(Collider otherCollider)
        {
            if (!(_characterTransform == null) && !(otherCollider.GetComponent<DoorTriggerController>() == null))
            {
                _characterTransform = null;
                _handsSpeedCurrent = 0f;
            }
        }

        // PORTED_RVA: 0x4b8b704
        public FungusHandsController()
        {
        }
    }
}
