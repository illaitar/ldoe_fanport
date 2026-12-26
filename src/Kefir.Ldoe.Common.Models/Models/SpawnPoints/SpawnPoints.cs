// PORTED_CLASS: Models.SpawnPoints.SpawnPoints
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.Position;

namespace Models.SpawnPoints
{
    public class SpawnPoints : Framework.Legacy.Ecs.Model.Model, ISpawnPoints, IModel, IProperty, IIdentified
    {
        private readonly IList<IPositionDescription> _positions = new List<IPositionDescription>();
        private readonly IDictionary<IPositionDescription, int> _positionsCache = new Dictionary<IPositionDescription, int>();
        private readonly IDictionary<IPositionDescription, int> _counters = new Dictionary<IPositionDescription, int>();

        // PORTED_RVA: 0x8aebd18
        public SpawnPoints(string id, IEntity entity)
            : base(id, entity)
        {
        }
    }
}
