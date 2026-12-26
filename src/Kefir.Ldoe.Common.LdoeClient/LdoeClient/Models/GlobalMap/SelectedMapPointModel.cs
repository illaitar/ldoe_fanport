// PORTED_CLASS: LdoeClient.Models.GlobalMap.SelectedMapPointModel
using System;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.References;
using Models.Model.MapPoint;

namespace LdoeClient.Models.GlobalMap
{
    public class SelectedMapPointModel : ISelectedMapPointModel
    {
#pragma warning disable 0649
        private Action MapPointChanged;
#pragma warning restore 0649
        private readonly IReadOnlyCollection<IMapPointDescription> _mapPoints;
        private string _mapPoint;

        // PORTED_RVA: 0x899986c
        public IMapPointDescription MapPointDescription => _mapPoint != null ? _mapPoints[_mapPoint] : null;

        // PORTED_RVA: 0x899992c
        public string MapPoint => _mapPoint;

        // PORTED_RVA: 0x8999934
        public bool IsSelected => _mapPoint != null;

        // PORTED_RVA: 0x899973c
        public SelectedMapPointModel(IReferences references)
        {
            _mapPoints = references.Get<IMapPointDescription>("map_points");
        }

        // PORTED_RVA: 0x8999834
        public void SelectMapPoint(string mapPoint)
        {
            _mapPoint = mapPoint;
            MapPointChanged?.Invoke();
        }
    }
}
