// PORTED_CLASS: LdoeClient.Models.Battle.Business.BusinessMinimapModel
using System;
using System.Collections.Generic;

namespace LdoeClient.Models.Battle.Business
{
    public class BusinessMinimapModel : IBusinessMinimapModel
    {
        private readonly HashSet<string> _highlightedIcons = new HashSet<string>();

        // PORTED_RVA: 0x8a5aaf4
        // PORTED_RVA: 0x8a5aba4
        public event Action<BusinessMinimapIconType, string> IconHighlighted;

        // PORTED_RVA: 0x8a5ac54
        // PORTED_RVA: 0x8a5ad04
        public event Action<BusinessMinimapIconType, string> IconCleared;

        // PORTED_RVA: 0x8a5b2b0
        public IReadOnlyCollection<string> Keys => _highlightedIcons;

        // PORTED_RVA: 0x8a5a7c4
        public void HighlightIcon(BusinessMinimapIconType type, string id)
        {
            if (_highlightedIcons.Add(GetMinimapIconPrefix(type) + id))
            {
                IconHighlighted?.Invoke(type, id);
            }
        }

        // PORTED_RVA: 0x8a5ae94
        public void ClearIcon(BusinessMinimapIconType type, string id)
        {
            if (_highlightedIcons.Remove(GetMinimapIconPrefix(type) + id))
            {
                IconCleared?.Invoke(type, id);
            }
        }

        // PORTED_RVA: 0x8a5af44
        public bool IsHighlighted(BusinessMinimapIconType type, string id)
        {
            return _highlightedIcons.Contains(GetMinimapIconPrefix(type) + id);
        }

        // PORTED_RVA: 0x8a5adb4
        private static string GetMinimapIconPrefix(BusinessMinimapIconType type)
        {
            switch (type)
            {
                case BusinessMinimapIconType.Metro:
                    return "metro_";
                case BusinessMinimapIconType.Workbench:
                    return "workbench_";
                case BusinessMinimapIconType.Squad:
                    return "squad_";
                case BusinessMinimapIconType.Stall:
                    return "stall_";
                case BusinessMinimapIconType.Bike:
                    return "bike_";
                case BusinessMinimapIconType.RentingOut:
                    return "renting_out_";
                case BusinessMinimapIconType.Pvp:
                    return "pvp_";
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        // PORTED_RVA: 0x8a5afc0
        public void SetKeys(IReadOnlyCollection<string> keys)
        {
            _highlightedIcons.Clear();
            foreach (string key in keys)
            {
                _highlightedIcons.Add(key);
            }
        }

        // PORTED_RVA: 0x8a5b2b8
        public BusinessMinimapModel()
        {
        }
    }
}
