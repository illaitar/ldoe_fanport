// PORTED_CLASS: Models.AggroTop.AggroTop
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using Models.Utils.Heap;

namespace Models.AggroTop
{
    public class AggroTop : IAggroTop
    {
        private readonly IDictionary<IEntity, int> _aggro = new Dictionary<IEntity, int>();
        private readonly IHeap<IEntity> _heap;

        // PORTED_RVA: 0x8b096c4
        // PORTED_RVA: 0x8b097f0
        public AggroTop()
        {
            _heap = new BinarySetHeap<IEntity>((first, second) => _aggro[second] - _aggro[first]);
        }
    }
}
