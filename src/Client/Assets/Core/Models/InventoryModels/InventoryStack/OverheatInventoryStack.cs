// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack
using System;
using System.Collections.Generic;
using Assets.Core.Models.TsNow;
using UnityEngine;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class OverheatInventoryStack : WeaponInventoryStack
    {
        private const double Bias = 0.01d;

        // PORTED_RVA: 0x5d7f390, 0x5d7f42c
        public event Action RotorRotationStarted;

        // PORTED_RVA: 0x5d7f4c8, 0x5d7f578
        public event Action<bool> HeatingStateChanged;

        // PORTED_RVA: 0x5d7f628, 0x5d7f6d8
        public event Action<double> TemperatureChanged;

        // PORTED_RVA: 0x5d7f788, 0x5d7f838
        public event Action<double> RotationChanged;

        // PORTED_RVA: 0x5d7f8e8, 0x5d7f8f0
        public double LastShootingTime { get; private set; }

        // PORTED_RVA: 0x5d7f8f8, 0x5d7f900
        public double LastRotationTime { get; private set; }

        // PORTED_RVA: 0x5d7f908, 0x5d7f910
        public double Rotation { get; private set; }

        // PORTED_RVA: 0x5d7f918, 0x5d7f920
        public double Temperature { get; private set; }

        // PORTED_RVA: 0x5d7f928, 0x5d7f930
        public bool IsOverheat { get; private set; }

        // PORTED_RVA: 0x5d7f938
        public OverheatWeaponInventoryStackDescription OverheatDescription { get; }

        // PORTED_RVA: 0x5d7f940, 0x5d7f948
        public bool ActiveState { get; set; }

        // PORTED_RVA: 0x5d7f950
        public OverheatInventoryStack(string id, OverheatWeaponInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            OverheatDescription = description;
        }

        // PORTED_RVA: 0x5d7f980
        public void AddHeat(double delta)
        {
            Temperature = Math.Max(0.0, Math.Min(OverheatDescription.OverheatTime, Temperature + delta));
            CallTemperatureChanged(Temperature);
        }

        // PORTED_RVA: 0x5d7fa60
        public void AddRotation(double delta)
        {
            Rotation = Math.Max(0.0, Math.Min(OverheatDescription.RotorStartTime, Rotation + delta));
            CallRotationChanged(Rotation);
        }

        // PORTED_RVA: 0x5d7fb40
        public void SetRotationTime(double timeNow)
        {
            LastRotationTime = timeNow;
        }

        // PORTED_RVA: 0x5d7fb48
        public void SetShootingTime(double timeNow)
        {
            LastShootingTime = timeNow;
        }

        // PORTED_RVA: 0x5d7fb50
        public bool CheckTemperatureMax()
        {
            return Temperature + Bias >= OverheatDescription.OverheatTime;
        }

        // PORTED_RVA: 0x5d7fb80
        public bool CheckRotationMax()
        {
            return Rotation + Bias >= OverheatDescription.RotorStartTime;
        }

        // PORTED_RVA: 0x5d7fbb0
        public void SetCurrentOverheatState(bool isOverheat)
        {
            if (IsOverheat != isOverheat)
            {
                IsOverheat = isOverheat;
                CallHeatingStateChanged(isOverheat);
            }
        }

        // PORTED_RVA: 0x5d7fc0c
        public bool CheckTemperatureMin()
        {
            return Temperature - Bias <= 0.0;
        }

        // PORTED_RVA: 0x5d7fc28
        public void UpdateCurrentRotation(ITsNow timeNow)
        {
            // LDOE_PATCH: do not spin down rotor while weapon/tool is actively firing or running
            if (ActiveState)
            {
                return;
            }

            float elapsed = Mathf.Clamp((float)(timeNow.Now - LastRotationTime), 0f, Time.deltaTime);
            if (elapsed > 0f)
            {
                AddRotation(-elapsed);
                LastRotationTime = timeNow.Now;
            }
        }

        // PORTED_RVA: 0x5d7fd74
        public void UpdateCurrentTemperature(ITsNow timeNow)
        {
            // LDOE_PATCH: do not cool down weapon temperature while actively firing
            if (ActiveState)
            {
                return;
            }

            float elapsed = Mathf.Clamp((float)(timeNow.Now - LastShootingTime), 0f, Time.deltaTime);
            if (elapsed > 0f)
            {
                AddHeat(-(elapsed * OverheatDescription.OverheatCooldownSpeedRatio));
                LastShootingTime = timeNow.Now;
            }
        }

        // PORTED_RVA: 0x5d7fa44
        private void CallTemperatureChanged(double newTemperature)
        {
            TemperatureChanged?.Invoke(newTemperature);
        }

        // PORTED_RVA: 0x5d7fb24
        private void CallRotationChanged(double newRotation)
        {
            RotationChanged?.Invoke(newRotation);
        }

        // PORTED_RVA: 0x5d7fbec
        private void CallHeatingStateChanged(bool isOverheat)
        {
            HeatingStateChanged?.Invoke(isOverheat);
        }

        // PORTED_RVA: 0x5d7fecc
        public void CallRotorRotationStarted()
        {
            RotorRotationStarted?.Invoke();
        }

        // PORTED_RVA: 0x5d7fee8
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x5d7fef0
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x5d7fef8
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d7ff00
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x5d7ff08
        public override int DefaultMaxAmount()
        {
            return 1;
        }
    }
}
