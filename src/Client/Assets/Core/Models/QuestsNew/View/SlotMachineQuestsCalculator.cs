// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.SlotMachineQuestsCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;

namespace Assets.Core.Models.QuestsNew.View
{
    public class SlotMachineQuestsCalculator : LocationQuestsCalculator
    {
        // PORTED_RVA: 0x5c6c6b0
        public override bool IsAppropriate(IQuestInfo questInfo, GameManager manager)
        {
            return base.IsAppropriate(questInfo, manager) &&
                (questInfo.Description.DisplayOptions & QuestViewDisplayOptions.ShowInSlotMachine) != 0;
        }

        // PORTED_RVA: 0x5c6c7e8
        public SlotMachineQuestsCalculator()
        {
        }
    }
}
