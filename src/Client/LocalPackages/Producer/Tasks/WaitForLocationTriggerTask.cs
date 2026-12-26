// PORTED_CLASS: LocalPackages.Producer.Tasks.WaitForLocationTriggerTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class WaitForLocationTriggerTask : ProducerTask<WaitForLocationTriggerTaskDescription>
    {
        private LocationModel _location;
        private string _triggerId;
        private bool _expectedValue;

        // PORTED_RVA: 0x48de308
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x48ddf5c
        public WaitForLocationTriggerTask(WaitForLocationTriggerTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48ddfbc
        protected override void OnStart()
        {
            _triggerId = Description.TriggerId.Read(Values);
            _expectedValue = Description.ExpectedValue.Read(Values);
            if (string.IsNullOrEmpty(_triggerId))
            {
                Fail();
                return;
            }

            _location = Context.Location;
            if (_location == null)
            {
                Fail();
                return;
            }

            if (_location.CheckTrigger(_triggerId) == _expectedValue)
            {
                Complete();
                return;
            }

            _location.TriggerChanged += OnTriggerChanged;
        }

        // PORTED_RVA: 0x48de1f8
        private void OnTriggerChanged(string triggerId, bool value)
        {
            if (triggerId != _triggerId || value != _expectedValue)
            {
                return;
            }

            Unsubscribe();
            Complete();
        }

        // PORTED_RVA: 0x48de258
        private void Unsubscribe()
        {
            if (_location == null)
            {
                return;
            }

            _location.TriggerChanged -= OnTriggerChanged;
            _location = null;
        }

        // PORTED_RVA: 0x48de310
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x48de318
        protected override void OnStop()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x48de31c
        protected override void OnComplete()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x48de320
        protected override void OnReset()
        {
            Unsubscribe();
            _location = null;
            _triggerId = null;
            _expectedValue = false;
        }

        // PORTED_RVA: 0x48de358
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running
                ? string.Format("Ждёт '{0}' = {1}", _triggerId, _expectedValue)
                : null;
        }
    }
}
