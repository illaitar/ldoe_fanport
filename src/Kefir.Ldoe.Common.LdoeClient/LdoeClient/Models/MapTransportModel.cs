// PORTED_CLASS: LdoeClient.Models.MapTransportModel
using Framework.Legacy.Ecs.Entity;
using Models.Model.MapTransport;

namespace LdoeClient.Models
{
    public class MapTransportModel
    {
        private readonly IEntity _tempEntity;
        private readonly IMapTransportDescription _transportDescription;

        // PORTED_RVA: 0x89475b0
        public IMapTransportDescription Description => _transportDescription;

        // PORTED_RVA: 0x89473fc
        public MapTransportModel(IEntity tempEntity, IMapTransportDescription transportDescription)
        {
            _tempEntity = tempEntity;
            _transportDescription = transportDescription;
        }

        // PORTED_RVA: 0x8947440
        public long CalculateTime(float distance)
        {
            return _transportDescription.CalculateTime(_tempEntity, distance);
        }

        // PORTED_RVA: 0x89474fc
        public long CalculateResourceCost(float time)
        {
            return _transportDescription.CalculateResourceCost(time);
        }
    }
}
