// PORTED_CLASS: Models.Message.TakeAutopassRewardsMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class TakeAutopassRewardsMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringSetProperty _ignored = new StringSetProperty("ignored_items");

        // PORTED_RVA: 0x8b22e1c
        public TakeAutopassRewardsMessage(IEnumerable<string> ignored) : base("take_autopass_rewards")
        {
            AddProperties();
            foreach (string item in ignored)
            {
                _ignored.Add(item);
            }
        }

        // PORTED_RVA: 0x8b23168
        private void AddProperties()
        {
            _data.AddProperty(_ignored);
        }
    }
}
