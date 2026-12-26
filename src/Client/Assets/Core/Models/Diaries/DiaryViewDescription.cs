// PORTED_CLASS: Assets.Core.Models.Diaries.DiaryViewDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Client.Models.References;
using Core.Models.Builder.Grid;
using Extensions;
using Utils;

namespace Assets.Core.Models.Diaries
{
    public class DiaryViewDescription : global::Assets.Core.Models.Description.Description
    {
        private const string DiaryKey = "diary_";
        private readonly string _playerPrefsKey;

        // PORTED_RVA: 0x5e1f344
        public string DiaryName { get; }

        // PORTED_RVA: 0x5e1f34c
        public int Count { get; }

        // PORTED_RVA: 0x5e1f354
        public string CompleteNotifyDialogHeader { get; }

        // PORTED_RVA: 0x5e1f35c
        public string CompleteNotifyDialogText { get; }

        // PORTED_RVA: 0x5e1f364
        public List<Tuple<string, string>> Notes { get; }

        // PORTED_RVA: 0x5e1f36c
        public DiaryViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DiaryName = descrNode.GetString("diary_name", string.Empty);
            Count = descrNode.GetInt("note_count", 0);
            CompleteNotifyDialogHeader = descrNode.GetString("complete_notify_dialog_header", string.Empty);
            CompleteNotifyDialogText = descrNode.GetString("complete_notify_dialog_text", string.Empty);
            IDictionary<string, object> notesNode = descrNode.GetNode("notes");
            Notes = new List<Tuple<string, string>>(Count);
            for (int i = 0; i < Count; i++)
            {
                IDictionary<string, object> noteNode = notesNode.GetNode(BuilderGridModel.Digits[i]);
                Notes.Add(new Tuple<string, string>(noteNode.GetString("caption", string.Empty), noteNode.GetString("description", string.Empty)));
            }
            _playerPrefsKey = DiaryKey + Id;
        }

        // PORTED_RVA: 0x5e1f714
        public void ViewNote(int index)
        {
            if (index >= Count)
            {
                return;
            }
            int current = LdoePlayerPrefs.GetInt(_playerPrefsKey, 0);
            LdoePlayerPrefs.SetInt(_playerPrefsKey, current | (1 << index));
        }

        // PORTED_RVA: 0x5e1f7ac
        private bool CheckCount(int index)
        {
            return index < Count;
        }

        // PORTED_RVA: 0x5e1f7bc
        public bool IsNoteViewed(int index)
        {
            return (LdoePlayerPrefs.GetInt(_playerPrefsKey, 0) & (1 << index)) != 0;
        }

        // PORTED_RVA: 0x5e1f834
        public bool ExistsUnwatchNotes(Player player)
        {
            int viewed = LdoePlayerPrefs.GetInt(_playerPrefsKey, 0);
            int unlocked = References.Instance.Diaries[Id].GetUnlockedNote(player);
            return viewed != unlocked;
        }

        // PORTED_RVA: 0x5e1f920
        public int UnwatchNotesCount(Player player)
        {
            int viewed = LdoePlayerPrefs.GetInt(_playerPrefsKey, 0);
            int unlocked = References.Instance.Diaries[Id].GetUnlockedNote(player);
            int diff = unlocked ^ viewed;
            int result = 0;
            for (int i = 0; i < Count; i++)
            {
                if ((diff & (1 << i)) != 0)
                {
                    result++;
                }
            }
            return result;
        }
    }
}
