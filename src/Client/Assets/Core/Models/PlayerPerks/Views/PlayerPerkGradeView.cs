// PORTED_CLASS: Assets.Core.Models.PlayerPerks.Views.PlayerPerkGradeView
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.PlayerPerks.Views
{
    public class PlayerPerkGradeView
    {
        // PORTED_RVA: 0x5c99b98
        public string Caption { get; private set; }

        // PORTED_RVA: 0x5c99ba8
        public string Description { get; private set; }

        // PORTED_RVA: 0x5c99bb8
        public object[] DescriptionAmounts { get; private set; }

        // PORTED_RVA: 0x5c99bc8
        public PlayerPerkGradeView(IDictionary<string, object> node)
        {
            Caption = node.GetString("caption", string.Empty);
            Description = node.GetString("description", string.Empty);
            DescriptionAmounts = node.GetObjectList("description_amounts").ToArray();
        }
    }
}
