// PORTED_CLASS: LdoeClient.Models.Builder.BuilderUiInputModel
using System;

namespace LdoeClient.Models.Builder
{
    public class BuilderUiInputModel : IBuilderUiInputModel
    {
        private string _category;
        private string _group;
        private int _room;

        // PORTED_RVA: 0x89f2428
        public event Action CategoryChanged;

        // PORTED_RVA: 0x89f2560
        public event Action GroupChanged;

        // PORTED_RVA: 0x89f2698
        public event Action RoomChanged;

        // PORTED_RVA: 0x89f2a84
        public string Category => _category;

        // PORTED_RVA: 0x89f2a8c
        public string Group => _group;

        // PORTED_RVA: 0x89f2a94
        public int Room => _room;

        // PORTED_RVA: 0x89f27d0
        public BuilderUiInputModel()
        {
            _room = -1;
            Clear();
        }

        // PORTED_RVA: 0x89f2848
        public void SetCategory(string value)
        {
            _category = value;
            if (_category == "skins")
            {
                InitSkinsCategory();
            }
            CategoryChanged?.Invoke();
            GroupChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f2994
        public void SetGroup(string value)
        {
            _group = value;
            if (_category == "skins")
            {
                InitSkinsCategory();
            }
            GroupChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f2a34
        public void SetRoom(int value)
        {
            _room = value;
            RoomChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f2a54
        public void SetRoomCount(int count)
        {
            if (count == 1 && _room != 0)
            {
                _room = 0;
                RoomChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89f27f4
        public void Clear()
        {
            _category = string.Empty;
            _group = string.Empty;
            _room = -1;
        }

        // PORTED_RVA: 0x89f2900
        private void InitSkinsCategory()
        {
            if (_group != "wall" && _group != "floor")
            {
                _group = "wall";
            }
        }
    }
}
