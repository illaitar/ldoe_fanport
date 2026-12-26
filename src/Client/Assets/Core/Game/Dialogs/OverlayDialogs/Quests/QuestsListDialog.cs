// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestsListDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Content;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class QuestsListDialog : ModalDialogController
    {
        [Space]
        public RectTransform LayoutTransform;
        public ContentSizeFitter ContentSize;
        [Space]
        public CustomText Caption;
        [Space]
        public List<QuestsListItemController> Quests;

        // PORTED_RVA: 0x4f76118
        public void Setup(string questNoteStackId)
        {
            ContentView contentView = _manager.References.ContentViews[questNoteStackId];
            string questContentId = contentView.ParamsNode.GetString("quest_content_id", string.Empty);
            ContentView questContentView = _manager.References.ContentViews[questContentId];
            QuestsViewDescription questsViewDescription = new QuestsViewDescription(questContentView.ParamsNode);
            int index = 0;
            foreach (KeyValuePair<string, QuestViewDescription> kvp in questsViewDescription.Quests)
            {
                if (_manager.Player.Resources[kvp.Key].GetAmount() > 0d)
                {
                    Quests[index].Init(_manager, kvp.Value, null);
                    index++;
                }
            }

            for (; index < Quests.Count; index++)
            {
                Quests[index].Root.SetSafeActive(false);
            }

            Caption.text = LocalizationManager.GetTermTranslation(contentView.Name, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4f76d2c
        protected override void OnShow()
        {
            base.OnShow();
            UpdateLayout();
        }

        // PORTED_RVA: 0x4f76d48
        private void UpdateLayout()
        {
            ContentSize.enabled = true;
            ContentSize.SetLayoutVertical();
            LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
        }

        // PORTED_RVA: 0x4f76dd4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f76de4
        public override void Dispose()
        {
            foreach (QuestsListItemController quest in Quests)
            {
                quest.Dispose();
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4f76f2c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f76fc0
        public QuestsListDialog()
        {
        }
    }
}
