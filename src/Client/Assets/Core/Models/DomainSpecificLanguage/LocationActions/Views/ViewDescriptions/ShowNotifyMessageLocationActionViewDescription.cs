// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ShowNotifyMessageLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ShowNotifyMessageLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        private readonly string _header;
        private readonly string _text;

        // PORTED_RVA: 0x466d6c0
        public string Header => _header;

        // PORTED_RVA: 0x466d6c8
        public string Text => _text;

        // PORTED_RVA: 0x466d6d0
        public ShowNotifyMessageLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _header = descrNode.GetString("header", string.Empty);
            _text = descrNode.GetString("text", string.Empty);
        }
    }
}
