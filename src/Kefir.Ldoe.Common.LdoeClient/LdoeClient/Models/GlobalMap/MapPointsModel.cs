// PORTED_CLASS: LdoeClient.Models.GlobalMap.MapPointsModel
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.GlobalMap.Road;
using Models.Model.MapPoint;

namespace LdoeClient.Models.GlobalMap
{
    public class MapPointsModel : IMapPointsModel
    {
        private readonly IDictionary<string, IMapPointModel> _mapPoints = new Dictionary<string, IMapPointModel>();

        // PORTED_RVA: 0x8997bf8
        public MapPointsModel(
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IMapPointDescription> mapPointDescriptions,
            ISetNow now,
            IUserModel userModel)
        {
            foreach (var description in mapPointDescriptions)
            {
                var model = new MapPointModel(description, now, userModel);
                _mapPoints.Add(description.Id, model);
            }
        }

        // PORTED_RVA: 0x8998048
        public void MonoUpdate()
        {
            foreach (var mapPoint in _mapPoints.Values)
            {
                mapPoint.MonoUpdate();
            }
        }

        // PORTED_RVA: 0x89983d0
        public void UpdateModels(IModels<IMapPoint> mapPoints)
        {
            foreach (var mapPoint in _mapPoints.Values)
            {
                if (mapPoints.TryGetValue(mapPoint.Description.Id, out var serverModel))
                {
                    mapPoint.SetModel(serverModel);
                }
                else
                {
                    mapPoint.ClearModel();
                }
            }
        }

        // PORTED_RVA: 0x8998954
        public void UpdateRoad(IReadOnlyRoadModel road)
        {
            foreach (var mapPoint in _mapPoints.Values)
            {
                if (mapPoint.Contains(road))
                {
                    mapPoint.RemoveRoad(road);
                }
            }
            if (road.CurrentLocation != null)
            {
                _mapPoints[road.CurrentLocation.Id].AddCurrentRoad(road);
            }
            if (road.TargetLocation != null)
            {
                _mapPoints[road.TargetLocation.Id].AddTargetRoad(road);
            }
        }

        // PORTED_RVA: 0x8999168
        public void RemoveRoad(IRoadModel road)
        {
            foreach (var mapPoint in _mapPoints.Values)
            {
                if (mapPoint.Contains(road))
                {
                    mapPoint.RemoveRoad(road);
                }
            }
        }

        // PORTED_RVA: 0x8999568
        public bool TryGetValue(string mapPointId, out IMapPointModel model)
        {
            return _mapPoints.TryGetValue(mapPointId, out model);
        }

        // PORTED_RVA: 0x8999624
        public IEnumerator<IMapPointModel> GetEnumerator()
        {
            return _mapPoints.Values.GetEnumerator();
        }
    }
}
