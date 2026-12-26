// PORTED_CLASS: LocalPackages.Producer.Tasks.LoopTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class LoopTask : ProducerTask<LoopTaskDescription>
    {
        private ProducerBranch _body;
        private int _iteration;
        private bool _done;
        private bool _waitingDelay;
        private bool _waitingForSkipConditionToClear;
        private float _delayStartTime;

        // PORTED_RVA: 0x479c320
        public LoopTask(LoopTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x479c380
        internal override void OnGraphCompiled(CompiledProducerGraph graph, int nodeIndex)
        {
            _body = graph.GetBranch(nodeIndex, LoopTaskDescription.BodyFlowPort);
        }

        // PORTED_RVA: 0x479c410
        public override string GetRuntimeDisplayValue()
        {
            int maxIterations = Description.maxIterations.Read(Values);
            string text = maxIterations < 1
                ? string.Format("Итерация: {0}", _iteration)
                : string.Format("Итерация: {0} / {1}", _iteration, maxIterations);

            if (!_waitingDelay)
            {
                return text;
            }

            float delay = Description.iterationDelay.Read(Values);
            float now = Context.Clock.Now;
            float elapsed = Math.Min(now - _delayStartTime, delay);
            return FormattableString.Invariant($"{text} (задержка {elapsed:F1} с / {delay:F1} с)");
        }

        // PORTED_RVA: 0x479c7d0
        protected override void OnReset()
        {
            _iteration = 0;
            _done = false;
            _waitingDelay = false;
            _waitingForSkipConditionToClear = false;
        }

        // PORTED_RVA: 0x479c7dc
        protected override void OnStart()
        {
            StartNextIteration();
        }

        // PORTED_RVA: 0x479cac4
        protected override void OnUpdate()
        {
            if (_done || HasActiveTasksIn(_body, true))
            {
                return;
            }

            if (RuntimeProducer == null || !RuntimeProducer.HasSavedLoopDecision(this))
            {
                if (ShouldBreak())
                {
                    CompleteLoop("условие выхода сошлось");
                    return;
                }

                if (HasReachedMaxIterations())
                {
                    int max = Description.maxIterations.Read(Values);
                    CompleteLoop(string.Format("дошёл до предела итераций ({0})", max));
                    return;
                }

                if (_waitingForSkipConditionToClear)
                {
                    if (ShouldKeepWaitingForSkipCondition())
                    {
                        return;
                    }

                    _waitingForSkipConditionToClear = false;
                }

                if (_waitingDelay)
                {
                    float delay = Description.iterationDelay.Read(Values);
                    float now = Context.Clock.Now;
                    if (now - _delayStartTime < delay)
                    {
                        return;
                    }

                    _waitingDelay = false;
                }
                else if (NeedsDelayBeforeNextIteration())
                {
                    StartDelay();
                    return;
                }
            }

            StartNextIteration();
        }

        // PORTED_RVA: 0x479d200
        protected override bool CanComplete()
        {
            return _done;
        }

        // PORTED_RVA: 0x479cfd4
        private bool NeedsDelayBeforeNextIteration()
        {
            return Description.iterationDelay.Read(Values) > 0f;
        }

        // PORTED_RVA: 0x479c7e0
        private void StartNextIteration()
        {
            if (RuntimeProducer != null && RuntimeProducer.TryReplayLoopDecision(this, out string savedDecision))
            {
                ReplayDecision(savedDecision);
                return;
            }

            if (ShouldBreak())
            {
                CompleteLoop("условие выхода сошлось");
                return;
            }

            if (!HasReachedMaxIterations())
            {
                _iteration++;
                if (!Description.skipCondition.Read(Values))
                {
                    RuntimeProducer?.RecordLoopDecision(this, "body");
                    _ = LogsTrace;
                    ResetFinishedIn(_body, true);
                    Activate(LoopTaskDescription.BodyFlowPort);
                    return;
                }

                bool throttle = ShouldThrottleSkippedIterations();
                RuntimeProducer?.RecordLoopDecision(this, throttle ? "skip_wait" : "skip");
                _ = LogsTrace;
                if (!HasReachedMaxIterations())
                {
                    bool delayed = StartDelay();
                    if (throttle && !delayed)
                    {
                        _waitingForSkipConditionToClear = true;
                    }

                    return;
                }
            }

            int max = Description.maxIterations.Read(Values);
            CompleteLoop(string.Format("дошёл до предела итераций ({0})", max));
        }

        // PORTED_RVA: 0x479d208
        private void ReplayDecision(string decision)
        {
            if (decision == "done")
            {
                CompleteLoop("повтор", true);
                return;
            }

            _iteration++;
            if (decision == "body")
            {
                ResetFinishedIn(_body, true);
                Activate(LoopTaskDescription.BodyFlowPort);
                return;
            }

            _waitingForSkipConditionToClear = decision == "skip_wait";
            if (RuntimeProducer != null && RuntimeProducer.HasSavedLoopDecision(this))
            {
                return;
            }

            StartDelay();
        }

        // PORTED_RVA: 0x479cd40
        private bool ShouldBreak()
        {
            return Description.breakCondition.Read(Values);
        }

        // PORTED_RVA: 0x479ce90
        private bool HasReachedMaxIterations()
        {
            int max = Description.maxIterations.Read(Values);
            return max > 0 && _iteration >= max;
        }

        // PORTED_RVA: 0x479d064
        private bool StartDelay()
        {
            float delay = Description.iterationDelay.Read(Values);
            if (delay <= 0f)
            {
                return false;
            }

            _waitingDelay = true;
            _delayStartTime = Context.Clock.Now;
            return true;
        }

        // PORTED_RVA: 0x479cf34
        private bool ShouldKeepWaitingForSkipCondition()
        {
            if (!Description.skipCondition.Read(Values))
            {
                return false;
            }

            return ShouldThrottleSkippedIterations();
        }

        // PORTED_RVA: 0x479d378
        private bool ShouldThrottleSkippedIterations()
        {
            if (Description.maxIterations.Read(Values) > 0)
            {
                return false;
            }

            return Description.iterationDelay.Read(Values) <= 0f;
        }

        // PORTED_RVA: 0x479cdc4
        private void CompleteLoop(string reason, bool replay = false)
        {
            if (!replay)
            {
                RuntimeProducer?.RecordLoopDecision(this, "done");
            }

            _done = true;
            Complete(LoopTaskDescription.DoneFlowPort);
        }
    }
}
