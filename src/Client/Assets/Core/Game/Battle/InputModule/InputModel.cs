// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class InputModel
    {
        public sealed class BattleSignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98b6c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Interact { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98b74
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Attack { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98b7c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo WeaponPerk { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98b84
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo QuickSlot1 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98b8c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo QuickSlot2 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98b94
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SwitchTarget { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98b9c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Perk { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98ba4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo MovementPerk { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bac
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Building { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bb4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo LevelUpPerkChoice { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bbc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SyncSpell1 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bc4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SyncSpell2 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bcc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SyncSpell3 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97c14
            public void Dispose()
            {
                Interact.Dispose();
                Attack.Dispose();
                WeaponPerk.Dispose();
                QuickSlot1.Dispose();
                QuickSlot2.Dispose();
                SwitchTarget.Dispose();
                Perk.Dispose();
                MovementPerk.Dispose();
                Building.Dispose();
                LevelUpPerkChoice.Dispose();
                SyncSpell1.Dispose();
                SyncSpell2.Dispose();
                SyncSpell3.Dispose();
            }

            // PORTED_RVA: 0x4a98194
            public BattleSignals()
            {
            }
        }

        public sealed class TransportSignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98bd4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SpeedLimit { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bdc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Break { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98be4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SteerRight { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bec
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SteerLeft { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bf4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Gas { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98bfc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Leave { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97cc0
            public void Dispose()
            {
                SpeedLimit.Dispose();
                Break.Dispose();
                SteerRight.Dispose();
                SteerLeft.Dispose();
                Gas.Dispose();
                Leave.Dispose();
            }

            // PORTED_RVA: 0x4a9837c
            public TransportSignals()
            {
            }
        }

        public sealed class GlobalMapSignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98c04
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo EnterLocation { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c0c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo CenterOnPlayer { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c14
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest1 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c1c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest2 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c24
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest3 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c2c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest4 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c34
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest5 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c3c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest6 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c44
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest7 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c4c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest8 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c54
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest9 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c5c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quest10 { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c64
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SwitchCharacter { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97d18
            public void Dispose()
            {
                EnterLocation.Dispose();
                CenterOnPlayer.Dispose();
                Quest1.Dispose();
                Quest2.Dispose();
                Quest3.Dispose();
                Quest4.Dispose();
                Quest5.Dispose();
                Quest6.Dispose();
                Quest7.Dispose();
                Quest8.Dispose();
                Quest9.Dispose();
                Quest10.Dispose();
                SwitchCharacter.Dispose();
            }

            // PORTED_RVA: 0x4a98484
            public GlobalMapSignals()
            {
            }
        }

        public sealed class InventorySignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98c6c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Split { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c74
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Delete { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c7c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Use { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c84
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo TakeAll { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c8c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo PutAll { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c94
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Merge { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98c9c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo BackpackMerge { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97dc4
            public void Dispose()
            {
                Split.Dispose();
                Delete.Dispose();
                Use.Dispose();
                TakeAll.Dispose();
                PutAll.Dispose();
                Merge.Dispose();
                BackpackMerge.Dispose();
            }

            // PORTED_RVA: 0x4a9866c
            public InventorySignals()
            {
            }
        }

        public sealed class BuildingSignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98ca4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo SwitchCategory { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cac
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo HideRoof { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97e28
            public void Dispose()
            {
                SwitchCategory.Dispose();
                HideRoof.Dispose();
            }

            // PORTED_RVA: 0x4a98794
            public BuildingSignals()
            {
            }
        }

        public sealed class GeneralSignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98cb4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Settings { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cbc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Social { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cc4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Store { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98ccc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Craft { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cd4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Inventory { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cdc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Quests { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98ce4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Chat { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cec
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Season { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cf4
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo OpenMenu { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98cfc
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo ToggleCursor { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d04
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo TrophyRoad { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d0c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo EndGameShop { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97e50
            public void Dispose()
            {
                Settings.Dispose();
                Social.Dispose();
                Store.Dispose();
                Craft.Dispose();
                Inventory.Dispose();
                Quests.Dispose();
                Chat.Dispose();
                Season.Dispose();
                OpenMenu.Dispose();
                ToggleCursor.Dispose();
                TrophyRoad.Dispose();
                EndGameShop.Dispose();
            }

            // PORTED_RVA: 0x4a9881c
            public GeneralSignals()
            {
            }
        }

        public sealed class GeneralUISignals : global::System.IDisposable
        {
            // PORTED_RVA: 0x4a98d14
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Back { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d1c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Submit { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d24
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Cancel { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d2c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Tabulate { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d34
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Up { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d3c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Down { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d44
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Left { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d4c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo Right { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d54
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo PointerClick { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();
            // PORTED_RVA: 0x4a98d5c
            public global::Assets.Core.Game.Battle.InputModule.EventsInfo ToggleCursor { get; } = new global::Assets.Core.Game.Battle.InputModule.EventsInfo();

            // PORTED_RVA: 0x4a97ef0
            public void Dispose()
            {
                Back.Dispose();
                Submit.Dispose();
                Cancel.Dispose();
                Tabulate.Dispose();
                Up.Dispose();
                Down.Dispose();
                Left.Dispose();
                Right.Dispose();
                PointerClick.Dispose();
                ToggleCursor.Dispose();
            }

            // PORTED_RVA: 0x4a989e4
            public GeneralUISignals()
            {
            }
        }

        public global::System.Action<bool> VirtualModeChanged;
        private int _battleInputDisabledCounter;

        // PORTED_RVA: 0x4a97894
        // PORTED_RVA: 0x4a9789c
        public global::Assets.Core.Game.Battle.InputModule.InputStateMachine StateMachine { get; internal set; }

        // PORTED_RVA: 0x4a978a4
        public global::Assets.Core.Game.Battle.InputModule.InputState State => StateMachine != null ? StateMachine.State : default;

        // PORTED_RVA: 0x4a97904
        public global::UnityEngine.Vector2 Movement => MainDpadAxesEventSource.AxesState;

        // PORTED_RVA: 0x4a9791c
        public global::UnityEngine.Vector2 Aim => QuickButtonDpadAxesEventSource.AxesState;

        // PORTED_RVA: 0x4a97934
        // PORTED_RVA: 0x4a9793c
        public global::UnityEngine.Vector2 CameraPan { get; internal set; }

        // PORTED_RVA: 0x4a97944
        // PORTED_RVA: 0x4a9794c
        public global::UnityEngine.Vector2 CursorMove { get; internal set; }

        // PORTED_RVA: 0x4a97954
        // PORTED_RVA: 0x4a9795c
        public global::UnityEngine.Vector2 CursorScroll { get; internal set; }

        // PORTED_RVA: 0x4a97964
        // PORTED_RVA: 0x4a9796c
        public float CameraZoom { get; internal set; }

        // PORTED_RVA: 0x4a97974
        // PORTED_RVA: 0x4a9797c
        public bool CameraZoomIsGamepad { get; internal set; }

        // PORTED_RVA: 0x4a97984
        public global::Assets.Core.Game.Battle.InputModule.InputModel.BattleSignals Battle { get; } = new BattleSignals();

        // PORTED_RVA: 0x4a9798c
        public global::Assets.Core.Game.Battle.InputModule.InputModel.TransportSignals Transport { get; } = new TransportSignals();

        // PORTED_RVA: 0x4a97994
        public global::Assets.Core.Game.Battle.InputModule.InputModel.GlobalMapSignals GlobalMap { get; } = new GlobalMapSignals();

        // PORTED_RVA: 0x4a9799c
        public global::Assets.Core.Game.Battle.InputModule.InputModel.InventorySignals Inventory { get; } = new InventorySignals();

        // PORTED_RVA: 0x4a979a4
        public global::Assets.Core.Game.Battle.InputModule.InputModel.BuildingSignals Building { get; } = new BuildingSignals();

        // PORTED_RVA: 0x4a979ac
        public global::Assets.Core.Game.Battle.InputModule.InputModel.GeneralSignals General { get; } = new GeneralSignals();

        // PORTED_RVA: 0x4a979b4
        public global::Assets.Core.Game.Battle.InputModule.InputModel.GeneralUISignals GeneralUI { get; } = new GeneralUISignals();

        // PORTED_RVA: 0x4a979bc
        // PORTED_RVA: 0x4a979c4
        public global::Assets.Core.Game.Battle.InputModule.DpadAxesEventSource MainDpadAxesEventSource { get; private set; } = new global::Assets.Core.Game.Battle.InputModule.DpadAxesEventSource();

        // PORTED_RVA: 0x4a979cc
        // PORTED_RVA: 0x4a979d4
        public global::Assets.Core.Game.Battle.InputModule.DpadAxesEventSource QuickButtonDpadAxesEventSource { get; private set; } = new global::Assets.Core.Game.Battle.InputModule.DpadAxesEventSource();

        // PORTED_RVA: 0x4a979dc
        // PORTED_RVA: 0x4a979e4
        public float NormalizedZoomScrollDelta { get; private set; }

        // PORTED_RVA: 0x4a979ec
        // PORTED_RVA: 0x4a979f4
        public bool IsAnalogZoom { get; private set; }

        // PORTED_RVA: 0x4a979fc
        // PORTED_RVA: 0x4a97a04
        public bool IsSubmitCommited { get; private set; }

        // PORTED_RVA: 0x4a97a0c
        // PORTED_RVA: 0x4a97a14
        public bool IsCancelCommited { get; private set; }

        // PORTED_RVA: 0x4a97a1c
        // PORTED_RVA: 0x4a97a24
        public bool VirtualCursorMode { get; private set; }

        // PORTED_RVA: 0x4a97a2c
        // PORTED_RVA: 0x4a97a34
        public bool CursorModeAllowed { get; set; }

        // PORTED_RVA: 0x4a97a3c
        public bool DisableBattleInput => _battleInputDisabledCounter > 0;

        // PORTED_RVA: 0x4a97a4c
        public void SetDisableBattleInput(bool state)
        {
            _battleInputDisabledCounter += state ? 1 : -1;
        }

        // PORTED_RVA: 0x4a97a70
        public void SetVirtualCursorMode(bool cursorMode)
        {
            bool target = cursorMode && CursorModeAllowed;
            if (target == VirtualCursorMode)
            {
                return;
            }

            VirtualCursorMode = target;
            VirtualModeChanged?.Invoke(target);
        }

        // PORTED_RVA: 0x4a97ac4
        public void SetDpadsAxesState(global::UnityEngine.Vector2 axesState)
        {
            MainDpadAxesEventSource.SetAxesState(axesState);
        }

        // PORTED_RVA: 0x4a97ad8
        public void SetZoomScrollDelta(float delta, bool analog = false)
        {
            IsAnalogZoom = analog;
            if (analog)
            {
                NormalizedZoomScrollDelta = -global::UnityEngine.Mathf.Clamp(delta, -1f, 1f);
            }
            else if (global::UnityEngine.Mathf.Abs(delta) < global::UnityEngine.Mathf.Epsilon)
            {
                NormalizedZoomScrollDelta = 0f;
            }
            else
            {
                NormalizedZoomScrollDelta = -global::UnityEngine.Mathf.Sign(delta);
            }
        }

        // PORTED_RVA: 0x4a97b30
        public void CommitCancel()
        {
            IsCancelCommited = true;
        }

        // PORTED_RVA: 0x4a97b3c
        public void CommitSubmit()
        {
            IsSubmitCommited = true;
        }

        // PORTED_RVA: 0x4a97b48
        public void ResetCommits()
        {
            IsSubmitCommited = false;
            IsCancelCommited = false;
        }

        // PORTED_RVA: 0x4a97b50
        internal void ResetAxes()
        {
            CameraZoom = 0f;
            CameraZoomIsGamepad = false;
            CursorScroll = global::UnityEngine.Vector2.zero;
            CursorMove = global::UnityEngine.Vector2.zero;
            CameraPan = global::UnityEngine.Vector2.zero;
            MainDpadAxesEventSource.SetAxesState(global::UnityEngine.Vector2.zero);
            QuickButtonDpadAxesEventSource.SetAxesState(global::UnityEngine.Vector2.zero);
            IsAnalogZoom = false;
            NormalizedZoomScrollDelta = 0f;
        }

        // PORTED_RVA: 0x4a85a70
        public void Dispose()
        {
            Battle.Dispose();
            Transport.Dispose();
            GlobalMap.Dispose();
            Inventory.Dispose();
            Building.Dispose();
            General.Dispose();
            GeneralUI.Dispose();
        }

        // PORTED_RVA: 0x4a97f78
        public InputModel()
        {
        }
    }
}
