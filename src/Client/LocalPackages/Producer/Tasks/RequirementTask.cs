// PORTED_CLASS: LocalPackages.Producer.Tasks.RequirementTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RequirementTask : ProducerTask<RequirementTaskDescription>
    {
        private static readonly Func<object, IList<IRequirement>> BuildRequirements =
            raw => RequirementTaskDescription.BuildRequirements(raw);

        private BoundDataInstanceCache<IList<IRequirement>> _requirementsCache;
        private bool _warnedEmptyTrackingKey;
        private bool? _watchPassed;
        private ProducerBranchRun _watchRun;

        // PORTED_RVA: 0x47ac100
        public override bool NeedsTick => Description.Mode != RequirementMode.Check;

        // PORTED_RVA: 0x47ac160
        public override bool IsInstant => Description.Mode == RequirementMode.Check;

        // PORTED_RVA: 0x47abb98
        public RequirementTask(RequirementTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47abbf8
        protected override void OnStart()
        {
            if (Description.Mode == RequirementMode.Check)
            {
                bool passed = CheckAll();
                FlowPort port = passed
                    ? RequirementTaskDescription.PassFlowPort
                    : RequirementTaskDescription.FailFlowPort;
                _ = LogsTrace;
                Complete(port);
                return;
            }

            if (Description.Mode == RequirementMode.Watch)
            {
                bool passed = CheckAll();
                RunWatchBranch(passed);
            }
        }

        // PORTED_RVA: 0x47abed8
        public override string GetRuntimeDisplayValue()
        {
            if (Description.Mode == RequirementMode.Watch && _watchPassed.HasValue)
            {
                return _watchPassed.Value ? "Сейчас Pass" : "Сейчас Fail";
            }

            return null;
        }

        // PORTED_RVA: 0x47abfa8
        protected override void OnUpdate()
        {
            if (Description.Mode != RequirementMode.Watch)
            {
                return;
            }

            bool passed = CheckAll();
            if (!_watchPassed.HasValue || _watchPassed.Value != passed)
            {
                RunWatchBranch(passed);
            }
        }

        // PORTED_RVA: 0x47ac058
        protected override void OnStop()
        {
            StopWatchBranch();
        }

        // PORTED_RVA: 0x47ac0a0
        protected override void OnReset()
        {
            StopWatchBranch();
            _watchPassed = null;
            _requirementsCache?.Reset();
            _warnedEmptyTrackingKey = false;
        }

        // PORTED_RVA: 0x47ac1c0
        protected override bool CanComplete()
        {
            return Description.Mode == RequirementMode.Wait && CheckAll();
        }

        // PORTED_RVA: 0x47abd9c
        private void RunWatchBranch(bool passed)
        {
            StopWatchBranch();
            _watchPassed = passed;
            _ = LogsTrace;
            FlowPort port = passed
                ? RequirementTaskDescription.PassFlowPort
                : RequirementTaskDescription.FailFlowPort;
            _watchRun = StartBranch(port, LaunchScope, ObjectiveBinding);
        }

        // PORTED_RVA: 0x47ac05c
        private void StopWatchBranch()
        {
            if (_watchRun == null)
            {
                return;
            }

            ProducerBranchRun run = _watchRun;
            _watchRun = null;
            StopBranch(run);
        }

        // PORTED_RVA: 0x47abd2c
        private bool CheckAll()
        {
            if (Description.Target == RequirementTarget.Tracked)
            {
                return CheckAllTracked();
            }

            return CheckAllPlayer();
        }

        // PORTED_RVA: 0x47ac6f8
        private bool CheckAllPlayer()
        {
            IList<IRequirement> requirements = GetRequirements();
            for (int i = 0; i < requirements.Count; i++)
            {
                if (!requirements[i].Check(Context.Entity, Context.Arguments))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x47ac234
        private bool CheckAllTracked()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            if (string.IsNullOrEmpty(trackingKey))
            {
                WarnEmptyTrackingKeyOnce();
                return false;
            }

            LocationModel location = Context.Location;
            if (location == null)
            {
                return false;
            }

            HashSet<string> ids = Context.EntityTracker.GetAll(trackingKey);
            if (ids == null || ids.Count == 0)
            {
                return false;
            }

            IList<IRequirement> requirements = GetRequirements();
            switch (Description.MatchMode)
            {
                case RequirementMatchMode.All:
                {
                    bool hasAny = false;
                    foreach (string id in ids)
                    {
                        CharacterModel character = location.Characters.GetItem(id);
                        if (character == null)
                        {
                            continue;
                        }

                        hasAny = true;
                        if (!AllRequirementsPass(character, requirements))
                        {
                            return false;
                        }
                    }

                    return hasAny;
                }
                case RequirementMatchMode.Any:
                {
                    foreach (string id in ids)
                    {
                        CharacterModel character = location.Characters.GetItem(id);
                        if (character != null && AllRequirementsPass(character, requirements))
                        {
                            return true;
                        }
                    }

                    return false;
                }
                case RequirementMatchMode.First:
                {
                    foreach (string id in ids)
                    {
                        CharacterModel character = location.Characters.GetItem(id);
                        if (character != null)
                        {
                            return AllRequirementsPass(character, requirements);
                        }
                    }

                    return false;
                }
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x47acab8
        private bool AllRequirementsPass(CharacterModel character, IList<IRequirement> requirements)
        {
            for (int i = 0; i < requirements.Count; i++)
            {
                if (!requirements[i].Check(character, Context.Arguments))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x47acaa0
        private void WarnEmptyTrackingKeyOnce()
        {
            if (!_warnedEmptyTrackingKey)
            {
                _warnedEmptyTrackingKey = true;
            }
        }

        // PORTED_RVA: 0x47ac9b8
        private IList<IRequirement> GetRequirements()
        {
            return GetBoundDataInstance(
                "requirements",
                Description.RequirementsRaw,
                ref _requirementsCache,
                BuildRequirements,
                Description.Requirements);
        }
    }
}
