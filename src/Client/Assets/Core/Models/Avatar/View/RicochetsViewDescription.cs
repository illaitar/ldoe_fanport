// PORTED_CLASS: Assets.Core.Models.Avatar.View.RicochetsViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class RicochetsViewDescription : IRicochetsViewDescription
    {
        private readonly Descriptions<RicochetViewDescription> _ricochetsVariants;

        // PORTED_RVA: 0x5f41930
        public bool Enabled => true;

        // PORTED_RVA: 0x5f41938
        public RicochetsViewDescription(IDictionary<string, object> descrNode)
        {
            _ricochetsVariants = new Descriptions<RicochetViewDescription>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("ricochets_variants"))
            {
                _ricochetsVariants.Add(pair.Key, new RicochetViewDescription((IDictionary<string, object>)pair.Value));
            }
        }

        // PORTED_RVA: 0x5f41d28
        public bool TryGetRicochetView(string ricochetType, out RicochetViewDescription ricochetView)
        {
            return _ricochetsVariants.TryGetValue(ricochetType, out ricochetView);
        }
    }
}
