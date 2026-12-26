// PORTED_CLASS: Models.EntityGroups.EntityGroups
using System.Collections.Generic;
using Models.EntityGroup;
using Models.Model.EntityGroup;

namespace Models.EntityGroups
{
    public class EntityGroups : IEntityGroups
    {
        private readonly IDictionary<IEntityGroupDescription, IEntityGroup> _groups = new Dictionary<IEntityGroupDescription, IEntityGroup>();

        // PORTED_RVA: 0x8c15fd4
        public EntityGroups()
        {
        }
    }
}
