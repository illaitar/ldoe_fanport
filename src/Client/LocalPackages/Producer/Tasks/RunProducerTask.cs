// PORTED_CLASS: LocalPackages.Producer.Tasks.RunProducerTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RunProducerTask : ProducerTask<RunProducerTaskDescription>
    {
        // PORTED_RVA: 0x48d81f4
        private static readonly Func<object, IReadOnlyDictionary<string, object>> BuildOverrides = raw => (IReadOnlyDictionary<string, object>)raw;
        private readonly Action<ProducerOutcomeEvent> _childOutcomeHandler;
        private ProducerHandle _childHandle;
        private bool _childCompleted;
        private bool _questChild;
        private BoundDataInstanceCache<IReadOnlyDictionary<string, object>> _overridesCache;

        // PORTED_RVA: 0x48d80bc
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x48d7904
        public RunProducerTask(RunProducerTaskDescription description, IProducerContext context) : base(description, context)
        {
            _childOutcomeHandler = OnChildOutcome;
        }

        // PORTED_RVA: 0x48d79c0
        protected override void OnStart()
        {
            _childCompleted = false;
            ProducerManager manager = GetProducerManager();
            if (manager == null)
            {
                Fail();
                return;
            }

            string producerId = Description.ProducerId.Read(Values);
            _questChild = manager.IsQuestGraph(producerId);
            ProducerScope scope = LaunchScope;
            IReadOnlyDictionary<string, object> overrides = GetBoundDataInstance("overrides", Description.Overrides, ref _overridesCache, BuildOverrides, Description.Overrides);
            string ownerUid = ProducerOwnerBinding.ResolveOwnerUid(Context);
            var args = new ProducerStartArgs(overrides, ownerUid, ObjectiveBinding, Description.ShareBlackboard ? Context : null);
            ProducerStartResult result = manager.StartWithResult(producerId, scope, args);
            _childHandle = result.Handle;

            if (!manager.IsAlive(_childHandle))
            {
                if (result.SynchronousOutcome.HasValue)
                {
                    _childHandle = default;
                    if (Description.WaitForCompletion)
                    {
                        RouteChildOutcome(result.SynchronousOutcome.Value);
                        return;
                    }

                    if (result.SynchronousOutcome.Value.Outcome != ProducerOutcome.Failed)
                    {
                        _childCompleted = true;
                        return;
                    }
                }

                Fail();
                return;
            }

            if (Description.WaitForCompletion)
            {
                manager.OnCompleted += _childOutcomeHandler;
                manager.OnFailed += _childOutcomeHandler;
                manager.OnStopped += _childOutcomeHandler;
                return;
            }

            _childCompleted = true;
        }

        // PORTED_RVA: 0x48d7d88
        private ProducerManager GetProducerManager()
        {
            return Context.EntityContext.ProducerManager;
        }

        // PORTED_RVA: 0x48d7ea0
        private void RouteChildOutcome(ProducerOutcomeEvent evt)
        {
            Outputs.Set(Description.Id, FlowPort.Result, evt.Result);
            if (evt.Outcome == ProducerOutcome.Completed)
            {
                Complete(RunProducerTaskDescription.CompletedFlowPort);
            }
            else if (evt.Outcome == ProducerOutcome.Stopped)
            {
                Complete(RunProducerTaskDescription.StoppedFlowPort);
            }
            else
            {
                Fail();
            }
        }

        // PORTED_RVA: 0x48d7fec
        public override string GetRuntimeDisplayValue()
        {
            ProducerManager manager = GetProducerManager();
            global::LocalPackages.Producer.Runtime.Producer child = manager != null ? manager.Get(_childHandle) : null;
            if (child == null)
            {
                return null;
            }

            if (_questChild)
            {
                return string.Format("Квест: {0}", child.State);
            }

            return string.Format("Дочерний: {0}", child.State);
        }

        // PORTED_RVA: 0x48d80c4
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x48d80c8
        protected override bool CanComplete()
        {
            return _childCompleted;
        }

        // PORTED_RVA: 0x48d80d0
        protected override void OnStop()
        {
            StopChild();
        }

        // PORTED_RVA: 0x48d80d4
        private void StopChild()
        {
            ProducerManager manager = GetProducerManager();
            UnsubscribeFromChild(manager);
            if (manager != null && !_questChild)
            {
                manager.Stop(_childHandle);
            }

            _childHandle = default;
        }

        // PORTED_RVA: 0x48d8120
        protected override void OnReset()
        {
            StopChild();
            _childCompleted = false;
        }

        // PORTED_RVA: 0x48d8138
        private void UnsubscribeFromChild(ProducerManager manager)
        {
            if (manager == null)
            {
                return;
            }

            manager.OnCompleted -= _childOutcomeHandler;
            manager.OnFailed -= _childOutcomeHandler;
            manager.OnStopped -= _childOutcomeHandler;
        }

        // PORTED_RVA: 0x48d8188
        private void OnChildOutcome(ProducerOutcomeEvent evt)
        {
            if (evt.Handle != _childHandle)
            {
                return;
            }

            UnsubscribeFromChild(GetProducerManager());
            _childHandle = default;
            RouteChildOutcome(evt);
        }
    }
}
