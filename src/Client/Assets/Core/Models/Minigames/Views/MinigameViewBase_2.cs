// PORTED_CLASS: Assets.Core.Models.Minigames.Views.MinigameViewBase`2
using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.Minigames.Views
{
    public abstract class MinigameViewBase<T, V> : IMinigameView
        where T : IMinigame
        where V : MinigameViewDescription
    {
        protected T Minigame;
        protected V Description;
        protected GameManager Manager;
        protected BattleController BattleController;

        // PORTED_RVA: 0x746ce8c
        public MinigameViewBase(GameManager manager, BattleController battleController, T minigame, V description)
        {
            BattleController = battleController;
            Manager = manager;
            Description = description;
            Minigame = minigame;
        }

        public abstract void Init();
        public abstract void Dispose();
    }
}
