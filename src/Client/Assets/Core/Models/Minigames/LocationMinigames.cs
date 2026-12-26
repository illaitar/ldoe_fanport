// PORTED_CLASS: Assets.Core.Models.Minigames.LocationMinigames
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Core.Models.Minigames
{
    public class LocationMinigames
    {
        // PORTED_RVA: 0x5ccd9c4
        public event Action<IMinigame> OnAddMinigame;

        // PORTED_RVA: 0x5ccdb24
        public event Action<IMinigame> OnRemoveMinigame;

        public HashSet<IMinigame> Items { get; } = new HashSet<IMinigame>();

        // PORTED_RVA: 0x5ccdc8c
        public void Add(IMinigame minigame)
        {
            Items.Add(minigame);
            OnAddMinigame?.Invoke(minigame);
        }

        // PORTED_RVA: 0x5ccdd0c
        public void Remove(IMinigame minigame)
        {
            minigame.Dispose();
            Items.Remove(minigame);
            OnRemoveMinigame?.Invoke(minigame);
        }

        // PORTED_RVA: 0x5ccde00
        public void Clear()
        {
            Items.ToList().ForEach(Remove);
        }

        // PORTED_RVA: 0x5ccdec8
        public LocationMinigames()
        {
        }
    }
}
