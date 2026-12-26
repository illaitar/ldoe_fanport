// PORTED_CLASS: Assets.Core.Models.Minigames.Views.FishingMinigameView
using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.Minigames.Views
{
    public class FishingMinigameView : FishingMinigameViewBase<FishingMinigame, FishingMinigameDescription, FishingMinigameViewDescription>
    {
        // PORTED_RVA: 0x5ccdf50
        public FishingMinigameView(GameManager manager, BattleController battleController, FishingMinigame minigame, FishingMinigameViewDescription description)
            : base(manager, battleController, minigame, description)
        {
        }
    }
}
