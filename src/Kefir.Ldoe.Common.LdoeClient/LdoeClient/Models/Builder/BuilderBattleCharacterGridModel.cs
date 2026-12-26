// PORTED_CLASS: LdoeClient.Models.Builder.BuilderBattleCharacterGridModel
using System.Collections.Generic;
using Models.Maths;

namespace LdoeClient.Models.Builder
{
    public class BuilderBattleCharacterGridModel
    {
        private readonly int _width;
        private readonly int _height;
        private readonly Dictionary<int, int> _counters;

        // PORTED_RVA: 0x89e5590
        public BuilderBattleCharacterGridModel(int width, int height)
        {
            _counters = new Dictionary<int, int>();
            _width = width;
            _height = height;
        }

        // PORTED_RVA: 0x89e5630
        public void Add(int x, int y)
        {
            int index = GetIndex(x, y);
            if (_counters.ContainsKey(index))
            {
                _counters[index] = _counters[index] + 1;
            }
            else
            {
                _counters[index] = 1;
            }
        }

        // PORTED_RVA: 0x89e5708
        public void Remove(int x, int y)
        {
            int index = GetIndex(x, y);
            if (!_counters.ContainsKey(index))
            {
                return;
            }
            int count = _counters[index] - 1;
            if (count == 0)
            {
                _counters.Remove(index);
            }
            else
            {
                _counters[index] = count;
            }
        }

        // PORTED_RVA: 0x89e56fc
        private int GetIndex(int x, int y)
        {
            return x + _width * y;
        }

        // PORTED_RVA: 0x89e5814
        public bool IsFree(int x, int y, Int2 size)
        {
            if (!IsInsideGrid(x, y) || !IsInsideGrid(x + size.x - 1, y + size.y - 1))
            {
                return false;
            }
            for (int dy = 0; dy < size.y; dy++)
            {
                for (int dx = 0; dx < size.x; dx++)
                {
                    if (_counters.ContainsKey(GetIndex(x + dx, y + dy)))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x89e593c
        private bool IsInsideGrid(int x, int y)
        {
            return x >= 0 && y >= 0 && x < _width && y < _height;
        }

        // PORTED_RVA: 0x89e5970
        public void Clear()
        {
            _counters.Clear();
        }
    }
}
