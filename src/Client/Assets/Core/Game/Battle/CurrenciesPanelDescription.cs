// PORTED_CLASS: Assets.Core.Game.Battle.CurrenciesPanelDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public sealed class CurrenciesPanelDescription
    {
        public IList<CurrenciesUiPanelItemDescription> ResourcesToShow { get; }

        // PORTED_RVA: 0x4a33804
        public CurrenciesPanelDescription(IDictionary<string, object> descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("resources");
            ResourcesToShow = new List<CurrenciesUiPanelItemDescription>(nodeList.Count);
            for (int i = 0; i < nodeList.Count; i++)
            {
                ResourcesToShow.Add(new CurrenciesUiPanelItemDescription(nodeList[i]));
            }
        }
    }
}
