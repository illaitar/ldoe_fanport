// PORTED_CLASS: Assets.Core.Models.PlayerDrone.PlayerDroneModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Drones;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Models.Model.Drone;
using Models.Model.Drone.Description;

namespace Assets.Core.Models.PlayerDrone
{
    public class PlayerDroneModel : BaseCoreController, IPlayerDroneModel
    {
        private readonly Player _player;
        private DroneCollection _droneCollection;
        private DroneModulesCollection _modulesCollection;
        private Drone _droneModel;
        private readonly global::Client.Models.References.References _references;

        // PORTED_RVA: 0x5ca59c4
        // PORTED_RVA: 0x5ca5a60
        public event UpdatedHandler Updated;

        // PORTED_RVA: 0x5ca5afc
        // PORTED_RVA: 0x5ca5b98
        public event Action DroneStartCharge;

        // PORTED_RVA: 0x5ca5c34
        // PORTED_RVA: 0x5ca5cd0
        public event Action DroneStopCharge;

        // PORTED_RVA: 0x5ca5d6c
        // PORTED_RVA: 0x5ca5e08
        public event Action DroneSkipCharge;

        // PORTED_RVA: 0x5ca5ea4
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5ca5eac
        public ClientDroneDescription CurrentPlayerDroneDescription => _references.DronesDescription.Drones[GetCurrentDrone().Id];

        // PORTED_RVA: 0x5ca6048
        public PlayerDroneModel(Player player)
        {
            _player = player;
            _references = player.References;
        }

        // PORTED_RVA: 0x5ca6090
        protected override void OnActivate()
        {
            _droneModel = _player.Context.SyncContext.SyncGameManager.Models.UserEntities.UserEntity.Drone;
            _droneCollection = _droneModel.DroneCollection;
            _modulesCollection = _droneModel.ModulesCollection;
            _droneModel.Updated += Updated;
        }

        // PORTED_RVA: 0x5ca6290
        public bool IsDroneExist()
        {
            return _droneCollection.DroneExists();
        }

        // PORTED_RVA: 0x5ca5f94
        public IDroneModel GetCurrentDrone()
        {
            return _droneModel.GetCurrent().AsRight;
        }

        // PORTED_RVA: 0x5ca62a8
        public void StartCharge()
        {
            CurrentPlayerDroneDescription.ChargeDescription.StartCharge(_player.Context);
            DroneStartCharge?.Invoke();
        }

        // PORTED_RVA: 0x5ca62fc
        public void StopCharge(IDurabilityInventoryStack droneStack)
        {
            CurrentPlayerDroneDescription.ChargeDescription.StopCharge(_player.Context, droneStack);
            DroneStopCharge?.Invoke();
        }

        // PORTED_RVA: 0x5ca6364
        public void SkipDurationDroneCharge(IDurabilityInventoryStack droneStack, int countDurationsForSkip)
        {
            CurrentPlayerDroneDescription.ChargeDescription.SkipDurationDroneCharge(_player.Context, droneStack, countDurationsForSkip);
            DroneSkipCharge?.Invoke();
        }

        // PORTED_RVA: 0x5ca63d4
        public double GetChargeDuration()
        {
            return _player.Context.TsNow.Now - CurrentPlayerDroneDescription.ChargeDescription.GetStartChargeResource(_player.Context).GetAmount();
        }

        // PORTED_RVA: 0x5ca6538
        public double GetOneSegmentChargeDuration()
        {
            return CurrentPlayerDroneDescription.ChargeDescription.ChargeTimeOfOneDuration.Generate(_player, _player.Context.Arguments);
        }

        // PORTED_RVA: 0x5ca6610
        public int CalculateAccumulatedCharge(IDurabilityInventoryStack droneStack)
        {
            return CurrentPlayerDroneDescription.ChargeDescription.CalculateAccumulatedCharge(_player.Context, droneStack);
        }

        // PORTED_RVA: 0x5ca6654
        public IEither<IValue, IEnumerable<(string, string)>> GetSlots()
        {
            if (!_inited)
            {
                return new Left<IValue, IEnumerable<(string, string)>>(new StringValue("Not inited"));
            }
            IEither<IValue, IDroneModel> either = _droneModel.GetCurrent();
            if (either.IsLeft)
            {
                return new Left<IValue, IEnumerable<(string, string)>>(new StringValue("No drone"));
            }
            return new Right<IValue, IEnumerable<(string, string)>>(BuildSlotsMap(either.AsRight));
        }

        // PORTED_RVA: 0x5ca6874
        private IEnumerable<(string, string)> BuildSlotsMap(IDroneModel drone)
        {
            foreach (string slotId in drone.Description.Slots.Keys)
            {
                if (drone.TryGetSlot(slotId, out StringProperty slot))
                {
                    yield return (slotId, slot.Value);
                }
                else
                {
                    yield return (slotId, string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5ca6928
        public bool HasModule(string moduleId)
        {
            return _inited && _modulesCollection.HasModule(moduleId);
        }

        // PORTED_RVA: 0x5ca6950
        public bool IsModuleInstalled(string moduleId)
        {
            if (!_inited)
            {
                return false;
            }
            IEither<IValue, IDroneModel> either = _droneModel.GetCurrent();
            if (either.IsLeft)
            {
                return false;
            }
            return either.AsRight.IsInstalledInAnySlot(moduleId);
        }

        // PORTED_RVA: 0x5ca6afc
        public bool TryGetInstalledModule(out string moduleId, DroneModuleType moduleType)
        {
            moduleId = string.Empty;
            if (!_inited)
            {
                return false;
            }
            IEither<IValue, IDroneModel> either = _droneModel.GetCurrent();
            if (either.IsLeft)
            {
                return false;
            }
            IDroneModel drone = either.AsRight;
            foreach (string slotId in drone.Description.Slots.Keys)
            {
                if (drone.Description.Slots[slotId].Type == moduleType && drone.TryGetSlot(slotId, out StringProperty slot) && !slot.Value.Equals(drone.Description.Slots[slotId].DefaultModule.Id))
                {
                    moduleId = slot.Value;
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ca7030
        public bool CheckModuleIsInstalled(string moduleId)
        {
            if (!_inited)
            {
                return false;
            }
            IEither<IValue, IDroneModel> either = _droneModel.GetCurrent();
            if (either.IsLeft)
            {
                return false;
            }
            IDroneModel drone = either.AsRight;
            foreach (string slotId in drone.Description.Slots.Keys)
            {
                if (drone.TryGetSlot(slotId, out StringProperty slot) && slot.Value.Equals(moduleId))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ca73b8
        public IEither<IValue, WeaponInventoryStack> GetCurrentDroneWeaponStack()
        {
            if (!_inited)
            {
                return new Left<IValue, WeaponInventoryStack>(new StringValue("Not inited"));
            }
            IEither<IValue, IDroneModel> either = _droneModel.GetCurrent();
            if (either.IsLeft)
            {
                return new Left<IValue, WeaponInventoryStack>(new StringValue("There is no drone"));
            }
            IDroneModel drone = either.AsRight;
            string weaponStackId = CurrentPlayerDroneDescription.WeaponStack;
            if (!_player.Context.References.InventoryStacks.TryGetValue(weaponStackId, out InventoryStackDescription stackDescr) || !(stackDescr is WeaponInventoryStackDescription weaponStackDescr))
            {
                return new Left<IValue, WeaponInventoryStack>(new StringValue("There is no weapon stack " + weaponStackId));
            }
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(weaponStackDescr.Type, new object[] { weaponStackId, weaponStackDescr, EmptyRaw.Default });
            UpdateDroneStackSlots(weaponStack, drone);
            return new Right<IValue, WeaponInventoryStack>(weaponStack);
        }

        // PORTED_RVA: 0x5ca7920
        public WeaponInventoryStack UpgradePlayerDroneStack(WeaponInventoryStack weaponStack)
        {
            int boost = (int)CurrentPlayerDroneDescription.BoostDurability.Generate(_player, _player.Context.Arguments);
            weaponStack.BoostMaxDurability(boost);
            return weaponStack;
        }

        // PORTED_RVA: 0x5ca7a44
        public WeaponInventoryStack GetPlayerDroneStack()
        {
            string droneStackId = CurrentPlayerDroneDescription.DroneStack;
            InventoryStackDescription descr = _references.InventoryStacks[droneStackId];
            WeaponInventoryStack stack = (WeaponInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(descr.Type, new object[] { droneStackId, descr, EmptyRaw.Default });
            UpgradePlayerDroneStack(stack);
            stack.SetDurability(0);
            UpdateDroneStackSlots(stack, GetCurrentDrone());
            return stack;
        }

        // PORTED_RVA: 0x5ca78c4
        public void UpdateDroneStackSlots(WeaponInventoryStack stack, IDroneModel droneModel)
        {
            stack.SetModules(GetDroneWeaponSlots(stack.Description, droneModel));
        }

        // PORTED_RVA: 0x5ca7d0c
        private Dictionary<string, string> GetDroneWeaponSlots(WeaponInventoryStackDescription stackDescription, IDroneModel droneModel)
        {
            Dictionary<string, string> slots = new Dictionary<string, string>();
            foreach (string slotId in stackDescription.Slots)
            {
                if (droneModel.TryGetSlot(slotId, out StringProperty slot))
                {
                    slots.Add(slotId, slot.Value);
                }
            }
            return slots;
        }

        // PORTED_RVA: 0x5ca7f70
        public IEither<IValue, IDroneModule> GetModule(string moduleId)
        {
            if (!_inited)
            {
                return new Left<IValue, IDroneModule>(new StringValue("Not inited"));
            }
            return _modulesCollection.GetModule(moduleId);
        }

        // PORTED_RVA: 0x5ca804c
        protected override void OnDeactivate()
        {
            _droneModel.Updated -= Updated;
        }
    }
}
