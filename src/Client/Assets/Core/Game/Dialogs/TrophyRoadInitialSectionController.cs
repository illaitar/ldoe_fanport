// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadInitialSectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadInitialSectionController : IController
    {
        private readonly ITrophyRoadModel _model;
        private readonly TrophyRoadDialogModel _dialogModel;

        // PORTED_RVA: 0x4da4110
        public TrophyRoadInitialSectionController(GameManager manager, TrophyRoadDialogModel dialogModel)
        {
            _model = manager.Player.TrophyRoad;
            _dialogModel = dialogModel;
        }

        // PORTED_RVA: 0x4da416c
        public void Activate()
        {
            _dialogModel.SectionSelection.Item = FindInitialSection();
        }

        // PORTED_RVA: 0x4da4618
        public void Deactivate()
        {
        }

        // PORTED_RVA: 0x4da41d4
        private ITrophyRoadSection FindInitialSection()
        {
            ITrophyRoadSection first = null;
            foreach (ITrophyRoadSection section in _model.Sections.Values)
            {
                if (section.TryGetActiveChapter(out _))
                {
                    return section;
                }

                first ??= section;
            }

            return first;
        }
    }
}
