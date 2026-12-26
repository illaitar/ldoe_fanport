// PORTED_CLASS: LdoeClient.Models.MapTransportsModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using Models.Model.MapTransport;

namespace LdoeClient.Models
{
    public class MapTransportsModel
    {
        private readonly Dictionary<string, MapTransportModel> _mapTransportModels = new Dictionary<string, MapTransportModel>();

        // PORTED_RVA: 0x89475b8
        public MapTransportsModel(IEntity entity, Framework.Legacy.Core.Collection.IReadOnlyCollection<IMapTransportDescription> mapTransports)
        {
            foreach (var transport in mapTransports)
            {
                _mapTransportModels.Add(transport.Id, new MapTransportModel(entity, transport));
            }
        }

        // PORTED_RVA: 0x89479ac
        public MapTransportModel GetMapTransportModel(string id)
        {
            return _mapTransportModels[id];
        }
    }
}
