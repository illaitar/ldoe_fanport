// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.RotatingTrapContainer
using System.Collections;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class RotatingTrapContainer : LyingObjectContainer, ILocationResourceComponentContainer
    {
        public Transform Rotator;
        public Transform ArmToOffset1;
        public Transform ArmToOffset2;
        public Transform ArmToOffset3;
        public Transform ArmToOffset4;
        public float ArmOffset;
        public GameObject HiddenObject;
        [Space]
        public string ActivateSound;
        public string DeactivateSound;
        private ISoundUnit _sound;
        private Coroutine Routine;

        // PORTED_RVA: 0x4b011a0
        public void InitLocationResource(double value)
        {
            CheckValue(value);
        }

        // PORTED_RVA: 0x4b0144c
        public void UpdateLocationResource(double oldValue, double newValue)
        {
            CheckValue(newValue);
        }

        // PORTED_RVA: 0x4b011a4
        private void CheckValue(double rotationSpeed)
        {
            bool active = rotationSpeed >= 0.01f || rotationSpeed <= -0.01f;
            HiddenObject.SetActive(active);
            if (active)
            {
                if (Routine != null)
                {
                    StopCoroutine(Routine);
                }
                Routine = StartCoroutine(Rotate(rotationSpeed));
            }
            else if (Routine != null)
            {
                StopCoroutine(Routine);
                Routine = null;
            }
            _sound?.Stop();
            _sound = null;
            string sound = active ? ActivateSound : DeactivateSound;
            if (!string.IsNullOrEmpty(sound))
            {
                _sound = ViewContext.SoundManager.PlaySound(sound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4b01454
        private IEnumerator Rotate(double rotationSpeed)
        {
            while (true)
            {
                Vector3 euler = Rotator.localRotation.eulerAngles;
                euler.y += Time.deltaTime * (float)rotationSpeed;
                Rotator.localRotation = Quaternion.Euler(euler);
                float cycle = Mathf.Clamp01(euler.y / 90f - (int)(euler.y / 90f));
                bool forward = cycle < 0.5f;
                OffsetArm(ArmToOffset1, cycle, forward, true);
                OffsetArm(ArmToOffset2, cycle, forward, false);
                OffsetArm(ArmToOffset3, cycle, !forward, true);
                OffsetArm(ArmToOffset4, cycle, !forward, false);
                yield return null;
            }
        }

        // PORTED_RVA: 0x4b014f8
        private void OffsetArm(Transform arm, float rotationCycle, bool forwardOffset, bool offsetYPos)
        {
            Vector3 pos = arm.transform.localPosition;
            float baseVal = offsetYPos ? pos.y : pos.x;
            float offset = forwardOffset
                ? -Mathf.Lerp(ArmOffset, baseVal, rotationCycle)
                : -Mathf.Lerp(baseVal, ArmOffset, rotationCycle);
            arm.localPosition = new Vector3(offsetYPos ? pos.x : offset, offsetYPos ? offset : pos.y, pos.z);
        }

        // PORTED_RVA: 0x4b015a8
        public RotatingTrapContainer()
        {
        }
    }
}
