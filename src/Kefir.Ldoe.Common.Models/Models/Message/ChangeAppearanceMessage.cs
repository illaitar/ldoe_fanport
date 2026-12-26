// PORTED_CLASS: Models.Message.ChangeAppearanceMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ChangeAppearanceMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _scheme = new StringProperty("scheme");
        private readonly StringDictionaryProperty _groups = new StringDictionaryProperty("groups");

        // PORTED_RVA: 0x8b1947c
        public ChangeAppearanceMessage(string scheme, IDictionary<string, string> groups)
            : base("change_appearance")
        {
            AddProperties();
            _scheme.Value = scheme;
            foreach (KeyValuePair<string, string> group in groups)
            {
                _groups[group.Key] = group.Value;
            }
        }

        // PORTED_RVA: 0x8b19874
        private void AddProperties()
        {
            _data.AddProperty(_scheme);
            _data.AddProperty(_groups);
        }
    }
}
