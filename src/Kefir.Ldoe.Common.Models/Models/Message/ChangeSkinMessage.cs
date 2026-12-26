// PORTED_CLASS: Models.Message.ChangeSkinMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ChangeSkinMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringDictionaryProperty _groups = new StringDictionaryProperty("groups");

        // PORTED_RVA: 0x8b19938
        public ChangeSkinMessage(IDictionary<string, string> groups)
            : base("change_skin")
        {
            AddProperties();
            foreach (KeyValuePair<string, string> group in groups)
            {
                _groups[group.Key] = group.Value;
            }
        }

        // PORTED_RVA: 0x8b19ca8
        private void AddProperties()
        {
            _data.AddProperty(_groups);
        }
    }
}
