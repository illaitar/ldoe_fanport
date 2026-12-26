// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestsListItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class QuestsListItemController : ControllerBase
    {
        [Space]
        public GameObject Root;
        [Space]
        public Image CheckMark;
        public CustomText Message;
        public CustomText Description;

        // PORTED_RVA: 0x4f76ad4
        public void Init(GameManager manager, QuestViewDescription quest, Arguments arguments)
        {
            Root.SetSafeActive(true);
            CheckMark.enabled = manager.References.Requirements[quest.RequirementId].Requirement.Check(manager.Player, arguments);
            Message.text = LocalizationManager.GetTermTranslation(quest.Message2, true, 0, true, false, null, null, true);
            Description.SetText(LocalizationManager.GetTermTranslation(quest.Description, true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x4f76fc8
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4f76fcc
        public QuestsListItemController()
        {
        }
    }
}
