// PORTED_CLASS: LocalPackages.Producer.Tasks.LocationSetupTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class LocationSetupTask : ProducerTask<LocationSetupTaskDescription>
    {
        private const string GenerationKeyPrefix = "location_setup:";
        private IProducerObjective _until;
        private ProducerBranchSet _branches;
        private ProducerVisitGate _gate;
        private ProducerObjectiveBinding _binding;
        private string _generationKey;
        private bool _hasGeneration;
        private bool _generationReady;

        // PORTED_RVA: 0x479aec8
        public LocationSetupTask(LocationSetupTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x479af28
        internal override void OnGraphCompiled(CompiledProducerGraph graph, int nodeIndex)
        {
            _hasGeneration = !graph.GetBranch(nodeIndex, ProducerBranchPorts.GenerationFlowPort).IsEmpty;
        }

        // PORTED_RVA: 0x479afd4
        public override string GetRuntimeDisplayValue()
        {
            if (_branches == null)
            {
                return null;
            }

            if (!_branches.IsOpen)
            {
                return "Ждёт локацию";
            }

            return _generationReady ? "Визит идёт, генерация уже подготовлена" : "Визит идёт";
        }

        // PORTED_RVA: 0x479b068
        protected override void OnStart()
        {
            IProducerObjectives objectives = ObjectiveBinding.Objectives;
            _until = objectives != null ? objectives.Find(Description.Until) : null;
            if (_until == null)
            {
                return;
            }

            Activate(LocationSetupTaskDescription.OutFlowPort);
            if (TaskState != ProducerTaskState.Running)
            {
                return;
            }

            if (_until.IsCompleted)
            {
                Complete();
                return;
            }

            _generationKey = _hasGeneration && !string.IsNullOrEmpty(Description.Location)
                ? GenerationKeyPrefix + objectives.QuestId + ":" + Description.Id
                : null;
            _binding = ObjectiveBinding.With(_until);
            _gate = new ProducerVisitGate(Description.Location);
            _branches = new ProducerBranchSet(RuntimeProducer, this, Description.BranchPorts, null);
        }

        // PORTED_RVA: 0x479b47c
        protected override void OnUpdate()
        {
            if (_until.IsCompleted)
            {
                CloseVisit();
                Complete();
                return;
            }

            ProducerScope scope = _gate.Resolve(this);
            if (scope == null)
            {
                CloseVisit();
                return;
            }

            if (_branches.Scope != scope)
            {
                CloseVisit();
            }

            if (!_branches.IsOpen)
            {
                OpenVisit(scope);
            }

            _branches.Tick();
        }

        // PORTED_RVA: 0x479b858
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x479b860
        protected override void OnStop()
        {
            CloseVisit();
        }

        // PORTED_RVA: 0x479b87c
        protected override void OnReset()
        {
            _branches = null;
            _until = null;
        }

        // PORTED_RVA: 0x479b670
        private void OpenVisit(ProducerScope scope)
        {
            LocationModel location = scope.Owner as LocationModel;
            bool firstGeneration = _generationKey != null && location != null && !IsSetUp(location);
            _generationReady = _generationKey != null && location != null && !firstGeneration;
            _branches.Open(scope, _binding, port => firstGeneration || port.Kind != ProducerBranchKind.Generation);
            if (firstGeneration && _branches.HasRun(ProducerBranchPorts.GenerationFlowPort))
            {
                MarkSetUp(location);
            }
        }

        // PORTED_RVA: 0x479b654
        private void CloseVisit()
        {
            _generationReady = false;
            _branches?.Close();
        }

        // PORTED_RVA: 0x479b8ac
        private bool IsSetUp(LocationModel location)
        {
            if (!location.IntDataItems.Contains(_generationKey))
            {
                return false;
            }

            return location.IntDataItems.GetItem(_generationKey, 0).GetValue() > 0;
        }

        // PORTED_RVA: 0x479b960
        private void MarkSetUp(LocationModel location)
        {
            location.IntDataItems.GetItem(_generationKey, 1).SetValue(1);
        }
    }
}
