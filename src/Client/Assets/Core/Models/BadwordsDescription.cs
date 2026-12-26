// PORTED_CLASS: Assets.Core.Models.BadwordsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models
{
    public class BadwordsDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly string _regexp;

        // PORTED_RVA: 0x5b6b3a4
        public string Regexp => _regexp;

        // PORTED_RVA: 0x5b6b304
        public BadwordsDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _regexp = descrNode.GetString("regexp", "");
        }
    }
}
