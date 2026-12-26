// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.PlayerNameLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class PlayerNameLabel : ILabel
    {
        // PORTED_RVA: 0x4671488
        public PlayerNameLabel(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x4671490
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return entity.Context.Player.Name;
        }
    }
}
