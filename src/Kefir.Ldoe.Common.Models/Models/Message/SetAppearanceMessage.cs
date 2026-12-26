// PORTED_CLASS: Models.Message.SetAppearanceMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SetAppearanceMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _scheme = new StringProperty("scheme");
        private readonly StringDictionaryProperty _groups = new StringDictionaryProperty("groups");

        // PORTED_RVA: 0x8b21a90
        public SetAppearanceMessage(string scheme, IDictionary<string, string> groups)
            : base("set_appearance")
        {
            AddProperties();
            _scheme.Value = scheme;
            foreach (KeyValuePair<string, string> group in groups)
            {
                _groups[group.Key] = group.Value;
            }
        }

        // PORTED_RVA: 0x8b21e88
        private void AddProperties()
        {
            _data.AddProperty(_scheme);
            _data.AddProperty(_groups);
        }
    }
}
