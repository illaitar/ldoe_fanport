// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.SlotMachineObjectContainer
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    public class SlotMachineObjectContainer : LyingObjectContainer, IResourceComponentController, ISlotMachineObjectContainer
    {
        [Space]
        public HeaderController Header;
        [Space]
        public Animator LightsAnimator;
        public RotateAnimation RotateAnimation;
        [Space]
        public SlotMachineWheelController[] Wheels;
        public RendererFloatParamAnimation[] WheelsGlow;
        [Space]
        public SfxInstanceController SmallRewardSfx;
        public SfxInstanceController BigRewardSfx;
        [Space]
        public SlotMachineCurvesSo CurvesNormal;
        [Space]
        public ParticleSystem CoinsSfx;
        [Space]
        public BucketAnimation BucketAnimation;
        [Space]
        [SerializeField]
        public SlotMachineStatesController SlotMachineStates;
        private readonly int _actionLightWinKey;

        // PORTED_RVA: 0x4af6abc
        // PORTED_RVA: 0x4af6b58
        public event Action ShowNotify;

        // PORTED_RVA: 0x4af6bf4
        // PORTED_RVA: 0x4af6c90
        public event Action SpinComplete;

        // PORTED_RVA: 0x4af6d2c
        // PORTED_RVA: 0x4af6dc8
        public event Action SuperGameStart;

        // PORTED_RVA: 0x4af6e64
        public override void Init(IViewContext viewContext)
        {
            base.Init(viewContext);
            for (int i = 0; i < Wheels.Length; i++)
            {
                Wheels[i].Init(ViewContext.SoundManager);
            }

            Header.PlayStart();
            SlotMachineStates.Init(ViewContext);
            ViewContext.SoundManager.PlaySound("sounds_slot_car_engine_loop", RootTransform);
            Attach();
        }

        // PORTED_RVA: 0x4af71b4
        public void InitResource(string resourceId, double value)
        {
            BucketAnimation.SetCaps((int)value);
        }

        // PORTED_RVA: 0x4af71e0
        public void PlayHeaderStart()
        {
            Header.PlayStart();
        }

        // PORTED_RVA: 0x4af71f4
        public void UpdateResource(string resourceId, double oldValue, double newValue)
        {
            BucketAnimation.AnimateCaps((int)newValue);
        }

        // PORTED_RVA: 0x4af7234
        public void Spin(KeyValuePair<int, bool>[] values, bool auto, SlotGameResult slotGameResult)
        {
            SlotMachineStates.Inc();
            HideGlow();
            float baseTime = Random.Range(CurvesNormal.BaseMinTime, CurvesNormal.BaseMaxTime);
            for (int i = 0; i < Wheels.Length; i++)
            {
                Wheels[i].Spin(values[i], i, baseTime, auto, slotGameResult);
            }

            ViewContext.SoundManager.PlaySound("sounds_slot_car_engine_accelerate");
        }

        // PORTED_RVA: 0x4af74c0
        public void SimpleReward(int amount)
        {
            if (amount <= 100)
            {
                Header.PlayWin(amount);
                LightsAnimator.SetTrigger(_actionLightWinKey);
            }
            else
            {
                SmallRewardSfx.Play();
                Header.PlayBigWin(amount);
                LightsAnimator.SetTrigger(_actionLightWinKey);
                ViewContext.SoundManager.PlaySound("sounds_slot_car_win");
            }

            StartCoroutine(ExecuteSfxWithPossibleDelay(amount));
        }

        // PORTED_RVA: 0x4af768c
        private IEnumerator ExecuteSfxWithPossibleDelay(int amount)
        {
            while (CoinsSfx.isPlaying)
            {
                yield return null;
            }

            ParticleSystem.MainModule main = CoinsSfx.main;
            if (amount < 100)
            {
                main.duration = 0.6f;
            }
            else
            {
                main.duration = amount < 250 ? 0.8f : 1.2f;
            }

            int rateOverTime;
            if (amount < 10)
            {
                rateOverTime = amount * 2;
            }
            else if (amount < 20)
            {
                rateOverTime = (int)(amount * 1.5f);
            }
            else
            {
                rateOverTime = amount > 29 ? amount / 2 : amount;
            }

            ParticleSystem.EmissionModule emission = CoinsSfx.emission;
            emission.rateOverTime = rateOverTime;
            CoinsSfx.Play();
            BucketAnimation.ShakeBucket();
            ViewContext.SoundManager.PlaySound("sounds_slot_car_win_caps");
            yield return null;
        }

        // PORTED_RVA: 0x4af7710
        public void SuperGame()
        {
            SlotMachineStates.AnimateMax();
            Header.PlayJackpot();
            BigRewardSfx.Play();
            LightsAnimator.SetTrigger(_actionLightWinKey);
            StartCoroutine(SuperGameDelay());
            ViewContext.SoundManager.PlaySound("sounds_slot_car_jack_pot");
        }

        // PORTED_RVA: 0x4af78a8
        private IEnumerator SuperGameDelay()
        {
            yield return new WaitForSeconds(1.2f);
            SlotMachineStates.StopAnimations();
            SuperGameStart?.Invoke();
        }

        // PORTED_RVA: 0x4af791c
        private void OnSpinComplete()
        {
            SpinComplete?.Invoke();
            ActivateGlow();
        }

        // PORTED_RVA: 0x4af7b18
        private void OnShowNotify()
        {
            ShowNotify?.Invoke();
        }

        // PORTED_RVA: 0x4af7948
        private void ActivateGlow()
        {
            for (int i = 0; i < Wheels.Length; i++)
            {
                if (Wheels[i].IsComboPart)
                {
                    WheelsGlow[i].To = ViewContext.DayNightTimeManager.CurrentState == DayNightState.Day ? 0.5f : 0.7f;
                    WheelsGlow[i].Play();
                }
            }
        }

        // PORTED_RVA: 0x4af742c
        private void HideGlow()
        {
            for (int i = 0; i < Wheels.Length; i++)
            {
                if (Wheels[i].IsComboPart)
                {
                    WheelsGlow[i].PlayInvert();
                }
            }
        }

        // PORTED_RVA: 0x4af70b0
        private void Attach()
        {
            Wheels[2].Complete += OnSpinComplete;
            Wheels[2].ShowNotify += OnShowNotify;
        }

        // PORTED_RVA: 0x4af7b34
        private void Detach()
        {
            Wheels[2].Complete -= OnSpinComplete;
            Wheels[2].ShowNotify -= OnShowNotify;
        }

        // PORTED_RVA: 0x4af7c38
        public void Exit()
        {
            HideGlow();
        }

        // PORTED_RVA: 0x4af7c3c
        public void ShowSuperGame(EntityContext context, SlotsMachineViewDescription slotsViewDescription, Action onSuperGameComplete)
        {
            Descriptions<object> parameters = new Descriptions<object>
            {
                { "custom_main_ui", true },
                { "content_view", slotsViewDescription.SuperGameContentId },
                { "close_action", onSuperGameComplete }
            };
            context.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("super_game", parameters));
        }

        // PORTED_RVA: 0x4af7e0c
        public override void Dispose()
        {
            Detach();
            StopAllCoroutines();
            RotateAnimation.Stop();
            Header.Dispose();
            BucketAnimation.Dispose();
            for (int i = 0; i < Wheels.Length; i++)
            {
                Wheels[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4af7ebc
        public SlotMachineObjectContainer()
        {
            _actionLightWinKey = Animator.StringToHash("ActionLightWin");
        }
    }
}
