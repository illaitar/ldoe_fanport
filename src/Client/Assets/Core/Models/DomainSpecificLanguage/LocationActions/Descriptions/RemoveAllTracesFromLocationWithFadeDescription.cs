// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RemoveAllTracesFromLocationWithFadeDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Client.Game.Battle.Location.Roads;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RemoveAllTracesFromLocationWithFadeDescription : LocationActionDescriptionBase
    {
        public IAmount FadeDuration
        {
            // PORTED_RVA: 0x45e1d1c
            get;
        }

        public byte TracesChannelMask
        {
            // PORTED_RVA: 0x45e1d24
            get;
        }

        // PORTED_RVA: 0x45e1d2c
        public RemoveAllTracesFromLocationWithFadeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FadeDuration = BuildTypedDescription<IAmount>(descrNode.GetValue("fade_duration", 1));
            TracesChannelMask = RoadsHelper.ConvertStringToByteMask(descrNode.GetString("traces_channel_mask", string.Empty));
        }
    }
}
