// PORTED_CLASS: Models.Message.DeclineRequestUserClanMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class DeclineRequestUserClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringListProperty _targets = new StringListProperty("targets");

        // PORTED_RVA: 0x8b1ad60
        public DeclineRequestUserClanMessage(IEnumerable<string> targets)
            : base("decline_request_user_clan")
        {
            AddProperties();
            foreach (string target in targets)
            {
                _targets.Add(target);
            }
        }

        // PORTED_RVA: 0x8b1b0ac
        private void AddProperties()
        {
            _data.AddProperty(_targets);
        }
    }
}
