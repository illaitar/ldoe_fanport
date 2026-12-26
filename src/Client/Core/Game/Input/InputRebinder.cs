using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager;
using UnityEngine.InputSystem;

namespace Core.Game.Input
{
    public class InputRebinder
    {
        private readonly InputController _input;
        private readonly GameManager _manager;
        private readonly List<InputAction> _overridenActions;
        private InputActionRebindingExtensions.RebindingOperation _rebindingOperation;
        private IDisposable _inputBlock;

        public event Action<bool, InputAction> RebindingStopped;
        public event Action<InputAction, int> BindingChanged;
        public event Action BindingsReset;

        public bool IsRebinding => _inputBlock != null;

        public InputRebinder(InputController input, GameManager manager)
        {
            _input = input;
            _manager = manager;
            _overridenActions = new List<InputAction>();
        }

        public void Rebind(InputAction inputAction, int bindingIndex)
        {
            _rebindingOperation?.Cancel();
            _inputBlock = _input.BlockInput();
            _input.InputModel.StateMachine.Refresh();
            inputAction.Disable();
            PerformRebinding(inputAction, bindingIndex);
        }

        public void CancelRebinding()
        {
            _rebindingOperation?.Cancel();
        }

        public void ResetToDefaults()
        {
            foreach (InputAction action in _input.Controls.asset)
            {
                action.RemoveAllBindingOverrides();
            }
            _overridenActions.Clear();
            BindingsReset?.Invoke();
        }

        public bool IsDefaultSettings()
        {
            return _overridenActions.Count == 0;
        }

        public void ApplyBindingOverride(InputAction action, int bindingIndex, string path)
        {
            action.ApplyBindingOverride(bindingIndex, path);
            _overridenActions.Add(action);
            BindingChanged?.Invoke(action, bindingIndex);
        }

        private void PerformRebinding(InputAction action, int bindingIndex)
        {
            string reboundActionPreviousPath = action.bindings[bindingIndex].effectivePath;
            _rebindingOperation = action.PerformInteractiveRebinding(bindingIndex)
                .WithTimeout(20f)
                .WithCancelingThrough("<Keyboard>/escape")
                .OnCancel(rebindingOperation => FinalizeRebindingProcess(rebindingOperation, false))
                .OnComplete(rebindingOperation => OnRebindingCompleted(rebindingOperation, reboundActionPreviousPath, bindingIndex));
            _rebindingOperation.Start();
        }

        private void OnRebindingCompleted(InputActionRebindingExtensions.RebindingOperation operation, string reboundActionPreviousPath, int bindingIndex)
        {
            InputActionMap[] context = GetActionMapContext(operation.action.actionMap.name);
            InputAction action = operation.action;
            string effectivePath = action.bindings[bindingIndex].effectivePath;
            List<(InputAction, int)> duplicates = FindDuplicatePaths(context, action, effectivePath, bindingIndex);
            if (duplicates.Count != 0)
            {
                if (duplicates.Count < 2)
                {
                    InputAction duplicateAction = duplicates[0].Item1;
                    int duplicateBindingIndex = duplicates[0].Item2;
                    InputActionMap[] otherContext = GetActionMapContext(duplicateAction.actionMap.name).Except(context).ToArray();
                    List<(InputAction, int)> swapDuplicates = FindDuplicatePaths(otherContext, duplicateAction, reboundActionPreviousPath, bindingIndex);
                    string path = swapDuplicates.Count > 0 ? "" : reboundActionPreviousPath;
                    ApplyBindingOverride(duplicateAction, duplicateBindingIndex, path);
                }
                else
                {
                    foreach ((InputAction dupAction, int dupBindingIndex) in duplicates)
                    {
                        ApplyBindingOverride(dupAction, dupBindingIndex, "");
                    }
                }
            }
            FinalizeRebindingProcess(operation, true);
        }

        private InputActionMap[] GetActionMapContext(string actionMapName)
        {
            if (!_manager.References.PcSettingsConfigDescription.ControlsSettingsDescription.UserInputContexts.TryGetValue(actionMapName, out List<string> mapNames))
            {
                return Array.Empty<InputActionMap>();
            }
            InputActionMap[] result = new InputActionMap[mapNames.Count];
            for (int i = 0; i < mapNames.Count; i++)
            {
                result[i] = _input.Controls.asset.FindActionMap(mapNames[i], false);
            }
            return result;
        }

        private List<(InputAction, int)> FindDuplicatePaths(InputActionMap[] context, InputAction actionToRebind, string effectivePath, int bindingIndex)
        {
            List<(InputAction, int)> duplicates = new List<(InputAction, int)>();
            foreach (InputActionMap map in context)
            {
                foreach (InputAction action in map)
                {
                    for (int i = 0; i < action.bindings.Count; i++)
                    {
                        if (action.bindings[i].effectivePath == effectivePath && (action != actionToRebind || bindingIndex != i))
                        {
                            duplicates.Add((action, i));
                        }
                    }
                }
            }
            return duplicates;
        }

        private void FinalizeRebindingProcess(InputActionRebindingExtensions.RebindingOperation callback, bool successfull)
        {
            InputAction action = callback.action;
            CleanupRebindingOperation();
            ReleaseInput();
            if (successfull)
            {
                _overridenActions.Add(action);
            }
            RebindingStopped?.Invoke(successfull, action);
        }

        private void ReleaseInput()
        {
            IDisposable inputBlock = _inputBlock;
            _inputBlock = null;
            if (inputBlock == null)
            {
                return;
            }
            inputBlock.Dispose();
            if (!_input.EnableInputPolling)
            {
                _input.InputModel.StateMachine.Refresh();
            }
        }

        private void CleanupRebindingOperation()
        {
            if (_rebindingOperation != null)
            {
                _rebindingOperation.Dispose();
                _rebindingOperation = null;
            }
        }
    }
}
