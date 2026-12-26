// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.PlayerInputControls
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class PlayerInputControls : global::UnityEngine.InputSystem.IInputActionCollection2, global::UnityEngine.InputSystem.IInputActionCollection, global::System.Collections.Generic.IEnumerable<global::UnityEngine.InputSystem.InputAction>, global::System.Collections.IEnumerable, global::System.IDisposable
    {
        public struct BattleActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a86c2c
            public global::UnityEngine.InputSystem.InputAction Interact => m_Wrapper.m_Battle_Interact;
            // PORTED_RVA: 0x4a86c44
            public global::UnityEngine.InputSystem.InputAction Attack => m_Wrapper.m_Battle_Attack;
            // PORTED_RVA: 0x4a86c5c
            public global::UnityEngine.InputSystem.InputAction WeaponPerk => m_Wrapper.m_Battle_WeaponPerk;
            // PORTED_RVA: 0x4a86c74
            public global::UnityEngine.InputSystem.InputAction QuickSlot1 => m_Wrapper.m_Battle_QuickSlot1;
            // PORTED_RVA: 0x4a86c8c
            public global::UnityEngine.InputSystem.InputAction QuickSlot2 => m_Wrapper.m_Battle_QuickSlot2;
            // PORTED_RVA: 0x4a86ca4
            public global::UnityEngine.InputSystem.InputAction SwitchTarget => m_Wrapper.m_Battle_SwitchTarget;
            // PORTED_RVA: 0x4a86cbc
            public global::UnityEngine.InputSystem.InputAction Perk => m_Wrapper.m_Battle_Perk;
            // PORTED_RVA: 0x4a86cd4
            public global::UnityEngine.InputSystem.InputAction MovementPerk => m_Wrapper.m_Battle_MovementPerk;
            // PORTED_RVA: 0x4a86cec
            public global::UnityEngine.InputSystem.InputAction Building => m_Wrapper.m_Battle_Building;
            // PORTED_RVA: 0x4a86d04
            public global::UnityEngine.InputSystem.InputAction LevelUpPerkChoice => m_Wrapper.m_Battle_LevelUpPerkChoice;
            // PORTED_RVA: 0x4a86d1c
            public global::UnityEngine.InputSystem.InputAction SyncSpell1 => m_Wrapper.m_Battle_SyncSpell1;
            // PORTED_RVA: 0x4a86d34
            public global::UnityEngine.InputSystem.InputAction SyncSpell2 => m_Wrapper.m_Battle_SyncSpell2;
            // PORTED_RVA: 0x4a86d4c
            public global::UnityEngine.InputSystem.InputAction SyncSpell3 => m_Wrapper.m_Battle_SyncSpell3;
            // PORTED_RVA: 0x4a86d64
            public global::UnityEngine.InputSystem.InputAction Aim => m_Wrapper.m_Battle_Aim;
            // PORTED_RVA: 0x4a86ddc
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a86c24
            public BattleActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a86d7c
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_Battle; }
            // PORTED_RVA: 0x4a86d94
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a86db8
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a86e00
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.BattleActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a86e14
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBattleActions instance)
            {
                if (instance == null || m_Wrapper.m_BattleActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_BattleActionsCallbackInterfaces.Add(instance);
                Interact.started += instance.OnInteract;
                Interact.performed += instance.OnInteract;
                Interact.canceled += instance.OnInteract;
                Attack.started += instance.OnAttack;
                Attack.performed += instance.OnAttack;
                Attack.canceled += instance.OnAttack;
                WeaponPerk.started += instance.OnWeaponPerk;
                WeaponPerk.performed += instance.OnWeaponPerk;
                WeaponPerk.canceled += instance.OnWeaponPerk;
                QuickSlot1.started += instance.OnQuickSlot1;
                QuickSlot1.performed += instance.OnQuickSlot1;
                QuickSlot1.canceled += instance.OnQuickSlot1;
                QuickSlot2.started += instance.OnQuickSlot2;
                QuickSlot2.performed += instance.OnQuickSlot2;
                QuickSlot2.canceled += instance.OnQuickSlot2;
                SwitchTarget.started += instance.OnSwitchTarget;
                SwitchTarget.performed += instance.OnSwitchTarget;
                SwitchTarget.canceled += instance.OnSwitchTarget;
                Perk.started += instance.OnPerk;
                Perk.performed += instance.OnPerk;
                Perk.canceled += instance.OnPerk;
                MovementPerk.started += instance.OnMovementPerk;
                MovementPerk.performed += instance.OnMovementPerk;
                MovementPerk.canceled += instance.OnMovementPerk;
                Building.started += instance.OnBuilding;
                Building.performed += instance.OnBuilding;
                Building.canceled += instance.OnBuilding;
                LevelUpPerkChoice.started += instance.OnLevelUpPerkChoice;
                LevelUpPerkChoice.performed += instance.OnLevelUpPerkChoice;
                LevelUpPerkChoice.canceled += instance.OnLevelUpPerkChoice;
                SyncSpell1.started += instance.OnSyncSpell1;
                SyncSpell1.performed += instance.OnSyncSpell1;
                SyncSpell1.canceled += instance.OnSyncSpell1;
                SyncSpell2.started += instance.OnSyncSpell2;
                SyncSpell2.performed += instance.OnSyncSpell2;
                SyncSpell2.canceled += instance.OnSyncSpell2;
                SyncSpell3.started += instance.OnSyncSpell3;
                SyncSpell3.performed += instance.OnSyncSpell3;
                SyncSpell3.canceled += instance.OnSyncSpell3;
                Aim.started += instance.OnAim;
                Aim.performed += instance.OnAim;
                Aim.canceled += instance.OnAim;
            }
            // PORTED_RVA: 0x4a886dc
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBattleActions instance)
            {
                Interact.started -= instance.OnInteract;
                Interact.performed -= instance.OnInteract;
                Interact.canceled -= instance.OnInteract;
                Attack.started -= instance.OnAttack;
                Attack.performed -= instance.OnAttack;
                Attack.canceled -= instance.OnAttack;
                WeaponPerk.started -= instance.OnWeaponPerk;
                WeaponPerk.performed -= instance.OnWeaponPerk;
                WeaponPerk.canceled -= instance.OnWeaponPerk;
                QuickSlot1.started -= instance.OnQuickSlot1;
                QuickSlot1.performed -= instance.OnQuickSlot1;
                QuickSlot1.canceled -= instance.OnQuickSlot1;
                QuickSlot2.started -= instance.OnQuickSlot2;
                QuickSlot2.performed -= instance.OnQuickSlot2;
                QuickSlot2.canceled -= instance.OnQuickSlot2;
                SwitchTarget.started -= instance.OnSwitchTarget;
                SwitchTarget.performed -= instance.OnSwitchTarget;
                SwitchTarget.canceled -= instance.OnSwitchTarget;
                Perk.started -= instance.OnPerk;
                Perk.performed -= instance.OnPerk;
                Perk.canceled -= instance.OnPerk;
                MovementPerk.started -= instance.OnMovementPerk;
                MovementPerk.performed -= instance.OnMovementPerk;
                MovementPerk.canceled -= instance.OnMovementPerk;
                Building.started -= instance.OnBuilding;
                Building.performed -= instance.OnBuilding;
                Building.canceled -= instance.OnBuilding;
                LevelUpPerkChoice.started -= instance.OnLevelUpPerkChoice;
                LevelUpPerkChoice.performed -= instance.OnLevelUpPerkChoice;
                LevelUpPerkChoice.canceled -= instance.OnLevelUpPerkChoice;
                SyncSpell1.started -= instance.OnSyncSpell1;
                SyncSpell1.performed -= instance.OnSyncSpell1;
                SyncSpell1.canceled -= instance.OnSyncSpell1;
                SyncSpell2.started -= instance.OnSyncSpell2;
                SyncSpell2.performed -= instance.OnSyncSpell2;
                SyncSpell2.canceled -= instance.OnSyncSpell2;
                SyncSpell3.started -= instance.OnSyncSpell3;
                SyncSpell3.performed -= instance.OnSyncSpell3;
                SyncSpell3.canceled -= instance.OnSyncSpell3;
                Aim.started -= instance.OnAim;
                Aim.performed -= instance.OnAim;
                Aim.canceled -= instance.OnAim;
            }
            // PORTED_RVA: 0x4a89edc
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBattleActions instance)
            {
                if (m_Wrapper.m_BattleActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a89f58
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBattleActions instance)
            {
                foreach (var item in m_Wrapper.m_BattleActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_BattleActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public struct TransportActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a8a0e4
            public global::UnityEngine.InputSystem.InputAction SpeedLimit => m_Wrapper.m_Transport_SpeedLimit;
            // PORTED_RVA: 0x4a8a0fc
            public global::UnityEngine.InputSystem.InputAction Break => m_Wrapper.m_Transport_Break;
            // PORTED_RVA: 0x4a8a114
            public global::UnityEngine.InputSystem.InputAction SteerRight => m_Wrapper.m_Transport_SteerRight;
            // PORTED_RVA: 0x4a8a12c
            public global::UnityEngine.InputSystem.InputAction SteerLeft => m_Wrapper.m_Transport_SteerLeft;
            // PORTED_RVA: 0x4a8a144
            public global::UnityEngine.InputSystem.InputAction Gas => m_Wrapper.m_Transport_Gas;
            // PORTED_RVA: 0x4a8a15c
            public global::UnityEngine.InputSystem.InputAction Leave => m_Wrapper.m_Transport_Leave;
            // PORTED_RVA: 0x4a8a1d4
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a8a0dc
            public TransportActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a8a174
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_Transport; }
            // PORTED_RVA: 0x4a8a18c
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a8a1b0
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a8a1f8
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.TransportActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a8a20c
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.ITransportActions instance)
            {
                if (instance == null || m_Wrapper.m_TransportActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_TransportActionsCallbackInterfaces.Add(instance);
                SpeedLimit.started += instance.OnSpeedLimit;
                SpeedLimit.performed += instance.OnSpeedLimit;
                SpeedLimit.canceled += instance.OnSpeedLimit;
                Break.started += instance.OnBreak;
                Break.performed += instance.OnBreak;
                Break.canceled += instance.OnBreak;
                SteerRight.started += instance.OnSteerRight;
                SteerRight.performed += instance.OnSteerRight;
                SteerRight.canceled += instance.OnSteerRight;
                SteerLeft.started += instance.OnSteerLeft;
                SteerLeft.performed += instance.OnSteerLeft;
                SteerLeft.canceled += instance.OnSteerLeft;
                Gas.started += instance.OnGas;
                Gas.performed += instance.OnGas;
                Gas.canceled += instance.OnGas;
                Leave.started += instance.OnLeave;
                Leave.performed += instance.OnLeave;
                Leave.canceled += instance.OnLeave;
            }
            // PORTED_RVA: 0x4a8ad54
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.ITransportActions instance)
            {
                SpeedLimit.started -= instance.OnSpeedLimit;
                SpeedLimit.performed -= instance.OnSpeedLimit;
                SpeedLimit.canceled -= instance.OnSpeedLimit;
                Break.started -= instance.OnBreak;
                Break.performed -= instance.OnBreak;
                Break.canceled -= instance.OnBreak;
                SteerRight.started -= instance.OnSteerRight;
                SteerRight.performed -= instance.OnSteerRight;
                SteerRight.canceled -= instance.OnSteerRight;
                SteerLeft.started -= instance.OnSteerLeft;
                SteerLeft.performed -= instance.OnSteerLeft;
                SteerLeft.canceled -= instance.OnSteerLeft;
                Gas.started -= instance.OnGas;
                Gas.performed -= instance.OnGas;
                Gas.canceled -= instance.OnGas;
                Leave.started -= instance.OnLeave;
                Leave.performed -= instance.OnLeave;
                Leave.canceled -= instance.OnLeave;
            }
            // PORTED_RVA: 0x4a8b7d4
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.ITransportActions instance)
            {
                if (m_Wrapper.m_TransportActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a8b850
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.ITransportActions instance)
            {
                foreach (var item in m_Wrapper.m_TransportActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_TransportActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public struct GlobalMapActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a8b9dc
            public global::UnityEngine.InputSystem.InputAction EnterLocation => m_Wrapper.m_GlobalMap_EnterLocation;
            // PORTED_RVA: 0x4a8b9f4
            public global::UnityEngine.InputSystem.InputAction CenterOnPlayer => m_Wrapper.m_GlobalMap_CenterOnPlayer;
            // PORTED_RVA: 0x4a8ba0c
            public global::UnityEngine.InputSystem.InputAction Quest1 => m_Wrapper.m_GlobalMap_Quest1;
            // PORTED_RVA: 0x4a8ba24
            public global::UnityEngine.InputSystem.InputAction Quest2 => m_Wrapper.m_GlobalMap_Quest2;
            // PORTED_RVA: 0x4a8ba3c
            public global::UnityEngine.InputSystem.InputAction Quest3 => m_Wrapper.m_GlobalMap_Quest3;
            // PORTED_RVA: 0x4a8ba54
            public global::UnityEngine.InputSystem.InputAction Quest4 => m_Wrapper.m_GlobalMap_Quest4;
            // PORTED_RVA: 0x4a8ba6c
            public global::UnityEngine.InputSystem.InputAction Quest5 => m_Wrapper.m_GlobalMap_Quest5;
            // PORTED_RVA: 0x4a8ba84
            public global::UnityEngine.InputSystem.InputAction Quest6 => m_Wrapper.m_GlobalMap_Quest6;
            // PORTED_RVA: 0x4a8ba9c
            public global::UnityEngine.InputSystem.InputAction Quest7 => m_Wrapper.m_GlobalMap_Quest7;
            // PORTED_RVA: 0x4a8bab4
            public global::UnityEngine.InputSystem.InputAction Quest8 => m_Wrapper.m_GlobalMap_Quest8;
            // PORTED_RVA: 0x4a8bacc
            public global::UnityEngine.InputSystem.InputAction Quest9 => m_Wrapper.m_GlobalMap_Quest9;
            // PORTED_RVA: 0x4a8bae4
            public global::UnityEngine.InputSystem.InputAction Quest10 => m_Wrapper.m_GlobalMap_Quest10;
            // PORTED_RVA: 0x4a8bafc
            public global::UnityEngine.InputSystem.InputAction SwitchCharacter => m_Wrapper.m_GlobalMap_SwitchCharacter;
            // PORTED_RVA: 0x4a8bb14
            public global::UnityEngine.InputSystem.InputAction Zoom => m_Wrapper.m_GlobalMap_Zoom;
            // PORTED_RVA: 0x4a8bb2c
            public global::UnityEngine.InputSystem.InputAction Pan => m_Wrapper.m_GlobalMap_Pan;
            // PORTED_RVA: 0x4a8bba4
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a8b9d4
            public GlobalMapActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a8bb44
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_GlobalMap; }
            // PORTED_RVA: 0x4a8bb5c
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a8bb80
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a8bbc8
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.GlobalMapActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a8bbdc
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGlobalMapActions instance)
            {
                if (instance == null || m_Wrapper.m_GlobalMapActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_GlobalMapActionsCallbackInterfaces.Add(instance);
                EnterLocation.started += instance.OnEnterLocation;
                EnterLocation.performed += instance.OnEnterLocation;
                EnterLocation.canceled += instance.OnEnterLocation;
                CenterOnPlayer.started += instance.OnCenterOnPlayer;
                CenterOnPlayer.performed += instance.OnCenterOnPlayer;
                CenterOnPlayer.canceled += instance.OnCenterOnPlayer;
                Quest1.started += instance.OnQuest1;
                Quest1.performed += instance.OnQuest1;
                Quest1.canceled += instance.OnQuest1;
                Quest2.started += instance.OnQuest2;
                Quest2.performed += instance.OnQuest2;
                Quest2.canceled += instance.OnQuest2;
                Quest3.started += instance.OnQuest3;
                Quest3.performed += instance.OnQuest3;
                Quest3.canceled += instance.OnQuest3;
                Quest4.started += instance.OnQuest4;
                Quest4.performed += instance.OnQuest4;
                Quest4.canceled += instance.OnQuest4;
                Quest5.started += instance.OnQuest5;
                Quest5.performed += instance.OnQuest5;
                Quest5.canceled += instance.OnQuest5;
                Quest6.started += instance.OnQuest6;
                Quest6.performed += instance.OnQuest6;
                Quest6.canceled += instance.OnQuest6;
                Quest7.started += instance.OnQuest7;
                Quest7.performed += instance.OnQuest7;
                Quest7.canceled += instance.OnQuest7;
                Quest8.started += instance.OnQuest8;
                Quest8.performed += instance.OnQuest8;
                Quest8.canceled += instance.OnQuest8;
                Quest9.started += instance.OnQuest9;
                Quest9.performed += instance.OnQuest9;
                Quest9.canceled += instance.OnQuest9;
                Quest10.started += instance.OnQuest10;
                Quest10.performed += instance.OnQuest10;
                Quest10.canceled += instance.OnQuest10;
                SwitchCharacter.started += instance.OnSwitchCharacter;
                SwitchCharacter.performed += instance.OnSwitchCharacter;
                SwitchCharacter.canceled += instance.OnSwitchCharacter;
                Zoom.started += instance.OnZoom;
                Zoom.performed += instance.OnZoom;
                Zoom.canceled += instance.OnZoom;
                Pan.started += instance.OnPan;
                Pan.performed += instance.OnPan;
                Pan.canceled += instance.OnPan;
            }
            // PORTED_RVA: 0x4a8d654
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGlobalMapActions instance)
            {
                EnterLocation.started -= instance.OnEnterLocation;
                EnterLocation.performed -= instance.OnEnterLocation;
                EnterLocation.canceled -= instance.OnEnterLocation;
                CenterOnPlayer.started -= instance.OnCenterOnPlayer;
                CenterOnPlayer.performed -= instance.OnCenterOnPlayer;
                CenterOnPlayer.canceled -= instance.OnCenterOnPlayer;
                Quest1.started -= instance.OnQuest1;
                Quest1.performed -= instance.OnQuest1;
                Quest1.canceled -= instance.OnQuest1;
                Quest2.started -= instance.OnQuest2;
                Quest2.performed -= instance.OnQuest2;
                Quest2.canceled -= instance.OnQuest2;
                Quest3.started -= instance.OnQuest3;
                Quest3.performed -= instance.OnQuest3;
                Quest3.canceled -= instance.OnQuest3;
                Quest4.started -= instance.OnQuest4;
                Quest4.performed -= instance.OnQuest4;
                Quest4.canceled -= instance.OnQuest4;
                Quest5.started -= instance.OnQuest5;
                Quest5.performed -= instance.OnQuest5;
                Quest5.canceled -= instance.OnQuest5;
                Quest6.started -= instance.OnQuest6;
                Quest6.performed -= instance.OnQuest6;
                Quest6.canceled -= instance.OnQuest6;
                Quest7.started -= instance.OnQuest7;
                Quest7.performed -= instance.OnQuest7;
                Quest7.canceled -= instance.OnQuest7;
                Quest8.started -= instance.OnQuest8;
                Quest8.performed -= instance.OnQuest8;
                Quest8.canceled -= instance.OnQuest8;
                Quest9.started -= instance.OnQuest9;
                Quest9.performed -= instance.OnQuest9;
                Quest9.canceled -= instance.OnQuest9;
                Quest10.started -= instance.OnQuest10;
                Quest10.performed -= instance.OnQuest10;
                Quest10.canceled -= instance.OnQuest10;
                SwitchCharacter.started -= instance.OnSwitchCharacter;
                SwitchCharacter.performed -= instance.OnSwitchCharacter;
                SwitchCharacter.canceled -= instance.OnSwitchCharacter;
                Zoom.started -= instance.OnZoom;
                Zoom.performed -= instance.OnZoom;
                Zoom.canceled -= instance.OnZoom;
                Pan.started -= instance.OnPan;
                Pan.performed -= instance.OnPan;
                Pan.canceled -= instance.OnPan;
            }
            // PORTED_RVA: 0x4a8f004
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGlobalMapActions instance)
            {
                if (m_Wrapper.m_GlobalMapActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a8f080
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGlobalMapActions instance)
            {
                foreach (var item in m_Wrapper.m_GlobalMapActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_GlobalMapActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public struct InventoryActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a8f20c
            public global::UnityEngine.InputSystem.InputAction Split => m_Wrapper.m_Inventory_Split;
            // PORTED_RVA: 0x4a8f224
            public global::UnityEngine.InputSystem.InputAction Delete => m_Wrapper.m_Inventory_Delete;
            // PORTED_RVA: 0x4a8f23c
            public global::UnityEngine.InputSystem.InputAction Use => m_Wrapper.m_Inventory_Use;
            // PORTED_RVA: 0x4a8f254
            public global::UnityEngine.InputSystem.InputAction TakeAll => m_Wrapper.m_Inventory_TakeAll;
            // PORTED_RVA: 0x4a8f26c
            public global::UnityEngine.InputSystem.InputAction PutAll => m_Wrapper.m_Inventory_PutAll;
            // PORTED_RVA: 0x4a8f284
            public global::UnityEngine.InputSystem.InputAction Merge => m_Wrapper.m_Inventory_Merge;
            // PORTED_RVA: 0x4a8f29c
            public global::UnityEngine.InputSystem.InputAction BackpackMerge => m_Wrapper.m_Inventory_BackpackMerge;
            // PORTED_RVA: 0x4a8f314
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a8f204
            public InventoryActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a8f2b4
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_Inventory; }
            // PORTED_RVA: 0x4a8f2cc
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a8f2f0
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a8f338
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.InventoryActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a8f34c
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IInventoryActions instance)
            {
                if (instance == null || m_Wrapper.m_InventoryActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_InventoryActionsCallbackInterfaces.Add(instance);
                Split.started += instance.OnSplit;
                Split.performed += instance.OnSplit;
                Split.canceled += instance.OnSplit;
                Delete.started += instance.OnDelete;
                Delete.performed += instance.OnDelete;
                Delete.canceled += instance.OnDelete;
                Use.started += instance.OnUse;
                Use.performed += instance.OnUse;
                Use.canceled += instance.OnUse;
                TakeAll.started += instance.OnTakeAll;
                TakeAll.performed += instance.OnTakeAll;
                TakeAll.canceled += instance.OnTakeAll;
                PutAll.started += instance.OnPutAll;
                PutAll.performed += instance.OnPutAll;
                PutAll.canceled += instance.OnPutAll;
                Merge.started += instance.OnMerge;
                Merge.performed += instance.OnMerge;
                Merge.canceled += instance.OnMerge;
                BackpackMerge.started += instance.OnBackpackMerge;
                BackpackMerge.performed += instance.OnBackpackMerge;
                BackpackMerge.canceled += instance.OnBackpackMerge;
            }
            // PORTED_RVA: 0x4a90044
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IInventoryActions instance)
            {
                Split.started -= instance.OnSplit;
                Split.performed -= instance.OnSplit;
                Split.canceled -= instance.OnSplit;
                Delete.started -= instance.OnDelete;
                Delete.performed -= instance.OnDelete;
                Delete.canceled -= instance.OnDelete;
                Use.started -= instance.OnUse;
                Use.performed -= instance.OnUse;
                Use.canceled -= instance.OnUse;
                TakeAll.started -= instance.OnTakeAll;
                TakeAll.performed -= instance.OnTakeAll;
                TakeAll.canceled -= instance.OnTakeAll;
                PutAll.started -= instance.OnPutAll;
                PutAll.performed -= instance.OnPutAll;
                PutAll.canceled -= instance.OnPutAll;
                Merge.started -= instance.OnMerge;
                Merge.performed -= instance.OnMerge;
                Merge.canceled -= instance.OnMerge;
                BackpackMerge.started -= instance.OnBackpackMerge;
                BackpackMerge.performed -= instance.OnBackpackMerge;
                BackpackMerge.canceled -= instance.OnBackpackMerge;
            }
            // PORTED_RVA: 0x4a90c74
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IInventoryActions instance)
            {
                if (m_Wrapper.m_InventoryActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a90cf0
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IInventoryActions instance)
            {
                foreach (var item in m_Wrapper.m_InventoryActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_InventoryActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public struct BuildingActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a90e7c
            public global::UnityEngine.InputSystem.InputAction SwitchCategory => m_Wrapper.m_Building_SwitchCategory;
            // PORTED_RVA: 0x4a90e94
            public global::UnityEngine.InputSystem.InputAction HideRoof => m_Wrapper.m_Building_HideRoof;
            // PORTED_RVA: 0x4a90f0c
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a90e74
            public BuildingActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a90eac
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_Building; }
            // PORTED_RVA: 0x4a90ec4
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a90ee8
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a90f30
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.BuildingActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a90f44
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBuildingActions instance)
            {
                if (instance == null || m_Wrapper.m_BuildingActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_BuildingActionsCallbackInterfaces.Add(instance);
                SwitchCategory.started += instance.OnSwitchCategory;
                SwitchCategory.performed += instance.OnSwitchCategory;
                SwitchCategory.canceled += instance.OnSwitchCategory;
                HideRoof.started += instance.OnHideRoof;
                HideRoof.performed += instance.OnHideRoof;
                HideRoof.canceled += instance.OnHideRoof;
            }
            // PORTED_RVA: 0x4a913cc
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBuildingActions instance)
            {
                SwitchCategory.started -= instance.OnSwitchCategory;
                SwitchCategory.performed -= instance.OnSwitchCategory;
                SwitchCategory.canceled -= instance.OnSwitchCategory;
                HideRoof.started -= instance.OnHideRoof;
                HideRoof.performed -= instance.OnHideRoof;
                HideRoof.canceled -= instance.OnHideRoof;
            }
            // PORTED_RVA: 0x4a9178c
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBuildingActions instance)
            {
                if (m_Wrapper.m_BuildingActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a91808
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBuildingActions instance)
            {
                foreach (var item in m_Wrapper.m_BuildingActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_BuildingActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public struct GeneralActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a91994
            public global::UnityEngine.InputSystem.InputAction Move => m_Wrapper.m_General_Move;
            // PORTED_RVA: 0x4a919ac
            public global::UnityEngine.InputSystem.InputAction Settings => m_Wrapper.m_General_Settings;
            // PORTED_RVA: 0x4a919c4
            public global::UnityEngine.InputSystem.InputAction Social => m_Wrapper.m_General_Social;
            // PORTED_RVA: 0x4a919dc
            public global::UnityEngine.InputSystem.InputAction Store => m_Wrapper.m_General_Store;
            // PORTED_RVA: 0x4a919f4
            public global::UnityEngine.InputSystem.InputAction Craft => m_Wrapper.m_General_Craft;
            // PORTED_RVA: 0x4a91a0c
            public global::UnityEngine.InputSystem.InputAction Inventory => m_Wrapper.m_General_Inventory;
            // PORTED_RVA: 0x4a91a24
            public global::UnityEngine.InputSystem.InputAction Quests => m_Wrapper.m_General_Quests;
            // PORTED_RVA: 0x4a91a3c
            public global::UnityEngine.InputSystem.InputAction Chat => m_Wrapper.m_General_Chat;
            // PORTED_RVA: 0x4a91a54
            public global::UnityEngine.InputSystem.InputAction Season => m_Wrapper.m_General_Season;
            // PORTED_RVA: 0x4a91a6c
            public global::UnityEngine.InputSystem.InputAction OpenMenu => m_Wrapper.m_General_OpenMenu;
            // PORTED_RVA: 0x4a91a84
            public global::UnityEngine.InputSystem.InputAction ToggleCursor => m_Wrapper.m_General_ToggleCursor;
            // PORTED_RVA: 0x4a91a9c
            public global::UnityEngine.InputSystem.InputAction TrophyRoad => m_Wrapper.m_General_TrophyRoad;
            // PORTED_RVA: 0x4a91ab4
            public global::UnityEngine.InputSystem.InputAction EndGameShop => m_Wrapper.m_General_EndGameShop;
            // PORTED_RVA: 0x4a91b2c
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a9198c
            public GeneralActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a91acc
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_General; }
            // PORTED_RVA: 0x4a91ae4
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a91b08
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a91b50
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.GeneralActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a91b64
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralActions instance)
            {
                if (instance == null || m_Wrapper.m_GeneralActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_GeneralActionsCallbackInterfaces.Add(instance);
                Move.started += instance.OnMove;
                Move.performed += instance.OnMove;
                Move.canceled += instance.OnMove;
                Settings.started += instance.OnSettings;
                Settings.performed += instance.OnSettings;
                Settings.canceled += instance.OnSettings;
                Social.started += instance.OnSocial;
                Social.performed += instance.OnSocial;
                Social.canceled += instance.OnSocial;
                Store.started += instance.OnStore;
                Store.performed += instance.OnStore;
                Store.canceled += instance.OnStore;
                Craft.started += instance.OnCraft;
                Craft.performed += instance.OnCraft;
                Craft.canceled += instance.OnCraft;
                Inventory.started += instance.OnInventory;
                Inventory.performed += instance.OnInventory;
                Inventory.canceled += instance.OnInventory;
                Quests.started += instance.OnQuests;
                Quests.performed += instance.OnQuests;
                Quests.canceled += instance.OnQuests;
                Chat.started += instance.OnChat;
                Chat.performed += instance.OnChat;
                Chat.canceled += instance.OnChat;
                Season.started += instance.OnSeason;
                Season.performed += instance.OnSeason;
                Season.canceled += instance.OnSeason;
                OpenMenu.started += instance.OnOpenMenu;
                OpenMenu.performed += instance.OnOpenMenu;
                OpenMenu.canceled += instance.OnOpenMenu;
                ToggleCursor.started += instance.OnToggleCursor;
                ToggleCursor.performed += instance.OnToggleCursor;
                ToggleCursor.canceled += instance.OnToggleCursor;
                TrophyRoad.started += instance.OnTrophyRoad;
                TrophyRoad.performed += instance.OnTrophyRoad;
                TrophyRoad.canceled += instance.OnTrophyRoad;
                EndGameShop.started += instance.OnEndGameShop;
                EndGameShop.performed += instance.OnEndGameShop;
                EndGameShop.canceled += instance.OnEndGameShop;
            }
            // PORTED_RVA: 0x4a9327c
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralActions instance)
            {
                Move.started -= instance.OnMove;
                Move.performed -= instance.OnMove;
                Move.canceled -= instance.OnMove;
                Settings.started -= instance.OnSettings;
                Settings.performed -= instance.OnSettings;
                Settings.canceled -= instance.OnSettings;
                Social.started -= instance.OnSocial;
                Social.performed -= instance.OnSocial;
                Social.canceled -= instance.OnSocial;
                Store.started -= instance.OnStore;
                Store.performed -= instance.OnStore;
                Store.canceled -= instance.OnStore;
                Craft.started -= instance.OnCraft;
                Craft.performed -= instance.OnCraft;
                Craft.canceled -= instance.OnCraft;
                Inventory.started -= instance.OnInventory;
                Inventory.performed -= instance.OnInventory;
                Inventory.canceled -= instance.OnInventory;
                Quests.started -= instance.OnQuests;
                Quests.performed -= instance.OnQuests;
                Quests.canceled -= instance.OnQuests;
                Chat.started -= instance.OnChat;
                Chat.performed -= instance.OnChat;
                Chat.canceled -= instance.OnChat;
                Season.started -= instance.OnSeason;
                Season.performed -= instance.OnSeason;
                Season.canceled -= instance.OnSeason;
                OpenMenu.started -= instance.OnOpenMenu;
                OpenMenu.performed -= instance.OnOpenMenu;
                OpenMenu.canceled -= instance.OnOpenMenu;
                ToggleCursor.started -= instance.OnToggleCursor;
                ToggleCursor.performed -= instance.OnToggleCursor;
                ToggleCursor.canceled -= instance.OnToggleCursor;
                TrophyRoad.started -= instance.OnTrophyRoad;
                TrophyRoad.performed -= instance.OnTrophyRoad;
                TrophyRoad.canceled -= instance.OnTrophyRoad;
                EndGameShop.started -= instance.OnEndGameShop;
                EndGameShop.performed -= instance.OnEndGameShop;
                EndGameShop.canceled -= instance.OnEndGameShop;
            }
            // PORTED_RVA: 0x4a948cc
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralActions instance)
            {
                if (m_Wrapper.m_GeneralActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a94948
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralActions instance)
            {
                foreach (var item in m_Wrapper.m_GeneralActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_GeneralActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public struct GeneralUIActions
        {
            private global::Assets.Core.Game.Battle.InputModule.PlayerInputControls m_Wrapper;
            // PORTED_RVA: 0x4a94ad4
            public global::UnityEngine.InputSystem.InputAction Back => m_Wrapper.m_GeneralUI_Back;
            // PORTED_RVA: 0x4a94aec
            public global::UnityEngine.InputSystem.InputAction Submit => m_Wrapper.m_GeneralUI_Submit;
            // PORTED_RVA: 0x4a94b04
            public global::UnityEngine.InputSystem.InputAction Cancel => m_Wrapper.m_GeneralUI_Cancel;
            // PORTED_RVA: 0x4a94b1c
            public global::UnityEngine.InputSystem.InputAction Tabulate => m_Wrapper.m_GeneralUI_Tabulate;
            // PORTED_RVA: 0x4a94b34
            public global::UnityEngine.InputSystem.InputAction Up => m_Wrapper.m_GeneralUI_Up;
            // PORTED_RVA: 0x4a94b4c
            public global::UnityEngine.InputSystem.InputAction Down => m_Wrapper.m_GeneralUI_Down;
            // PORTED_RVA: 0x4a94b64
            public global::UnityEngine.InputSystem.InputAction Left => m_Wrapper.m_GeneralUI_Left;
            // PORTED_RVA: 0x4a94b7c
            public global::UnityEngine.InputSystem.InputAction Right => m_Wrapper.m_GeneralUI_Right;
            // PORTED_RVA: 0x4a94b94
            public global::UnityEngine.InputSystem.InputAction CursorMove => m_Wrapper.m_GeneralUI_CursorMove;
            // PORTED_RVA: 0x4a94bac
            public global::UnityEngine.InputSystem.InputAction CursorScroll => m_Wrapper.m_GeneralUI_CursorScroll;
            // PORTED_RVA: 0x4a94bc4
            public global::UnityEngine.InputSystem.InputAction PointerClick => m_Wrapper.m_GeneralUI_PointerClick;
            // PORTED_RVA: 0x4a94bdc
            public global::UnityEngine.InputSystem.InputAction ToggleCursor => m_Wrapper.m_GeneralUI_ToggleCursor;
            // PORTED_RVA: 0x4a94c54
            public bool enabled => Get().enabled;
            // PORTED_RVA: 0x4a94acc
            public GeneralUIActions(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls wrapper) { m_Wrapper = wrapper; }
            // PORTED_RVA: 0x4a94bf4
            public global::UnityEngine.InputSystem.InputActionMap Get() { return m_Wrapper.m_GeneralUI; }
            // PORTED_RVA: 0x4a94c0c
            public void Enable() { Get().Enable(); }
            // PORTED_RVA: 0x4a94c30
            public void Disable() { Get().Disable(); }
            // PORTED_RVA: 0x4a94c78
            public static implicit operator global::UnityEngine.InputSystem.InputActionMap(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.GeneralUIActions set) { return set.Get(); }
            // PORTED_RVA: 0x4a94c8c
            public void AddCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralUIActions instance)
            {
                if (instance == null || m_Wrapper.m_GeneralUIActionsCallbackInterfaces.Contains(instance)) return;
                m_Wrapper.m_GeneralUIActionsCallbackInterfaces.Add(instance);
                Back.started += instance.OnBack;
                Back.performed += instance.OnBack;
                Back.canceled += instance.OnBack;
                Submit.started += instance.OnSubmit;
                Submit.performed += instance.OnSubmit;
                Submit.canceled += instance.OnSubmit;
                Cancel.started += instance.OnCancel;
                Cancel.performed += instance.OnCancel;
                Cancel.canceled += instance.OnCancel;
                Tabulate.started += instance.OnTabulate;
                Tabulate.performed += instance.OnTabulate;
                Tabulate.canceled += instance.OnTabulate;
                Up.started += instance.OnUp;
                Up.performed += instance.OnUp;
                Up.canceled += instance.OnUp;
                Down.started += instance.OnDown;
                Down.performed += instance.OnDown;
                Down.canceled += instance.OnDown;
                Left.started += instance.OnLeft;
                Left.performed += instance.OnLeft;
                Left.canceled += instance.OnLeft;
                Right.started += instance.OnRight;
                Right.performed += instance.OnRight;
                Right.canceled += instance.OnRight;
                CursorMove.started += instance.OnCursorMove;
                CursorMove.performed += instance.OnCursorMove;
                CursorMove.canceled += instance.OnCursorMove;
                CursorScroll.started += instance.OnCursorScroll;
                CursorScroll.performed += instance.OnCursorScroll;
                CursorScroll.canceled += instance.OnCursorScroll;
                PointerClick.started += instance.OnPointerClick;
                PointerClick.performed += instance.OnPointerClick;
                PointerClick.canceled += instance.OnPointerClick;
                ToggleCursor.started += instance.OnToggleCursor;
                ToggleCursor.performed += instance.OnToggleCursor;
                ToggleCursor.canceled += instance.OnToggleCursor;
            }
            // PORTED_RVA: 0x4a961f4
            private void UnregisterCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralUIActions instance)
            {
                Back.started -= instance.OnBack;
                Back.performed -= instance.OnBack;
                Back.canceled -= instance.OnBack;
                Submit.started -= instance.OnSubmit;
                Submit.performed -= instance.OnSubmit;
                Submit.canceled -= instance.OnSubmit;
                Cancel.started -= instance.OnCancel;
                Cancel.performed -= instance.OnCancel;
                Cancel.canceled -= instance.OnCancel;
                Tabulate.started -= instance.OnTabulate;
                Tabulate.performed -= instance.OnTabulate;
                Tabulate.canceled -= instance.OnTabulate;
                Up.started -= instance.OnUp;
                Up.performed -= instance.OnUp;
                Up.canceled -= instance.OnUp;
                Down.started -= instance.OnDown;
                Down.performed -= instance.OnDown;
                Down.canceled -= instance.OnDown;
                Left.started -= instance.OnLeft;
                Left.performed -= instance.OnLeft;
                Left.canceled -= instance.OnLeft;
                Right.started -= instance.OnRight;
                Right.performed -= instance.OnRight;
                Right.canceled -= instance.OnRight;
                CursorMove.started -= instance.OnCursorMove;
                CursorMove.performed -= instance.OnCursorMove;
                CursorMove.canceled -= instance.OnCursorMove;
                CursorScroll.started -= instance.OnCursorScroll;
                CursorScroll.performed -= instance.OnCursorScroll;
                CursorScroll.canceled -= instance.OnCursorScroll;
                PointerClick.started -= instance.OnPointerClick;
                PointerClick.performed -= instance.OnPointerClick;
                PointerClick.canceled -= instance.OnPointerClick;
                ToggleCursor.started -= instance.OnToggleCursor;
                ToggleCursor.performed -= instance.OnToggleCursor;
                ToggleCursor.canceled -= instance.OnToggleCursor;
            }
            // PORTED_RVA: 0x4a97694
            public void RemoveCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralUIActions instance)
            {
                if (m_Wrapper.m_GeneralUIActionsCallbackInterfaces.Remove(instance))
                    UnregisterCallbacks(instance);
            }
            // PORTED_RVA: 0x4a97710
            public void SetCallbacks(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralUIActions instance)
            {
                foreach (var item in m_Wrapper.m_GeneralUIActionsCallbackInterfaces)
                    UnregisterCallbacks(item);
                m_Wrapper.m_GeneralUIActionsCallbackInterfaces.Clear();
                AddCallbacks(instance);
            }
        }

        public interface IBattleActions
        {
            void OnInteract(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnAttack(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnWeaponPerk(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuickSlot1(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuickSlot2(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSwitchTarget(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnPerk(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnMovementPerk(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnBuilding(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnLevelUpPerkChoice(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSyncSpell1(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSyncSpell2(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSyncSpell3(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnAim(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        public interface ITransportActions
        {
            void OnSpeedLimit(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnBreak(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSteerRight(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSteerLeft(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnGas(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnLeave(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        public interface IGlobalMapActions
        {
            void OnEnterLocation(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnCenterOnPlayer(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest1(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest2(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest3(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest4(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest5(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest6(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest7(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest8(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest9(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuest10(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSwitchCharacter(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnZoom(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnPan(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        public interface IInventoryActions
        {
            void OnSplit(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnDelete(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnUse(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnTakeAll(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnPutAll(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnMerge(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnBackpackMerge(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        public interface IBuildingActions
        {
            void OnSwitchCategory(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnHideRoof(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        public interface IGeneralActions
        {
            void OnMove(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSettings(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSocial(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnStore(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnCraft(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnInventory(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnQuests(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnChat(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSeason(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnOpenMenu(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnToggleCursor(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnTrophyRoad(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnEndGameShop(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        public interface IGeneralUIActions
        {
            void OnBack(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnSubmit(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnCancel(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnTabulate(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnUp(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnDown(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnLeft(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnRight(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnCursorMove(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnCursorScroll(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnPointerClick(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
            void OnToggleCursor(global::UnityEngine.InputSystem.InputAction.CallbackContext context);
        }

        private readonly global::UnityEngine.InputSystem.InputActionMap m_Battle;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBattleActions> m_BattleActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBattleActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_Interact;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_Attack;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_WeaponPerk;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_QuickSlot1;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_QuickSlot2;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_SwitchTarget;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_Perk;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_MovementPerk;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_Building;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_LevelUpPerkChoice;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_SyncSpell1;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_SyncSpell2;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_SyncSpell3;
        private readonly global::UnityEngine.InputSystem.InputAction m_Battle_Aim;
        private readonly global::UnityEngine.InputSystem.InputActionMap m_Transport;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.ITransportActions> m_TransportActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.ITransportActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_Transport_SpeedLimit;
        private readonly global::UnityEngine.InputSystem.InputAction m_Transport_Break;
        private readonly global::UnityEngine.InputSystem.InputAction m_Transport_SteerRight;
        private readonly global::UnityEngine.InputSystem.InputAction m_Transport_SteerLeft;
        private readonly global::UnityEngine.InputSystem.InputAction m_Transport_Gas;
        private readonly global::UnityEngine.InputSystem.InputAction m_Transport_Leave;
        private readonly global::UnityEngine.InputSystem.InputActionMap m_GlobalMap;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGlobalMapActions> m_GlobalMapActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGlobalMapActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_EnterLocation;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_CenterOnPlayer;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest1;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest2;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest3;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest4;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest5;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest6;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest7;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest8;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest9;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Quest10;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_SwitchCharacter;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Zoom;
        private readonly global::UnityEngine.InputSystem.InputAction m_GlobalMap_Pan;
        private readonly global::UnityEngine.InputSystem.InputActionMap m_Inventory;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IInventoryActions> m_InventoryActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IInventoryActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_Split;
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_Delete;
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_Use;
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_TakeAll;
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_PutAll;
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_Merge;
        private readonly global::UnityEngine.InputSystem.InputAction m_Inventory_BackpackMerge;
        private readonly global::UnityEngine.InputSystem.InputActionMap m_Building;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBuildingActions> m_BuildingActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IBuildingActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_Building_SwitchCategory;
        private readonly global::UnityEngine.InputSystem.InputAction m_Building_HideRoof;
        private readonly global::UnityEngine.InputSystem.InputActionMap m_General;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralActions> m_GeneralActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Move;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Settings;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Social;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Store;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Craft;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Inventory;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Quests;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Chat;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_Season;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_OpenMenu;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_ToggleCursor;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_TrophyRoad;
        private readonly global::UnityEngine.InputSystem.InputAction m_General_EndGameShop;
        private readonly global::UnityEngine.InputSystem.InputActionMap m_GeneralUI;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralUIActions> m_GeneralUIActionsCallbackInterfaces = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.IGeneralUIActions>();
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Back;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Submit;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Cancel;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Tabulate;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Up;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Down;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Left;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_Right;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_CursorMove;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_CursorScroll;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_PointerClick;
        private readonly global::UnityEngine.InputSystem.InputAction m_GeneralUI_ToggleCursor;
        private int m_DefaultSchemeIndex = -1;

        // PORTED_RVA: 0x4a868a0
        public global::UnityEngine.InputSystem.InputActionAsset asset { get; }
        // PORTED_RVA: 0x4a868b0
        // PORTED_RVA: 0x4a868d0
        public global::System.Nullable<global::UnityEngine.InputSystem.InputBinding> bindingMask
        {
            get => asset.bindingMask;
            set => asset.bindingMask = value;
        }
        // PORTED_RVA: 0x4a8690c
        // PORTED_RVA: 0x4a8694c
        public global::System.Nullable<global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputDevice>> devices
        {
            get => asset.devices;
            set => asset.devices = value;
        }
        // PORTED_RVA: 0x4a86988
        public global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputControlScheme> controlSchemes => asset.controlSchemes;
        // PORTED_RVA: 0x4a86a18
        public global::System.Collections.Generic.IEnumerable<global::UnityEngine.InputSystem.InputBinding> bindings => asset.bindings;
        // PORTED_RVA: 0x4a86a98
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.BattleActions Battle => new BattleActions(this);
        // PORTED_RVA: 0x4a86ab4
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.TransportActions Transport => new TransportActions(this);
        // PORTED_RVA: 0x4a86ad0
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.GlobalMapActions GlobalMap => new GlobalMapActions(this);
        // PORTED_RVA: 0x4a86aec
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.InventoryActions Inventory => new InventoryActions(this);
        // PORTED_RVA: 0x4a86b08
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.BuildingActions Building => new BuildingActions(this);
        // PORTED_RVA: 0x4a86b24
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.GeneralActions General => new GeneralActions(this);
        // PORTED_RVA: 0x4a86b40
        public global::Assets.Core.Game.Battle.InputModule.PlayerInputControls.GeneralUIActions GeneralUI => new GeneralUIActions(this);
        // PORTED_RVA: 0x4a86b5c
        public global::UnityEngine.InputSystem.InputControlScheme DefaultScheme
        {
            get
            {
                if (m_DefaultSchemeIndex == -1) m_DefaultSchemeIndex = asset.FindControlSchemeIndex("Default");
                return asset.controlSchemes[m_DefaultSchemeIndex];
            }
        }

        // PORTED_RVA: 0x4a84154
        public PlayerInputControls()
        {
            asset = global::UnityEngine.InputSystem.InputActionAsset.FromJson(@"{
    ""version"": 1,
    ""name"": ""PlayerInputControls"",
    ""maps"": [
        {
            ""name"": ""Battle"",
            ""id"": ""d52d95a4-8d7f-41d9-90da-6a64e00c6bd3"",
            ""actions"": [
                {
                    ""name"": ""Interact"",
                    ""type"": ""Button"",
                    ""id"": ""d2d1b119-6651-41cf-94b5-e3c4edb7688b"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Attack"",
                    ""type"": ""Button"",
                    ""id"": ""88eaab92-2155-41e9-a02d-c2ad59a1236d"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""WeaponPerk"",
                    ""type"": ""Button"",
                    ""id"": ""dbc259d7-c19c-4117-9d84-fced15a6f88a"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""QuickSlot1"",
                    ""type"": ""Button"",
                    ""id"": ""2dbd9d61-f138-4357-b198-012b197bac96"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""QuickSlot2"",
                    ""type"": ""Button"",
                    ""id"": ""ac2ba05f-0251-4fa1-ad07-2455fd27f036"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SwitchTarget"",
                    ""type"": ""Button"",
                    ""id"": ""c6c45323-5b94-4180-95ad-01de38872982"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Perk"",
                    ""type"": ""Button"",
                    ""id"": ""b80a0834-e47c-4a71-a831-4a95291b5d99"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""MovementPerk"",
                    ""type"": ""Button"",
                    ""id"": ""8c2d643e-1808-441e-a7e5-f22e8dd704b7"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Building"",
                    ""type"": ""Button"",
                    ""id"": ""598d2ce5-0198-40ed-9882-54c9aa2cccf3"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""LevelUpPerkChoice"",
                    ""type"": ""Button"",
                    ""id"": ""f98da696-a372-41a3-8b0d-2bf85251abd4"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SyncSpell1"",
                    ""type"": ""Button"",
                    ""id"": ""d627fde1-ab0c-455a-959e-6c329f5ecb61"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SyncSpell2"",
                    ""type"": ""Button"",
                    ""id"": ""16d8ddc1-42c4-4ced-af29-525b6fae1e52"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SyncSpell3"",
                    ""type"": ""Button"",
                    ""id"": ""04dddaec-7b13-4edb-b660-0df5d8b7e68c"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Aim"",
                    ""type"": ""Value"",
                    ""id"": ""2b856a52-d0c2-4191-be3a-209adb68cd42"",
                    ""expectedControlType"": ""Vector2"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": true,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""8aba727c-225a-41a2-8f32-deabc808486e"",
                    ""path"": ""<Keyboard>/space"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Attack"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""2d046411-8371-4be3-a1b5-184af7ecadf6"",
                    ""path"": ""<Keyboard>/2"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""MovementPerk"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""9e478866-6bb5-4845-a84c-e09d3d9e62c5"",
                    ""path"": ""<Keyboard>/3"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SyncSpell1"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""bfaf81d4-789b-4104-be8d-246a923a74bd"",
                    ""path"": ""<Keyboard>/4"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SyncSpell2"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""d207a885-c68e-4446-bd8a-f51ec769fa99"",
                    ""path"": ""<Keyboard>/5"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SyncSpell3"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""864d856a-3f66-4113-99e1-1fa61ce3e6f8"",
                    ""path"": ""<Keyboard>/e"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Interact"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""cd374703-c780-4bac-89c9-981145163a71"",
                    ""path"": ""<Keyboard>/leftShift"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""WeaponPerk"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""1018e50e-9e21-4d20-8109-2bffdff6b236"",
                    ""path"": ""<Keyboard>/f"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""QuickSlot2"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""04c8a4c5-adb5-48b6-b7d9-745b6b1a9ebb"",
                    ""path"": ""<Keyboard>/tab"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SwitchTarget"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""e81217d0-568c-4810-ba0a-4bf9ef156eee"",
                    ""path"": ""<Keyboard>/1"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Perk"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""6737d418-46c3-4de6-a4d8-94b80e1efc20"",
                    ""path"": ""<Keyboard>/b"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Building"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""52a7237c-289b-4ed7-b94e-fe113e029b90"",
                    ""path"": ""<Keyboard>/l"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""LevelUpPerkChoice"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""8b9f9421-f22e-45f0-b817-92b7d2e81572"",
                    ""path"": ""<Keyboard>/r"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""QuickSlot1"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""711e7b2b-0249-4d1c-b8ec-8ec8c9d5b4af"",
                    ""path"": ""<Gamepad>/rightTrigger"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Attack"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""5fbbabd7-c5f8-4bd7-9345-e75bee1d2e5d"",
                    ""path"": ""<Gamepad>/buttonSouth"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Interact"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""6414820d-569b-4694-a4f7-3a2a720fb688"",
                    ""path"": ""<Gamepad>/rightShoulder"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""QuickSlot1"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""b340aa8e-b48e-4b2b-8d1f-3b57ceb77418"",
                    ""path"": ""<Gamepad>/leftShoulder"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""QuickSlot2"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""9df31cd6-6652-4cea-870c-98f2f27f241d"",
                    ""path"": ""<Gamepad>/buttonEast"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""MovementPerk"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""7e47e5be-778e-48bb-b22a-1c1605ddf9b4"",
                    ""path"": ""<Gamepad>/leftTrigger"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""WeaponPerk"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""51809821-521e-4f40-98c2-b893736b5432"",
                    ""path"": ""<Gamepad>/leftStickPress"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SwitchTarget"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""f1e64657-ef9c-4a4c-881b-4478836d8794"",
                    ""path"": ""<Gamepad>/rightStickPress"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Perk"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""0f8ed9c1-cf59-4f6a-b8a3-9d90eff4a9da"",
                    ""path"": ""<Gamepad>/rightStick"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Aim"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""d491fa67-5404-4e8a-872a-f7e0ee2fffd1"",
                    ""path"": ""<Gamepad>/dpad/left"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SyncSpell1"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""000df029-4741-4178-949e-7c4880e6141b"",
                    ""path"": ""<Gamepad>/dpad/down"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SyncSpell2"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""233b0ed3-4ba4-4c91-9394-48ef2e1e4252"",
                    ""path"": ""<Gamepad>/dpad/right"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SyncSpell3"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""Transport"",
            ""id"": ""6ae94484-b457-411c-9882-a7c2bc4e044f"",
            ""actions"": [
                {
                    ""name"": ""SpeedLimit"",
                    ""type"": ""Button"",
                    ""id"": ""2526ffe4-5e45-4fb0-b844-234efd3ae05b"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Break"",
                    ""type"": ""Button"",
                    ""id"": ""44be77ce-8e5b-414b-8187-e1230144d13c"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SteerRight"",
                    ""type"": ""Button"",
                    ""id"": ""898268e6-caf8-4de9-bba9-d5a9c284a6c5"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SteerLeft"",
                    ""type"": ""Button"",
                    ""id"": ""d3cad644-2b8f-4bdd-a45f-22354a34d918"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Gas"",
                    ""type"": ""Button"",
                    ""id"": ""9293a3ad-f163-4050-b9de-5baac45d2be3"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Leave"",
                    ""type"": ""Button"",
                    ""id"": ""df04b752-603b-44c1-a0d9-692d5c92a8cf"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""b2acc4ae-11ec-4168-ba1a-f6fce879855e"",
                    ""path"": ""<Keyboard>/w"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Gas"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""244f37e6-1387-45b7-9a27-94bd1c17e1b4"",
                    ""path"": ""<Keyboard>/a"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SteerLeft"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""64a80b8f-6b21-46fd-bb9a-b7c920228b33"",
                    ""path"": ""<Keyboard>/d"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SteerRight"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""754168f7-763b-49c9-9d06-7b8387339b7c"",
                    ""path"": ""<Keyboard>/s"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Break"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""68ab2a0f-eaf2-45b8-9b5a-4c76419b4ee9"",
                    ""path"": ""<Keyboard>/ctrl"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SpeedLimit"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""8d8a8b8e-dd29-4d43-accd-92a706c26cb8"",
                    ""path"": ""<Keyboard>/e"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Leave"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""8c3688a8-4133-4fea-9d6a-e119bc5b44ee"",
                    ""path"": ""<Gamepad>/rightTrigger"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Gas"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""884d7f7b-c66b-4d01-9a1b-89a4f1b47fcb"",
                    ""path"": ""<Gamepad>/leftTrigger"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Break"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""c6f7e4ab-930b-4f1e-b4fe-8a9b69927403"",
                    ""path"": ""<Gamepad>/leftStick/left"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SteerLeft"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""1e964c8a-13ff-45d4-b690-97591cb24120"",
                    ""path"": ""<Gamepad>/leftStick/right"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SteerRight"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""c3b3bd43-a126-4cf9-bae8-fa28032269b3"",
                    ""path"": ""<Gamepad>/buttonEast"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Leave"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""62d6f27f-6478-4372-9800-8c792eef229a"",
                    ""path"": ""<Gamepad>/leftStickPress"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""SpeedLimit"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""GlobalMap"",
            ""id"": ""534d627e-9f03-4a3d-aee4-a10b0f240c12"",
            ""actions"": [
                {
                    ""name"": ""EnterLocation"",
                    ""type"": ""Button"",
                    ""id"": ""911afb35-02d8-4303-9339-233878a69f5b"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""CenterOnPlayer"",
                    ""type"": ""Button"",
                    ""id"": ""d49fc97c-78d9-49e3-afc6-93b234aff203"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest1"",
                    ""type"": ""Button"",
                    ""id"": ""ef515360-cad0-421f-b9e0-10d6f6ddc6da"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest2"",
                    ""type"": ""Button"",
                    ""id"": ""fbe59855-7563-4f48-83d8-328c07dae559"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest3"",
                    ""type"": ""Button"",
                    ""id"": ""ea1c0fa0-b054-4dd2-9968-a515d2b6b959"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest4"",
                    ""type"": ""Button"",
                    ""id"": ""999f57f2-cad6-43fd-b9f2-a9f0ac028d58"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest5"",
                    ""type"": ""Button"",
                    ""id"": ""2a2b7139-04b7-48e2-af79-264a54874db9"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest6"",
                    ""type"": ""Button"",
                    ""id"": ""2a4813e0-a792-457c-9a17-1159337a2e1e"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest7"",
                    ""type"": ""Button"",
                    ""id"": ""cf8e0787-82e2-4317-8d13-7e09e4bd71c6"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest8"",
                    ""type"": ""Button"",
                    ""id"": ""58cdbdda-eb85-42e0-844d-40c71ecccd4a"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest9"",
                    ""type"": ""Button"",
                    ""id"": ""c117f150-6123-4008-b56f-cb4ac96eae09"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quest10"",
                    ""type"": ""Button"",
                    ""id"": ""8bc64f4a-6d50-44f8-b318-9ae2a0e4afad"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""SwitchCharacter"",
                    ""type"": ""Button"",
                    ""id"": ""0a3c9a99-1746-4cbc-87c1-c007fbe61be4"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Zoom"",
                    ""type"": ""Value"",
                    ""id"": ""be695fd8-77b9-4094-9fea-087aabda3b9a"",
                    ""expectedControlType"": ""Analog"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": true,
                    ""priority"": 0
                },
                {
                    ""name"": ""Pan"",
                    ""type"": ""Value"",
                    ""id"": ""bb90fbfc-f3e3-4a56-84fc-394e2dc50dc7"",
                    ""expectedControlType"": ""Vector2"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": true,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""fc1df524-e9cd-4a42-91a1-677853af4a9e"",
                    ""path"": ""<Keyboard>/e"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""EnterLocation"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""2c74cdee-8527-405a-8fa2-a8d353ed576b"",
                    ""path"": ""<Keyboard>/space"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""CenterOnPlayer"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""11947572-2ad4-4b4d-8b7e-61262399c08a"",
                    ""path"": ""<Keyboard>/1"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest1"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""b78785c9-4e7f-48d0-b397-04efb136b9a7"",
                    ""path"": ""<Keyboard>/2"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest2"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""f275b6a7-3e6f-4625-bf5c-3c1e73c43851"",
                    ""path"": ""<Keyboard>/3"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest3"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""77a9baaf-91af-46b2-bf75-82990223bf69"",
                    ""path"": ""<Keyboard>/4"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest4"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""898ac747-8110-4658-8549-f1eb71933561"",
                    ""path"": ""<Keyboard>/5"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest5"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""0a198625-f047-4d27-9f07-d6c8ba223729"",
                    ""path"": ""<Keyboard>/6"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest6"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""59ce13ef-6471-438c-9928-6ff4843a23f8"",
                    ""path"": ""<Keyboard>/7"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest7"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""cf77b98b-51f3-41c8-9ed2-6cf5d2fe0cc6"",
                    ""path"": ""<Keyboard>/8"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest8"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""beb0c070-4870-470b-ba63-a97fbcb4fbfe"",
                    ""path"": ""<Keyboard>/9"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest9"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""f0b5c580-3563-4693-b1b7-3d3ac2306764"",
                    ""path"": ""<Keyboard>/tab"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SwitchCharacter"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""c0568f77-eae1-4a88-a41e-c8f8ca54507e"",
                    ""path"": ""<Keyboard>/0"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quest10"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""683b2f9a-9eec-46ea-9608-860cffbc98a8"",
                    ""path"": ""<Mouse>/scroll/y"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Zoom"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": ""1DAxis"",
                    ""id"": ""57e9083d-3f8e-4613-8f5a-262c2ba57e54"",
                    ""path"": ""1DAxis"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": """",
                    ""action"": ""Zoom"",
                    ""isComposite"": true,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": ""Positive"",
                    ""id"": ""e7cb3f65-88af-485b-943a-cf158843db4e"",
                    ""path"": ""<Gamepad>/leftTrigger"",
                    ""interactions"": """",
                    ""processors"": ""axisDeadzone(min=0.1,max=1)"",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Zoom"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""Negative"",
                    ""id"": ""63190b65-6fb2-49e6-882a-8a1d2cddf957"",
                    ""path"": ""<Gamepad>/rightTrigger"",
                    ""interactions"": """",
                    ""processors"": ""axisDeadzone(min=0.1,max=1)"",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Zoom"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": """",
                    ""id"": ""b1a5d339-c4bc-4a02-b44d-3febd1cd8384"",
                    ""path"": ""<Gamepad>/rightStick"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Pan"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""Inventory"",
            ""id"": ""e93e6775-4aa5-4cbd-8a6c-eab8fb654df6"",
            ""actions"": [
                {
                    ""name"": ""Split"",
                    ""type"": ""Button"",
                    ""id"": ""00fb7680-9e81-40de-8db8-1b3755abf187"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Delete"",
                    ""type"": ""Button"",
                    ""id"": ""3d252e21-494e-4723-8987-7525b83d07e8"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Use"",
                    ""type"": ""Button"",
                    ""id"": ""d75fa3dc-dd05-4b51-8dbb-3f35897fc967"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""TakeAll"",
                    ""type"": ""Button"",
                    ""id"": ""52136957-0259-4ef3-8a6c-33f2baff9b98"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""PutAll"",
                    ""type"": ""Button"",
                    ""id"": ""fb3c2fd6-b252-45b6-938f-813dfa5258b4"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Merge"",
                    ""type"": ""Button"",
                    ""id"": ""12880c94-3b02-4006-8e8a-9a89cf958e85"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""BackpackMerge"",
                    ""type"": ""Button"",
                    ""id"": ""c05c770b-aff8-4185-975a-af7ddf220eda"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""d71c8a68-55be-4f92-a2a5-6380e0449f6f"",
                    ""path"": ""<Keyboard>/s"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Split"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""c9504662-330a-4aae-aafb-5384393c3beb"",
                    ""path"": ""<Keyboard>/delete"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Delete"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""4b8f3ac4-967c-4b2e-96b7-c68ab648ef5c"",
                    ""path"": ""<Keyboard>/e"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Use"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""48044382-a22d-4e58-85b0-af8fe93086bf"",
                    ""path"": ""<Keyboard>/t"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""TakeAll"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""d488e199-7c7b-4a44-b27f-7a489914076d"",
                    ""path"": ""<Keyboard>/p"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""PutAll"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""170ac2d2-7203-4a04-99da-03502a4b2fb6"",
                    ""path"": ""<Keyboard>/m"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Merge"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""989d1e94-8a94-4d9a-af58-b8bd2b3686c4"",
                    ""path"": ""<Keyboard>/n"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""BackpackMerge"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""Building"",
            ""id"": ""b4ceed9d-41a4-446d-9828-2b999b516add"",
            ""actions"": [
                {
                    ""name"": ""SwitchCategory"",
                    ""type"": ""Button"",
                    ""id"": ""e67058f2-ed6e-4b80-8436-bfcb0cec515f"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""HideRoof"",
                    ""type"": ""Button"",
                    ""id"": ""9e0a0b01-1ab9-4acc-bcc5-df211a84a5cc"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""7c57a84e-5a4a-4767-a5d3-f746741f9b22"",
                    ""path"": ""<Keyboard>/tab"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""SwitchCategory"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""133f06da-1e5b-47a1-914f-af3c7f499f1a"",
                    ""path"": ""<Keyboard>/leftAlt"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""HideRoof"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""General"",
            ""id"": ""b68012f5-8d34-46f3-b745-0f1225102775"",
            ""actions"": [
                {
                    ""name"": ""Move"",
                    ""type"": ""Value"",
                    ""id"": ""71c923c8-8415-4fff-8d3a-1fba209a17d5"",
                    ""expectedControlType"": ""Vector2"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": true,
                    ""priority"": 0
                },
                {
                    ""name"": ""Settings"",
                    ""type"": ""Button"",
                    ""id"": ""a98ec680-e0a9-47c1-98e6-7a99bb5977aa"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Social"",
                    ""type"": ""Button"",
                    ""id"": ""75da4e10-92a7-4476-9cf6-c80b215c76b9"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Store"",
                    ""type"": ""Button"",
                    ""id"": ""38f780cc-5e15-47e3-b4d5-8f6a85768b2f"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Craft"",
                    ""type"": ""Button"",
                    ""id"": ""ff3f4fe4-74bd-480c-a7a6-63886cf964ea"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Inventory"",
                    ""type"": ""Button"",
                    ""id"": ""c44178c8-3756-49fe-b37c-9fd2e186a974"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Quests"",
                    ""type"": ""Button"",
                    ""id"": ""6bfb33cb-31fa-4099-8798-72d2f674366a"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Chat"",
                    ""type"": ""Button"",
                    ""id"": ""b121fce4-df93-4d80-91fd-291d721fbbb3"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Season"",
                    ""type"": ""Button"",
                    ""id"": ""86a49525-28d6-481e-bc26-69aa45ef4b90"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""OpenMenu"",
                    ""type"": ""Button"",
                    ""id"": ""5d504d66-1880-4411-a5bb-3ea941be3a17"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""ToggleCursor"",
                    ""type"": ""Button"",
                    ""id"": ""80351cf2-a7f7-477d-ac89-f9164198a090"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""TrophyRoad"",
                    ""type"": ""Button"",
                    ""id"": ""5e7a58ef-b542-4d3b-b54c-d97405aee8bb"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""EndGameShop"",
                    ""type"": ""Button"",
                    ""id"": ""7ba4d5e3-c23e-4374-9c12-62d47b28ec1a"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""75175bb3-ac1c-4d30-8fa2-d8e1afc4ef19"",
                    ""path"": ""<Keyboard>/escape"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Settings"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""81fa9513-0bd1-40d4-8d7c-fca66cd43e04"",
                    ""path"": ""<Keyboard>/n"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Social"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""5898f1cf-b154-4da0-b4ea-4486cc34910c"",
                    ""path"": ""<Keyboard>/x"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Store"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""29fa133f-0803-4127-8a11-b08ba4a67252"",
                    ""path"": ""<Keyboard>/c"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Craft"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""8768b157-9db2-4a73-8385-58fbe0b4f4ac"",
                    ""path"": ""<Keyboard>/v"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Inventory"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""fcae16f4-18bd-4f36-8800-e8102f237e22"",
                    ""path"": ""<Keyboard>/q"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Quests"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""3d57287b-5a36-473c-9f14-d8778a6b4c7f"",
                    ""path"": ""<Keyboard>/backquote"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Chat"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""ba2afaf6-84fa-4bf0-8600-03e517731c84"",
                    ""path"": ""<Keyboard>/z"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Season"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": ""2D Vector"",
                    ""id"": ""8056582d-0f6c-4354-92e1-601445eebe59"",
                    ""path"": ""2DVector"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": true,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": ""up"",
                    ""id"": ""5d77d753-1711-4c87-8eb6-fe9526c49d4e"",
                    ""path"": ""<Keyboard>/w"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""up"",
                    ""id"": ""e7c8f9d9-3c95-40e3-bda0-daa1df474ba3"",
                    ""path"": ""<Keyboard>/upArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""down"",
                    ""id"": ""be5ecb00-2798-4435-930a-773600e4e158"",
                    ""path"": ""<Keyboard>/s"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""down"",
                    ""id"": ""032c2212-bca9-49e4-891b-9935d213b3d8"",
                    ""path"": ""<Keyboard>/downArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""left"",
                    ""id"": ""cd230dc6-5cf9-4946-9e08-8d30bc27f7a8"",
                    ""path"": ""<Keyboard>/a"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""left"",
                    ""id"": ""9f08ff33-e572-4b6b-94da-c344bb758aec"",
                    ""path"": ""<Keyboard>/leftArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""right"",
                    ""id"": ""14a9168d-0be6-4b0f-aa3e-b29dc8737662"",
                    ""path"": ""<Keyboard>/d"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": ""right"",
                    ""id"": ""113795a1-730f-4e5f-bdb4-10494b78ca8e"",
                    ""path"": ""<Keyboard>/rightArrow"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": true
                },
                {
                    ""name"": """",
                    ""id"": ""b2c00069-a144-4fef-924b-7cc875403cd1"",
                    ""path"": ""<Gamepad>/leftStick"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Move"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""cca79946-c8cb-4ca0-a28e-40f348a5554f"",
                    ""path"": ""<Gamepad>/buttonNorth"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Inventory"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""93582e7b-72fe-4fe1-bc1c-88b9557fb568"",
                    ""path"": ""<Gamepad>/start"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""OpenMenu"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""635ce69f-c29f-44e1-97a7-afb40877c307"",
                    ""path"": ""<Gamepad>/select"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""ToggleCursor"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""789a867b-397a-406e-912e-1414da40d74a"",
                    ""path"": ""<Gamepad>/dpad/up"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Store"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""4d88e961-1f82-4761-b7a9-8d7bce80f846"",
                    ""path"": ""<Gamepad>/dpad/right"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Season"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""a961b9d8-6a51-40a3-ae1f-1a1e6c852ba2"",
                    ""path"": ""<Gamepad>/dpad/down"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""TrophyRoad"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""94d3fcd3-ec1e-440d-88d7-f3d003987bd6"",
                    ""path"": ""<Gamepad>/dpad/left"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""EndGameShop"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""c6cd330b-5394-4b83-bac0-6446c77beb63"",
                    ""path"": ""<Gamepad>/buttonWest"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Craft"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        },
        {
            ""name"": ""GeneralUI"",
            ""id"": ""0816dd25-168a-4ffa-a2e3-b8bd09e679ef"",
            ""actions"": [
                {
                    ""name"": ""Back"",
                    ""type"": ""Button"",
                    ""id"": ""2de108aa-5f49-4bfd-ab55-196af04621b8"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Submit"",
                    ""type"": ""Button"",
                    ""id"": ""7f37dc19-18ee-4e7d-832b-13392f87c82f"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Cancel"",
                    ""type"": ""Button"",
                    ""id"": ""5088a6c2-07f7-4327-a6c2-10933106ef6a"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Tabulate"",
                    ""type"": ""Button"",
                    ""id"": ""e01bde29-0783-4b44-83f6-183539605494"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Up"",
                    ""type"": ""Button"",
                    ""id"": ""c52354cf-29aa-4c1f-8ca0-672d408b4e51"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Down"",
                    ""type"": ""Button"",
                    ""id"": ""309b4390-c9a3-4917-bea6-97bd947504c6"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Left"",
                    ""type"": ""Button"",
                    ""id"": ""37e58519-6c26-4f14-8fd9-0a08279fd045"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""Right"",
                    ""type"": ""Button"",
                    ""id"": ""0d220945-f70b-40bd-af7a-8d157b5612b7"",
                    ""expectedControlType"": ""Button"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""CursorMove"",
                    ""type"": ""Value"",
                    ""id"": ""200f778d-a254-435d-9d9c-f10942205a2c"",
                    ""expectedControlType"": ""Vector2"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": true,
                    ""priority"": 0
                },
                {
                    ""name"": ""CursorScroll"",
                    ""type"": ""Value"",
                    ""id"": ""034efc49-da73-42da-a123-0613cab066ea"",
                    ""expectedControlType"": ""Vector2"",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": true,
                    ""priority"": 0
                },
                {
                    ""name"": ""PointerClick"",
                    ""type"": ""Button"",
                    ""id"": ""436455fb-0cdf-47db-946c-481b632ff3b2"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                },
                {
                    ""name"": ""ToggleCursor"",
                    ""type"": ""Button"",
                    ""id"": ""24b4ca0d-2d00-4cdd-8d81-843ef30987b0"",
                    ""expectedControlType"": """",
                    ""processors"": """",
                    ""interactions"": """",
                    ""initialStateCheck"": false,
                    ""priority"": 0
                }
            ],
            ""bindings"": [
                {
                    ""name"": """",
                    ""id"": ""4580af1a-2df2-44a4-b07b-2f59dcb23c03"",
                    ""path"": ""<Keyboard>/enter"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Submit"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""cbeeb7c0-7bc3-4720-a5ea-2e10a780cb1c"",
                    ""path"": ""<Keyboard>/backspace"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Cancel"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""aa4d7593-3f87-43cd-af8f-f9121f4b184e"",
                    ""path"": ""<Keyboard>/tab"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Tabulate"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""96d145ee-a1f6-462f-afe9-582c99c27bbf"",
                    ""path"": ""<Keyboard>/w"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Up"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""b2d25306-4c3e-4470-9ac8-fa3108d81836"",
                    ""path"": ""<Keyboard>/s"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Down"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""56c53be8-b751-4bf9-afd9-19c0a885215f"",
                    ""path"": ""<Keyboard>/a"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Left"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""3bf93588-572c-451c-a06f-7eeb42700ed0"",
                    ""path"": ""<Keyboard>/d"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Right"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""bf011c77-84a0-46bf-83f8-99bc171276df"",
                    ""path"": ""<Keyboard>/escape"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""KeyboardMouse"",
                    ""action"": ""Back"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""5f2cd0d8-04f9-409d-b529-e772f6063030"",
                    ""path"": ""<Gamepad>/buttonEast"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""Back"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""0e79ca70-2fc3-48e2-bd77-a5c5ed066b71"",
                    ""path"": ""<Gamepad>/leftStick"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""CursorMove"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""1dfe8c5c-3591-4183-ad41-2ee679b165a1"",
                    ""path"": ""<Gamepad>/rightStick"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""CursorScroll"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""6cec1315-9c47-4563-94e6-c66fa768fa6a"",
                    ""path"": ""<Gamepad>/buttonSouth"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""PointerClick"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                },
                {
                    ""name"": """",
                    ""id"": ""ca81971c-7b7a-4f11-860f-31dc99ffb840"",
                    ""path"": ""<Gamepad>/select"",
                    ""interactions"": """",
                    ""processors"": """",
                    ""groups"": ""Gamepad"",
                    ""action"": ""ToggleCursor"",
                    ""isComposite"": false,
                    ""isPartOfComposite"": false
                }
            ]
        }
    ],
    ""controlSchemes"": [
        {
            ""name"": ""Default"",
            ""bindingGroup"": ""Default"",
            ""devices"": [
                {
                    ""devicePath"": ""<Keyboard>"",
                    ""isOptional"": true,
                    ""isOR"": false
                },
                {
                    ""devicePath"": ""<Mouse>"",
                    ""isOptional"": true,
                    ""isOR"": false
                },
                {
                    ""devicePath"": ""<Gamepad>"",
                    ""isOptional"": true,
                    ""isOR"": false
                },
                {
                    ""devicePath"": ""<Joystick>"",
                    ""isOptional"": true,
                    ""isOR"": false
                }
            ]
        }
    ]
}");
            m_Battle = asset.FindActionMap("Battle", throwIfNotFound: true);
            m_Battle_Interact = m_Battle.FindAction("Interact", throwIfNotFound: true);
            m_Battle_Attack = m_Battle.FindAction("Attack", throwIfNotFound: true);
            m_Battle_WeaponPerk = m_Battle.FindAction("WeaponPerk", throwIfNotFound: true);
            m_Battle_QuickSlot1 = m_Battle.FindAction("QuickSlot1", throwIfNotFound: true);
            m_Battle_QuickSlot2 = m_Battle.FindAction("QuickSlot2", throwIfNotFound: true);
            m_Battle_SwitchTarget = m_Battle.FindAction("SwitchTarget", throwIfNotFound: true);
            m_Battle_Perk = m_Battle.FindAction("Perk", throwIfNotFound: true);
            m_Battle_MovementPerk = m_Battle.FindAction("MovementPerk", throwIfNotFound: true);
            m_Battle_Building = m_Battle.FindAction("Building", throwIfNotFound: true);
            m_Battle_LevelUpPerkChoice = m_Battle.FindAction("LevelUpPerkChoice", throwIfNotFound: true);
            m_Battle_SyncSpell1 = m_Battle.FindAction("SyncSpell1", throwIfNotFound: true);
            m_Battle_SyncSpell2 = m_Battle.FindAction("SyncSpell2", throwIfNotFound: true);
            m_Battle_SyncSpell3 = m_Battle.FindAction("SyncSpell3", throwIfNotFound: true);
            m_Battle_Aim = m_Battle.FindAction("Aim", throwIfNotFound: true);
            m_Transport = asset.FindActionMap("Transport", throwIfNotFound: true);
            m_Transport_SpeedLimit = m_Transport.FindAction("SpeedLimit", throwIfNotFound: true);
            m_Transport_Break = m_Transport.FindAction("Break", throwIfNotFound: true);
            m_Transport_SteerRight = m_Transport.FindAction("SteerRight", throwIfNotFound: true);
            m_Transport_SteerLeft = m_Transport.FindAction("SteerLeft", throwIfNotFound: true);
            m_Transport_Gas = m_Transport.FindAction("Gas", throwIfNotFound: true);
            m_Transport_Leave = m_Transport.FindAction("Leave", throwIfNotFound: true);
            m_GlobalMap = asset.FindActionMap("GlobalMap", throwIfNotFound: true);
            m_GlobalMap_EnterLocation = m_GlobalMap.FindAction("EnterLocation", throwIfNotFound: true);
            m_GlobalMap_CenterOnPlayer = m_GlobalMap.FindAction("CenterOnPlayer", throwIfNotFound: true);
            m_GlobalMap_Quest1 = m_GlobalMap.FindAction("Quest1", throwIfNotFound: true);
            m_GlobalMap_Quest2 = m_GlobalMap.FindAction("Quest2", throwIfNotFound: true);
            m_GlobalMap_Quest3 = m_GlobalMap.FindAction("Quest3", throwIfNotFound: true);
            m_GlobalMap_Quest4 = m_GlobalMap.FindAction("Quest4", throwIfNotFound: true);
            m_GlobalMap_Quest5 = m_GlobalMap.FindAction("Quest5", throwIfNotFound: true);
            m_GlobalMap_Quest6 = m_GlobalMap.FindAction("Quest6", throwIfNotFound: true);
            m_GlobalMap_Quest7 = m_GlobalMap.FindAction("Quest7", throwIfNotFound: true);
            m_GlobalMap_Quest8 = m_GlobalMap.FindAction("Quest8", throwIfNotFound: true);
            m_GlobalMap_Quest9 = m_GlobalMap.FindAction("Quest9", throwIfNotFound: true);
            m_GlobalMap_Quest10 = m_GlobalMap.FindAction("Quest10", throwIfNotFound: true);
            m_GlobalMap_SwitchCharacter = m_GlobalMap.FindAction("SwitchCharacter", throwIfNotFound: true);
            m_GlobalMap_Zoom = m_GlobalMap.FindAction("Zoom", throwIfNotFound: true);
            m_GlobalMap_Pan = m_GlobalMap.FindAction("Pan", throwIfNotFound: true);
            m_Inventory = asset.FindActionMap("Inventory", throwIfNotFound: true);
            m_Inventory_Split = m_Inventory.FindAction("Split", throwIfNotFound: true);
            m_Inventory_Delete = m_Inventory.FindAction("Delete", throwIfNotFound: true);
            m_Inventory_Use = m_Inventory.FindAction("Use", throwIfNotFound: true);
            m_Inventory_TakeAll = m_Inventory.FindAction("TakeAll", throwIfNotFound: true);
            m_Inventory_PutAll = m_Inventory.FindAction("PutAll", throwIfNotFound: true);
            m_Inventory_Merge = m_Inventory.FindAction("Merge", throwIfNotFound: true);
            m_Inventory_BackpackMerge = m_Inventory.FindAction("BackpackMerge", throwIfNotFound: true);
            m_Building = asset.FindActionMap("Building", throwIfNotFound: true);
            m_Building_SwitchCategory = m_Building.FindAction("SwitchCategory", throwIfNotFound: true);
            m_Building_HideRoof = m_Building.FindAction("HideRoof", throwIfNotFound: true);
            m_General = asset.FindActionMap("General", throwIfNotFound: true);
            m_General_Move = m_General.FindAction("Move", throwIfNotFound: true);
            m_General_Settings = m_General.FindAction("Settings", throwIfNotFound: true);
            m_General_Social = m_General.FindAction("Social", throwIfNotFound: true);
            m_General_Store = m_General.FindAction("Store", throwIfNotFound: true);
            m_General_Craft = m_General.FindAction("Craft", throwIfNotFound: true);
            m_General_Inventory = m_General.FindAction("Inventory", throwIfNotFound: true);
            m_General_Quests = m_General.FindAction("Quests", throwIfNotFound: true);
            m_General_Chat = m_General.FindAction("Chat", throwIfNotFound: true);
            m_General_Season = m_General.FindAction("Season", throwIfNotFound: true);
            m_General_OpenMenu = m_General.FindAction("OpenMenu", throwIfNotFound: true);
            m_General_ToggleCursor = m_General.FindAction("ToggleCursor", throwIfNotFound: true);
            m_General_TrophyRoad = m_General.FindAction("TrophyRoad", throwIfNotFound: true);
            m_General_EndGameShop = m_General.FindAction("EndGameShop", throwIfNotFound: true);
            m_GeneralUI = asset.FindActionMap("GeneralUI", throwIfNotFound: true);
            m_GeneralUI_Back = m_GeneralUI.FindAction("Back", throwIfNotFound: true);
            m_GeneralUI_Submit = m_GeneralUI.FindAction("Submit", throwIfNotFound: true);
            m_GeneralUI_Cancel = m_GeneralUI.FindAction("Cancel", throwIfNotFound: true);
            m_GeneralUI_Tabulate = m_GeneralUI.FindAction("Tabulate", throwIfNotFound: true);
            m_GeneralUI_Up = m_GeneralUI.FindAction("Up", throwIfNotFound: true);
            m_GeneralUI_Down = m_GeneralUI.FindAction("Down", throwIfNotFound: true);
            m_GeneralUI_Left = m_GeneralUI.FindAction("Left", throwIfNotFound: true);
            m_GeneralUI_Right = m_GeneralUI.FindAction("Right", throwIfNotFound: true);
            m_GeneralUI_CursorMove = m_GeneralUI.FindAction("CursorMove", throwIfNotFound: true);
            m_GeneralUI_CursorScroll = m_GeneralUI.FindAction("CursorScroll", throwIfNotFound: true);
            m_GeneralUI_PointerClick = m_GeneralUI.FindAction("PointerClick", throwIfNotFound: true);
            m_GeneralUI_ToggleCursor = m_GeneralUI.FindAction("ToggleCursor", throwIfNotFound: true);
        }

        // PORTED_RVA: 0x4a868a8
        ~PlayerInputControls()
        {
        }

        // PORTED_RVA: 0x4a85ad4
        public void Dispose()
        {
            global::UnityEngine.Object.Destroy(asset);
        }

        // PORTED_RVA: 0x4a869a0
        public bool Contains(global::UnityEngine.InputSystem.InputAction action)
        {
            return asset.Contains(action);
        }

        // PORTED_RVA: 0x4a869b8
        public global::System.Collections.Generic.IEnumerator<global::UnityEngine.InputSystem.InputAction> GetEnumerator()
        {
            return asset.GetEnumerator();
        }

        // PORTED_RVA: 0x4a869d0
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x4a869e8
        public void Enable()
        {
            asset.Enable();
        }

        // PORTED_RVA: 0x4a86a00
        public void Disable()
        {
            asset.Disable();
        }

        // PORTED_RVA: 0x4a86a30
        public global::UnityEngine.InputSystem.InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
        {
            return asset.FindAction(actionNameOrId, throwIfNotFound);
        }

        // PORTED_RVA: 0x4a86a4c
        public int FindBinding(global::UnityEngine.InputSystem.InputBinding bindingMask, out global::UnityEngine.InputSystem.InputAction action)
        {
            return asset.FindBinding(bindingMask, out action);
        }
    }
}
