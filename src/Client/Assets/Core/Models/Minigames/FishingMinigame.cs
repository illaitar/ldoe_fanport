// PORTED_CLASS: Assets.Core.Models.Minigames.FishingMinigame
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Minigames
{
    public class FishingMinigame : FishingMinigameBase<FishingMinigameDescription>
    {
        // PORTED_RVA: 0x5ccc65c
        public FishingMinigame(BattleContext context, FishingMinigameDescription description)
            : base(context, description)
        {
        }
    }
}
