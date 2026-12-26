// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.RegularGlobalMapEventDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public sealed class RegularGlobalMapEventDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventDescription
    {
        private readonly int _eventEnergyEps;
        private readonly int _eventMinTime;
        private readonly global::Assets.Core.Models.Tuple.CustomTuple<float, float> _eventEasyRange;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _maxEnergyPercent;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _easyMaxEnergyPercent;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _easyRequirement;

        // PORTED_RVA: 0x484bbb0
        public RegularGlobalMapEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _eventEnergyEps = descrNode.GetInt("event_energy_eps", 0);
            _eventMinTime = descrNode.GetInt("event_min_time", 0);
            global::System.Collections.Generic.List<float> easyRangeList = descrNode.GetFloatList("event_easy_range");
            _eventEasyRange = new global::Assets.Core.Models.Tuple.CustomTuple<float, float>(easyRangeList[0], easyRangeList[1]);
            _maxEnergyPercent = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(descrNode.GetValue("max_energy_percent", (object)0));
            _easyMaxEnergyPercent = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(descrNode.GetValue("easy_max_energy_percent", (object)0));
            _easyRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.GetNode("easy_requirement"));
        }

        // PORTED_RVA: 0x484bf68
        public override bool Check(global::Assets.Core.Models.Entity.IEntity player)
        {
            global::Framework.Legacy.Resource.Renewable.RenewableResource energy = GetEnergyResource(player);
            float proportion = (float)energy.Amount / (float)energy.Description.Maximum;
            return base.Check(player) && CheckEnergyProportion(player, proportion);
        }

        // PORTED_RVA: 0x484c2d4
        private bool CheckEnergyProportion(global::Assets.Core.Models.Entity.IEntity player, float energyProportion)
        {
            if (_easyRequirement.Check(player, null))
            {
                return (double)energyProportion <= _easyMaxEnergyPercent.Generate(player, null);
            }
            return (double)energyProportion <= _maxEnergyPercent.Generate(player, null);
        }

        // PORTED_RVA: 0x484c460
        public override global::System.Collections.Generic.IList<int> GetPossiblePoints(global::Assets.Core.Models.Entity.IEntity player)
        {
            global::System.Collections.Generic.List<int> result = new global::System.Collections.Generic.List<int>();
            global::Framework.Legacy.Resource.Renewable.RenewableResource energy = GetEnergyResource(player);
            long currentEnergy = energy.Amount;
            long maxEnergy = energy.Description.Maximum;
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement movement = player.Get<global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement>("global_map");
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription globalMapDescription = movement.GlobalMapDescription;
            double distPerEnergy = globalMapDescription.SecondsPerEnergy.Generate(player, null) * (double)globalMapDescription.MaxSpeed;
            bool isEasy = _easyRequirement.Check(player, null);
            double minDist = isEasy ? 0.0 : distPerEnergy * (double)((float)currentEnergy + (float)_eventEnergyEps);
            double maxDist = distPerEnergy * (double)(isEasy ? (float)currentEnergy : (float)maxEnergy);
            global::UnityEngine.Vector2 playerPos = movement.MapPoints.GetPosition(player.Context.References, movement.GlobalMapPointId);
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription mapPoints = player.Context.References.GlobalMaps[globalMapDescription.Id].MapPoints;
            foreach (int pointId in movement.MapPoints.GetFreePoints(PointsGroup))
            {
                if (movement.MapPoints.CheckEnable(pointId))
                {
                    float dist = global::UnityEngine.Vector2.Distance(playerPos, mapPoints.Points[pointId]);
                    if ((double)dist >= minDist && (double)dist <= maxDist)
                    {
                        result.Add(pointId);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x484cb04
        public override double CalculateEventTime(global::Assets.Core.Models.Entity.IEntity player, int eventPointId)
        {
            double now = player.Context.TsNow.Now;
            global::Framework.Legacy.Resource.Renewable.RenewableResource energy = GetEnergyResource(player);
            long currentEnergy = energy.Amount;
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement movement = player.Get<global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement>("global_map");
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription globalMapDescription = movement.GlobalMapDescription;
            double distPerEnergy = globalMapDescription.SecondsPerEnergy.Generate(player, null) * (double)globalMapDescription.MaxSpeed;
            double minSpeed = globalMapDescription.MinSpeed.Generate(player, null);
            float maxSpeed = globalMapDescription.MaxSpeed;
            global::UnityEngine.Vector2 playerPos = movement.MapPoints.GetPosition(player.Context.References, movement.GlobalMapPointId);
            global::UnityEngine.Vector2 eventPos = player.Context.References.GlobalMaps[globalMapDescription.Id].MapPoints.Points[eventPointId];
            float dist = global::UnityEngine.Vector2.Distance(playerPos, eventPos);
            long requiredEnergy = (long)global::System.Math.Floor((double)dist / distPerEnergy);
            if (_easyRequirement.Check(player, null))
            {
                return (double)(dist * global::UnityEngine.Random.Range(_eventEasyRange.Item1, _eventEasyRange.Item2)) / minSpeed;
            }
            double mixTime = global::System.Math.Min(
                (distPerEnergy * (double)(currentEnergy + _eventEnergyEps)) / (double)maxSpeed + (distPerEnergy * (double)(requiredEnergy - currentEnergy)) / minSpeed,
                (double)dist / minSpeed);
            double minTime = global::System.Math.Max((double)dist / (double)maxSpeed, (double)_eventMinTime);
            double maxTime = global::System.Math.Min(TsAtAmount((global::Assets.Core.Models.Users.Player)player, energy, requiredEnergy) - now, mixTime);
            if (maxTime < minTime)
            {
                return 0.0;
            }
            return minTime + (double)global::UnityEngine.Random.Range(0f, (float)(maxTime - minTime));
        }

        // PORTED_RVA: 0x484d1e8
        private static double TsAtAmount(global::Assets.Core.Models.Users.Player player, global::Framework.Legacy.Resource.Renewable.RenewableResource resource, long targetResourceAmount)
        {
            double nowMs = player.Context.SyncUserNow.Get;
            long current = resource.Amount;
            long target = global::System.Math.Min(targetResourceAmount, resource.Description.Maximum);
            if (target <= current)
            {
                return (double)(long)nowMs * 0.001;
            }
            return (double)(resource.Ts + resource.Description.RecoveryTime * (target - current)) * 0.001;
        }

        // PORTED_RVA: 0x484c088
        private static global::Framework.Legacy.Resource.Renewable.RenewableResource GetEnergyResource(global::Assets.Core.Models.Entity.IEntity entity)
        {
            return (global::Framework.Legacy.Resource.Renewable.RenewableResource)((global::Assets.Core.Models.Users.Player)entity).Context.SyncModels.UserModel.Resources["energy"];
        }
    }
}
