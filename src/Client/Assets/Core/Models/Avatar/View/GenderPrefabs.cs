// PORTED_CLASS: Assets.Core.Models.Avatar.View.GenderPrefabs
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class GenderPrefabs : List<string>
    {
        // PORTED_RVA: 0x5f3ec7c
        public GenderPrefabs(IDictionary<string, object> descrNode)
        {
            if (descrNode.Count == 0)
            {
                return;
            }
            Add(descrNode.GetString("man", string.Empty));
            string woman = descrNode.GetString("woman", string.Empty);
            if (string.IsNullOrEmpty(woman))
            {
                woman = this[0];
            }
            Add(woman);
        }
    }
}
