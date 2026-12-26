// PORTED_CLASS: LocalPackages.Producer.Tasks.SpawnTransportTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class SpawnTransportTask : ProducerTask<SpawnTransportTaskDescription>
    {
        // PORTED_RVA: 0x48dd564
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48dd504
        public SpawnTransportTask(SpawnTransportTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x48dd56c
        protected override void OnStart()
        {
            LocationModel location = Context.Location;
            if (location == null)
            {
                Fail();
                return;
            }

            string triggerKey = "producer_spawn_transport." + RuntimeProducer?.Id + "." + Description.Id;
            if (!Description.OncePerLocation || !location.CheckTrigger(triggerKey))
            {
                var node = new Dictionary<string, object>(Description.Node);
                node["position"] = new List<float>
                {
                    Description.Position.x,
                    Description.Position.y,
                    Description.Position.z
                };
                node["rotation"] = new List<float>
                {
                    0f,
                    Description.Rotation,
                    0f
                };

                var rewardNode = new Dictionary<string, object>
                {
                    ["type"] = "spawn_transport",
                    ["transport"] = Description.Transport,
                    ["node"] = node,
                    ["relative_to_point_of_interest_id"] = Description.PoiId ?? string.Empty
                };

                if (!string.IsNullOrEmpty(Description.LocationObjectId))
                {
                    rewardNode["location_object_id"] = Description.LocationObjectId;
                }

                IReward reward = FactoryManager.Factory.Build<IReward>("spawn_transport", new object[] { rewardNode });
                reward.Award(location, Context.Arguments);

                if (Description.OncePerLocation)
                {
                    location.SetTrigger(triggerKey, true);
                }
            }

            Complete();
        }
    }
}
