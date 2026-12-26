// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineWheelController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    public class SlotMachineWheelController : ControllerBase
    {
        [Space]
        public RotateAnimation Animation;
        public RendererFloatParamAnimation RendererAnimation;

        [Space]
        [SerializeField]
        public SlotMachineCurvesSo CurvesNormal;

        private ISoundManager _soundManager;
        private ISoundUnit _rollSound;

        private const int SECTORS_COUNT = 7;
        private const int ANGLE = 51;
        private const int ADDITIONAL_ROUNDS = 1080;
        private const int ANGLE_OFFSET = 200;

        public event Action Complete;
        public event Action ShowNotify;

        // PORTED_RVA: 0x4af8bf4
        // PORTED_RVA: 0x4af8bfc
        public bool IsComboPart { get; private set; }

        // PORTED_RVA: 0x4af8c04
        public void Init(ISoundManager soundManager)
        {
            _soundManager = soundManager;
            int randomSector = Random.Range(0, SECTORS_COUNT);
            Animation.From = Vector3.zero;
            Animation.To = new Vector3(randomSector * ANGLE + 905, 0f, 0f);
            Animation.AddOnFinish(_ => Animation.To.x += ADDITIONAL_ROUNDS);
            Animation.Play(true);
        }

        // PORTED_RVA: 0x4af8d48
        public void Spin(KeyValuePair<int, bool> value, int index, float baseTime, bool auto, SlotGameResult slotGameResult)
        {
            StopAllCoroutines();
            bool isLast = index == 2;
            IsComboPart = value.Value && !auto;
            SlotMachineCurve curve = CurvesNormal.Curves[isLast ? GetCurveIndex(slotGameResult) : 0];
            Animation.Stop();
            Animation.Delay = index * 0.2f;
            Animation.Duration = baseTime + curve.AdditionalTime;
            if (auto)
            {
                Animation.Delay *= 0.6f;
                Animation.Duration *= 0.6f;
            }

            Animation.From = Animation.To;
            Animation.To = new Vector3(value.Key * ANGLE + 905, 0f, 0f);
            Animation.AddOnFinish(_ =>
            {
                Animation.To.x += ADDITIONAL_ROUNDS;
                if (isLast)
                {
                    Complete?.Invoke();
                }
            });
            Animation.Curve = curve.Curve;

            RendererAnimation.Curve = curve.BlurCurve;
            RendererAnimation.Delay = Animation.Delay * 1.05f;
            RendererAnimation.Duration = Animation.Duration * 0.95f;

            Animation.Play(false);
            RendererAnimation.Play(false);

            StartCoroutine(StartSound(index));
            StartCoroutine(EndSound());
            if (isLast)
            {
                StartCoroutine(EarlyNotify());
            }
        }

        // PORTED_RVA: 0x4af9140
        private IEnumerator StartSound(int index)
        {
            if (Animation.Delay > 0f)
            {
                yield return new WaitForSeconds(Animation.Delay);
            }

            _rollSound = _soundManager.PlaySound("sounds_slot_car_roll" + (index + 1));
        }

        // PORTED_RVA: 0x4af91bc
        private IEnumerator EndSound()
        {
            yield return new WaitForSeconds(Animation.Delay + Animation.Duration - 0.25f);
            if (_rollSound != null)
            {
                _rollSound.Stop();
            }

            _soundManager.PlaySound("sounds_slot_car_roll_stop");
        }

        // PORTED_RVA: 0x4af9228
        private IEnumerator EarlyNotify()
        {
            yield return new WaitForSeconds(Animation.Duration);
            ShowNotify?.Invoke();
        }

        // PORTED_RVA: 0x4af9054
        private int GetCurveIndex(SlotGameResult slotGameResult)
        {
            int totalWeight = 0;
            for (int i = 0; i < CurvesNormal.Curves.Length; i++)
            {
                totalWeight += GetWeight(CurvesNormal.Curves[i], slotGameResult);
            }

            int rnd = Random.Range(0, totalWeight);
            int accumulated = 0;
            for (int i = 0; i < CurvesNormal.Curves.Length; i++)
            {
                accumulated += GetWeight(CurvesNormal.Curves[i], slotGameResult);
                if (rnd <= accumulated)
                {
                    return i;
                }
            }

            return 0;
        }

        // PORTED_RVA: 0x4af930c
        private int GetWeight(SlotMachineCurve curve, SlotGameResult slotGameResult)
        {
            switch (slotGameResult)
            {
                case SlotGameResult.None:
                    return curve.NoneWeight;
                case SlotGameResult.Simple:
                    return curve.SimpleWeight;
                case SlotGameResult.Good:
                    return curve.GoodWeight;
                case SlotGameResult.Super:
                    return curve.SuperWeight;
                default:
                    return 0;
            }
        }

        // PORTED_RVA: 0x4af9370
        public override void Dispose()
        {
            StopAllCoroutines();
            Animation.Stop();
        }

        // PORTED_RVA: 0x4af9398
        public SlotMachineWheelController()
        {
        }
    }
}
