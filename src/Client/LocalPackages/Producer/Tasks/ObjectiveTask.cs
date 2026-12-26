// PORTED_CLASS: LocalPackages.Producer.Tasks.ObjectiveTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Location;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class ObjectiveTask : ProducerTask<ObjectiveTaskDescription>
    {
        private readonly Action<string> _onObjectiveChanged;
        private readonly Action _onBranchPassed;
        private IProducerObjective _objective;
        private ProducerBranchSet _branches;
        private ProducerVisitGate _gate;
        private ProducerObjectiveBinding _binding;
        private FlowPort? _replay;
        private ProducerScope _visit;
        private bool _failPassed;

        // PORTED_RVA: 0x47a2704
        internal override bool ReplaysSavedOutcome => _replay.HasValue || _objective == null;

        // PORTED_RVA: 0x47a0f80
        public ObjectiveTask(ObjectiveTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _onObjectiveChanged = _ => RefreshBranches();
            _onBranchPassed = OnBranchPassed;
        }

        // PORTED_RVA: 0x47a1098
        public override string GetRuntimeDisplayValue()
        {
            if (_objective == null)
            {
                return null;
            }

            string state;
            if (_objective.IsCompleted)
            {
                state = "выполнена";
            }
            else if (_objective.IsFailed)
            {
                state = "провалена";
            }
            else if (_branches != null && _branches.IsOpen)
            {
                state = "вотчеры идут";
            }
            else
            {
                state = _objective.IsActive ? "ждёт локацию" : "на паузе";
            }

            return string.Concat(_objective.Id, ": ", state);
        }

        // PORTED_RVA: 0x47a133c
        protected override void OnStart()
        {
            ProducerObjectiveBinding binding = ObjectiveBinding;
            _objective = binding.Objectives != null
                ? binding.Objectives.Find(Description.Objective)
                : null;
            if (_objective == null)
            {
                Complete(ObjectiveTaskDescription.CompleteFlowPort);
                return;
            }

            if (_objective.IsCompleted || _objective.IsFailed)
            {
                _replay = _objective.IsFailed
                    ? ObjectiveTaskDescription.FailFlowPort
                    : ObjectiveTaskDescription.CompleteFlowPort;
                return;
            }

            if (Description.FailOnLeave && _objective.IsStarted)
            {
                _objective.Fail();
                Complete(ObjectiveTaskDescription.FailFlowPort);
                return;
            }

            _failPassed = false;
            _objective.Activate();
            _binding = binding.With(_objective);
            _gate = new ProducerVisitGate(Description.Locations);
            _branches = new ProducerBranchSet(RuntimeProducer, this, Description.BranchPorts, _onBranchPassed);
            _objective.ChangedEvent += _onObjectiveChanged;
        }

        // PORTED_RVA: 0x47a1934
        protected override void OnUpdate()
        {
            if (_replay.HasValue)
            {
                Complete(_replay.Value);
                return;
            }

            if (_objective.IsCompleted)
            {
                Detach();
                Complete(ObjectiveTaskDescription.CompleteFlowPort);
                return;
            }

            if (_objective.IsFailed)
            {
                Detach();
                Complete(ObjectiveTaskDescription.FailFlowPort);
                return;
            }

            CreditPasses();
            if (_failPassed || LeftVisit())
            {
                FailObjective();
                return;
            }

            RefreshBranches();
        }

        // PORTED_RVA: 0x47a2514
        private void OnBranchPassed()
        {
            if (TaskState == ProducerTaskState.Running
                && _branches != null
                && _objective != null
                && !_objective.IsCompleted
                && !_objective.IsFailed)
            {
                CreditPasses();
            }
        }

        // PORTED_RVA: 0x47a1b28
        private void CreditPasses()
        {
            if (_branches == null)
            {
                return;
            }

            int progressCount = 0;
            foreach (FlowPort port in _branches.Collect())
            {
                if (ObjectiveTaskDescription.IsFailWhen(port))
                {
                    _failPassed = true;
                    continue;
                }

                if (Description.BranchPorts.TryGet(port, out ProducerBranchPort branchPort)
                    && !branchPort.Repeats)
                {
                    _objective.PassProgressBranch(port.Name);
                }

                progressCount++;
            }

            if (progressCount > 0 && !_failPassed)
            {
                _objective.Progress(progressCount);
            }
        }

        // PORTED_RVA: 0x47a25f4
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x47a25fc
        protected override void OnStop()
        {
            Detach();
        }

        // PORTED_RVA: 0x47a26c8
        protected override void OnComplete()
        {
            Detach();
        }

        // PORTED_RVA: 0x47a26cc
        protected override void OnReset()
        {
            Detach();
            _objective = null;
            _replay = null;
            _failPassed = false;
            _visit = null;
        }

        // PORTED_RVA: 0x47a1b20
        private void ReplayCompletion(FlowPort port)
        {
            Complete(port);
        }

        // PORTED_RVA: 0x47a1ffc
        private bool LeftVisit()
        {
            if (!Description.FailOnLeave || _visit == null)
            {
                return false;
            }

            if (Context.Entity == null)
            {
                return false;
            }

            return _gate.Resolve(this) != _visit;
        }

        // PORTED_RVA: 0x47a2104
        private void FailObjective()
        {
            Detach();
            _objective.Fail();
            Complete(ObjectiveTaskDescription.FailFlowPort);
        }

        // PORTED_RVA: 0x47a21ec
        private void RefreshBranches()
        {
            if (_branches == null || TaskState != ProducerTaskState.Running)
            {
                return;
            }

            if (_objective.IsCompleted || _objective.IsFailed)
            {
                _branches.Close();
                return;
            }

            if (Context.Entity == null)
            {
                return;
            }

            ProducerScope visit = _objective.IsActive ? _gate.Resolve(this) : null;
            if (_branches.IsOpen && _branches.Scope != visit)
            {
                _branches.Close();
            }

            if (visit == null)
            {
                return;
            }

            if (_branches.IsOpen)
            {
                _branches.Refill();
                return;
            }

            if (Description.ResetOnResume)
            {
                _branches.Collect();
                _objective.ResetProgress();
            }

            _branches.Open(visit, _binding, ShouldStartBranch);
            if (_visit == null)
            {
                _visit = visit;
            }
        }

        // PORTED_RVA: 0x47a2758
        private bool ShouldStartBranch(ProducerBranchPort port)
        {
            return port.Repeats || !_objective.HasPassedProgressBranch(port.Port.Name);
        }

        // PORTED_RVA: 0x47a2600
        private void Detach()
        {
            if (_objective != null)
            {
                _objective.ChangedEvent -= _onObjectiveChanged;
            }

            _branches?.Close();
            _branches = null;
        }
    }
}
