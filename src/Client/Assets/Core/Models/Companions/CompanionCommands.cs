// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCommands
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCommands
    {
        private readonly CompanionService _service;
        private readonly CompanionSpawner _spawner;
        private readonly CompanionBrains _brains;
        private readonly Dictionary<string, string> _pending = new Dictionary<string, string>();

        // PORTED_RVA: 0x6091c10
        // PORTED_RVA: 0x6091cc0
        public event Action<string, string, CompanionCommandResult> Rejected;

        // PORTED_RVA: 0x6091d70
        public CompanionCommands(CompanionService service, CompanionSpawner spawner, CompanionBrains brains)
        {
            _service = service;
            _spawner = spawner;
            _brains = brains;
            _service.Changed += OnCompanionChanged;
            _spawner.BodyChanged += OnBodyChanged;
        }

        // PORTED_RVA: 0x6091eec
        public bool IsPending(string companionId)
        {
            return _pending.ContainsKey(companionId);
        }

        // PORTED_RVA: 0x608998c
        public CompanionCommandResult Check(string companionId, string commandId)
        {
            CompanionCommandResult result = _service.CheckCommandRules(companionId, commandId);
            if (result != CompanionCommandResult.Accepted)
            {
                return result;
            }
            if (!_spawner.TryGetBody(companionId, out _))
            {
                return CompanionCommandResult.NoBody;
            }
            if (IsPending(companionId) || _brains.IsHandingOver(companionId))
            {
                return CompanionCommandResult.Busy;
            }
            return CompanionCommandResult.Accepted;
        }

        // PORTED_RVA: 0x60920e8
        public CompanionCommandResult TryIssue(string companionId, CompanionCommand command)
        {
            CompanionCommandResult result = Check(companionId, command.Id);
            if (result != CompanionCommandResult.Accepted)
            {
                return result;
            }
            if (_service.TryGetDescription(companionId, out CompanionDescription description)
                && description.Commands.TryGetValue(command.Id, out CompanionCommandDescription commandDesc))
            {
                if ((commandDesc.TargetKind == CompanionCommandTargetKind.Character || commandDesc.TargetKind == CompanionCommandTargetKind.Object)
                    && string.IsNullOrEmpty(command.TargetUid))
                {
                    return CompanionCommandResult.MissingTarget;
                }
            }
            return Send(companionId, command);
        }

        // PORTED_RVA: 0x6092228
        public CompanionCommandResult Send(string companionId, CompanionCommand command)
        {
            _pending[companionId] = command.Id;
            if (!_brains.TryWriteCommand(companionId, command))
            {
                _pending.Remove(companionId);
                return CompanionCommandResult.Busy;
            }
            return CompanionCommandResult.Accepted;
        }

        // PORTED_RVA: 0x60922f0
        public void Confirm(string companionId, string commandId)
        {
            if (TryFinish(companionId, commandId))
            {
                _service.PayForCommand(companionId, commandId);
            }
        }

        // PORTED_RVA: 0x6092690
        public void Reject(string companionId, string commandId, CompanionCommandResult reason)
        {
            if (TryFinish(companionId, commandId))
            {
                Rejected?.Invoke(companionId, commandId, reason);
            }
        }

        // PORTED_RVA: 0x6089a14
        public void ReportRejected(string companionId, string commandId, CompanionCommandResult reason)
        {
            Rejected?.Invoke(companionId, commandId, reason);
        }

        // PORTED_RVA: 0x6092338
        private bool TryFinish(string companionId, string commandId)
        {
            if (!_pending.TryGetValue(companionId, out string pendingId) || pendingId != commandId)
            {
                return false;
            }
            _pending.Remove(companionId);
            _brains.ClearCommand(companionId);
            return true;
        }

        // PORTED_RVA: 0x60926f4
        private void OnCompanionChanged(string companionId)
        {
            if (_pending.TryGetValue(companionId, out string commandId))
            {
                if (!_service.IsInParty(companionId))
                {
                    TryFinish(companionId, commandId);
                }
                else if (_service.IsExhausted(companionId))
                {
                    Reject(companionId, commandId, CompanionCommandResult.Exhausted);
                }
            }
        }

        // PORTED_RVA: 0x60927b4
        private void OnBodyChanged(string companionId)
        {
            if (_pending.TryGetValue(companionId, out string commandId) && !_spawner.TryGetBody(companionId, out _))
            {
                Reject(companionId, commandId, CompanionCommandResult.NoBody);
            }
        }
    }
}
