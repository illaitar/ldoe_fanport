// PORTED_CLASS: LocalPackages.Producer.Tasks.RunLocationScenarioTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RunLocationScenarioTask : ProducerTask<RunLocationScenarioTaskDescription>
    {
        // PORTED_RVA: 0x48d755c
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48d74fc
        public RunLocationScenarioTask(RunLocationScenarioTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48d7564
        protected override void OnStart()
        {
            string scenarioId = Description.ScenarioId.Read(Values);
            string locationId = Description.Location;
            if (!string.IsNullOrEmpty(scenarioId) && !string.IsNullOrEmpty(locationId))
            {
                GlobalMapModel globalMap = Context.EntityContext?.GlobalMap;
                if (globalMap != null)
                {
                    string ownerId = (RuntimeProducer?.Description as IIdentified)?.Id;
                    if (!string.IsNullOrEmpty(ownerId))
                    {
                        if (Description.Mode == RunLocationScenarioMode.Release)
                        {
                            globalMap.ReleaseScenario(locationId, scenarioId, ownerId);
                            _ = LogsTrace;
                        }
                        else
                        {
                            if (!globalMap.TryRequestScenario(locationId, scenarioId, ownerId, out _))
                            {
                                Fail();
                                return;
                            }

                            _ = LogsTrace;
                            if (Description.HasExistsConnection && globalMap.TryGetLocation(locationId, out _))
                            {
                                Complete(RunLocationScenarioTaskDescription.ExistsFlowPort);
                                return;
                            }
                        }

                        Complete();
                        return;
                    }
                }
            }

            Fail();
        }
    }
}
