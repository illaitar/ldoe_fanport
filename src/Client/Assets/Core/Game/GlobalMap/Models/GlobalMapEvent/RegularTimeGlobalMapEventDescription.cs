// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.RegularTimeGlobalMapEventDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public sealed class RegularTimeGlobalMapEventDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapEventDescription
    {
        private readonly int _eventTime;

        // PORTED_RVA: 0x484d45c
        public RegularTimeGlobalMapEventDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _eventTime = descrNode.GetInt("event_time", 0);
        }

        // PORTED_RVA: 0x484d4d8
        public override global::System.Collections.Generic.IList<int> GetPossiblePoints(global::Assets.Core.Models.Entity.IEntity player)
        {
            global::System.Collections.Generic.List<int> result = new global::System.Collections.Generic.List<int>();
            long currentEnergy = GetEnergyResource(player).Amount;
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement movement = player.Get<global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement>("global_map");
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription globalMapDescription = movement.GlobalMapDescription;
            double maxDist = globalMapDescription.SecondsPerEnergy.Generate(player, null) * (double)globalMapDescription.MaxSpeed * (double)(float)currentEnergy;
            global::UnityEngine.Vector2 playerPos = movement.MapPoints.GetPosition(player.Context.References, movement.GlobalMapPointId);
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription mapPoints = player.Context.References.GlobalMaps[globalMapDescription.Id].MapPoints;
            foreach (int pointId in movement.MapPoints.GetFreePoints(PointsGroup))
            {
                if (movement.MapPoints.CheckEnable(pointId))
                {
                    float dist = global::UnityEngine.Vector2.Distance(playerPos, mapPoints.Points[pointId]);
                    if (dist > 0f && (double)dist <= maxDist)
                    {
                        result.Add(pointId);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x484dcbc
        public override double CalculateEventTime(global::Assets.Core.Models.Entity.IEntity player, int eventPointId)
        {
            return _eventTime;
        }

        // PORTED_RVA: 0x484dab8
        private static global::Framework.Legacy.Ecs.Resource.IResource GetEnergyResource(global::Assets.Core.Models.Entity.IEntity entity)
        {
            return ((global::Assets.Core.Models.Users.Player)entity).Context.SyncModels.UserModel.Resources["energy"];
        }
    }
}
