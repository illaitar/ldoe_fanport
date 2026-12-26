// PORTED_CLASS: Assets.Core.Ecs.System.MinigamesSystem
using System.Collections.Generic;
using Assets.Core.Models.Minigames;
using Assets.Core.Models.Users;

namespace Assets.Core.Ecs.System
{
    public class MinigamesSystem : System<LocationModel>
    {
        private List<IMinigame> _completedMinigames;

        // PORTED_RVA: 0x5b64f0c
        public MinigamesSystem()
            : base("minigames")
        {
            _completedMinigames = new List<IMinigame>();
        }

        // PORTED_RVA: 0x5b64fcc
        protected override void Update(LocationModel item, double deltaTime)
        {
            foreach (IMinigame item2 in item.Minigames.Items)
            {
                item2.Update((float)deltaTime);
                if (item2.Completed)
                {
                    _completedMinigames.Add(item2);
                }
            }
            foreach (IMinigame completedMinigame in _completedMinigames)
            {
                item.Minigames.Remove(completedMinigame);
            }
            _completedMinigames.Clear();
        }
    }
}
