// PORTED_CLASS: Assets.Core.Models.QuestsNew.QuestViewOrder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.QuestsNew.View;

namespace Assets.Core.Models.QuestsNew
{
    public static class QuestViewOrder
    {
        // PORTED_RVA: 0x5c593cc
        public static int Compare(IQuestViewDescription first, IQuestViewDescription second)
        {
            int result = GetPriority(first.ViewType).CompareTo(GetPriority(second.ViewType));
            if (result == 0)
            {
                return first.GetSortOrder().CompareTo(second.GetSortOrder());
            }
            return result;
        }

        // PORTED_RVA: 0x5c595f0
        private static int GetPriority(QuestViewType viewType)
        {
            switch (viewType)
            {
                case QuestViewType.Daily:
                    return 0;
                case QuestViewType.Main:
                    return 1;
                case QuestViewType.Side:
                    return 2;
                default:
                    return int.MaxValue;
            }
        }
    }
}
