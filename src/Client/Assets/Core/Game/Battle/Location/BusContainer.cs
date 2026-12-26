// PORTED_CLASS: Assets.Core.Game.Battle.Location.BusContainer
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class BusContainer : LyingObjectContainer, ILyingObjectTriggerContainer, IPlayerCharacterPlacerContainer, ILocationSbyteDataItemObjectContainer, ILocationResourceComponentContainer
    {
        private readonly int _startTrigger = Animator.StringToHash("Start");
        private readonly int _stopTrigger = Animator.StringToHash("Stop");
        public Transform Transform;
        public Transform ToPosition;
        public List<RotateAnimation> RotateAnimations;
        public ParticleSystem WheelSfx;
        public float MoveSpeed;
        public Animator Animator;
        [Space]
        public Mesh[] BattlerTransportGradeMesh;
        public MeshFilter _meshFilter;
        [Space]
        [SerializeField]
        private GameObject TurretGo;
        [Space]
        public Transform DriverPlace;
        private Coroutine _moveToPositionCoroutine;

        // PORTED_RVA: 0x4aba29c
        public Transform CharacterPlacer => DriverPlace;

        // PORTED_RVA: 0x4aba2a4
        private void Play()
        {
            Animator.enabled = true;
            AnimateMoving(true);
            WheelSfx.Play();
            foreach (RotateAnimation rotateAnimation in RotateAnimations)
            {
                rotateAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4aba440
        private void Stop()
        {
            AnimateMoving(false);
            WheelSfx.Stop();
            foreach (RotateAnimation rotateAnimation in RotateAnimations)
            {
                rotateAnimation.Stop();
            }
        }

        // PORTED_RVA: 0x4aba58c
        public void InitTrigger(bool state)
        {
            TurretGo.SetSafeActive(!state);
        }

        // PORTED_RVA: 0x4aba5a0
        public void UpdateTrigger(bool state)
        {
            TurretGo.SetSafeActive(!state);
        }

        // PORTED_RVA: 0x4aba410
        private void AnimateMoving(bool value)
        {
            Animator.SetTrigger(value ? _startTrigger : _stopTrigger);
        }

        // PORTED_RVA: 0x4aba5b4
        public void UpdateGradeView(int value)
        {
            int num = Mathf.Clamp(value, 0, BattlerTransportGradeMesh.Length - 1);
            _meshFilter.mesh = BattlerTransportGradeMesh[num];
        }

        // PORTED_RVA: 0x4aba604
        public void InitLocationSbyteDataItem(sbyte value)
        {
            UpdateGradeView(value);
        }

        // PORTED_RVA: 0x4aba60c
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
            UpdateGradeView(newValue);
        }

        // PORTED_RVA: 0x4aba614
        public void InitLocationResource(double value)
        {
            UpdateMovement(value);
        }

        // PORTED_RVA: 0x4aba6d8
        public void UpdateLocationResource(double oldValue, double newValue)
        {
            UpdateMovement(newValue);
        }

        // PORTED_RVA: 0x4aba618
        private void UpdateMovement(double newValue)
        {
            int num = (int)newValue;
            if (num == 2)
            {
                TeleportToPosition();
                return;
            }
            if (num == 1)
            {
                Play();
                StopCoroutine();
                _moveToPositionCoroutine = StartCoroutine(MoveToPosition());
                return;
            }
            Stop();
            StopCoroutine();
        }

        // PORTED_RVA: 0x4aba6f4
        private IEnumerator MoveToPosition()
        {
            while (Transform.position != ToPosition.position)
            {
                Transform.position = Vector3.MoveTowards(Transform.position, ToPosition.position, Time.deltaTime * MoveSpeed);
                yield return null;
            }
            Stop();
        }

        // PORTED_RVA: 0x4aba6e0
        private void StopCoroutine()
        {
            if (_moveToPositionCoroutine != null)
            {
                StopCoroutine(_moveToPositionCoroutine);
            }
        }

        // PORTED_RVA: 0x4aba760
        private void TeleportToPosition()
        {
            Transform.position = ToPosition.position;
        }

        // PORTED_RVA: 0x4aba7bc
        public BusContainer()
        {
        }
    }
}
