// PORTED_CLASS: LocalPackages.Producer.Tasks.DelayTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class DelayTask : ProducerTask<DelayTaskDescription>
    {
        private float _startTime;
        private float _duration;

        // PORTED_RVA: 0x4793c90
        public DelayTask(DelayTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4793cf0
        protected override void OnStart()
        {
            _duration = GetDuration();
            _startTime = Context.Clock.Now;
            _ = LogsTrace;
        }

        // PORTED_RVA: 0x4793ec8
        protected override bool CanComplete()
        {
            return Context.Clock.Now - _startTime >= _duration;
        }

        // PORTED_RVA: 0x4793ff4
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            float elapsed = Context.Clock.Now - _startTime;
            if (elapsed >= _duration)
            {
                elapsed = _duration;
            }

            return FormattableString.Invariant($"{elapsed:F1} с / {_duration:F1} с");
        }

        // PORTED_RVA: 0x4793e44
        private float GetDuration()
        {
            return Values.ReadInput("duration", Description.duration.FallbackValue);
        }
    }
}
