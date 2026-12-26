// PORTED_CLASS: Assets.Core.Models.Placement.PlaceSelection
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Placement
{
    public static class PlaceSelection
    {
        // PORTED_RVA: 0x5caa288
        public static void Pick(int placesCount, int count, Random random, List<int> selected)
        {
            if (selected == null)
            {
                return;
            }
            selected.Clear();
            if (placesCount <= 0 || count <= 0 || random == null)
            {
                return;
            }
            for (int i = 0; i < placesCount; i++)
            {
                selected.Add(i);
            }
            int limit = Math.Min(count, placesCount);
            for (int i = 0; i < limit; i++)
            {
                int j = i + random.Next(placesCount - i);
                int temp = selected[j];
                selected[j] = selected[i];
                selected[i] = temp;
            }
            selected.RemoveRange(limit, selected.Count - limit);
        }
    }
}
