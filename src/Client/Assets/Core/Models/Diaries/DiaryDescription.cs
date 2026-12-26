// PORTED_CLASS: Assets.Core.Models.Diaries.DiaryDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Diaries
{
    public class DiaryDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly string _intDataItemId;
        private readonly int _maxValue;

        // PORTED_RVA: 0x5e1ed20
        public int Count { get; }

        // PORTED_RVA: 0x5e1ed28
        public DiaryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _intDataItemId = descrNode.GetString("property", string.Empty);
            Count = descrNode.GetInt("count", 0);
            _maxValue = ~(-1 << Count);
        }

        // PORTED_RVA: 0x5e1ee40
        public void UnlockNote(Player player, int index)
        {
            if (index >= Count)
            {
                return;
            }
            var item = player.IntDataItems.GetItem(_intDataItemId, 0);
            item.SetValue(item.GetValue() | (1 << index));
        }

        // PORTED_RVA: 0x5e1ef14
        public int UnlockNoteCount(Player player)
        {
            int val = player.IntDataItems.GetItem(_intDataItemId, 0).GetValue();
            int result = 0;
            for (int i = 0; i < Count; i++)
            {
                if ((val & (1 << i)) != 0)
                {
                    result++;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5e1f000
        public bool IsNoteUnlocked(Player player, int index)
        {
            return (player.IntDataItems.GetItem(_intDataItemId, 0).GetValue() & (1 << index)) != 0;
        }

        // PORTED_RVA: 0x5e1f08c
        public void Clear(Player player)
        {
            player.IntDataItems.GetItem(_intDataItemId, 0).SetValue(0);
        }

        // PORTED_RVA: 0x5e1ef04
        private bool CheckCount(int index)
        {
            return index < Count;
        }

        // PORTED_RVA: 0x5e1f110
        public bool CheckComplite(Player player)
        {
            return player.IntDataItems.GetItem(_intDataItemId, 0).GetValue() == _maxValue;
        }

        // PORTED_RVA: 0x5e1f194
        public int GetUnlockedNote(Player player)
        {
            return player.IntDataItems.GetItem(_intDataItemId, 0).GetValue();
        }

        // PORTED_RVA: 0x5e1f20c
        public void AddOnChange(Player player, Action<int, int> onChange)
        {
            player.IntDataItems.GetItem(_intDataItemId, 0).OnChange += onChange;
        }

        // PORTED_RVA: 0x5e1f29c
        public void RemoveOnChange(Player player, Action<int, int> onChange)
        {
            player.IntDataItems.GetItem(_intDataItemId, 0).OnChange -= onChange;
        }

        // PORTED_RVA: 0x5e1f32c
        public bool ExistsUnlockedNotes(Player player)
        {
            return GetUnlockedNote(player) != 0;
        }
    }
}
