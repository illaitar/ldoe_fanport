// PORTED_CLASS: LocalPackages.Producer.Tasks.ObjectWaitTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class ObjectWaitTask : ProducerTask<ObjectWaitTaskDescription>
    {
        private ObjectTask _target;

        // PORTED_RVA: 0x47a088c
        public ObjectWaitTask(ObjectWaitTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47a08ec
        protected override void OnStart()
        {
            TryBind();
        }

        // PORTED_RVA: 0x47a0acc
        protected override void OnUpdate()
        {
            if (_target != null)
            {
                if (_target.TaskState == ProducerTaskState.Running && _target.IsSpawned)
                {
                    return;
                }

                Unbind();
                if (_target != null)
                {
                    return;
                }
            }

            TryBind();
        }

        // PORTED_RVA: 0x47a0c14
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x47a0c1c
        protected override void OnComplete()
        {
            Unbind();
        }

        // PORTED_RVA: 0x47a0c20
        protected override void OnStop()
        {
            Unbind();
        }

        // PORTED_RVA: 0x47a0c24
        protected override void OnReset()
        {
            Unbind();
        }

        // PORTED_RVA: 0x47a08f0
        private void TryBind()
        {
            string objectId = Description.Object.Read(Values);
            ObjectTask found = ObjectTask.Find(RuntimeProducer?.Tasks, objectId);
            if (found == null)
            {
                return;
            }

            _target = found;
            if (Description.WaitsForState && _target.CurrentState == Description.State)
            {
                Complete();
                return;
            }

            _target.ActionUsed += OnActionUsed;
            _target.StateEntered += OnStateEntered;
        }

        // PORTED_RVA: 0x47a0b14
        private void Unbind()
        {
            if (_target == null)
            {
                return;
            }

            _target.ActionUsed -= OnActionUsed;
            _target.StateEntered -= OnStateEntered;
            _target = null;
        }

        // PORTED_RVA: 0x47a0c28
        private void OnActionUsed(string action)
        {
            if (!Description.WaitsForState && action == Description.Action)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x47a0cd0
        private void OnStateEntered(string state)
        {
            if (Description.WaitsForState && state == Description.State)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x47a0d78
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            if (_target == null)
            {
                return "Ждёт объект: нода Object ещё не поставила его";
            }

            if (Description.WaitsForState)
            {
                return "Ждёт состояние '" + Description.State + "', сейчас '" + _target.CurrentState + "'";
            }

            return "Ждёт действие '" + Description.Action + "'";
        }
    }
}
