// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadHudBindings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public static class GamepadHudBindings
    {
        // PORTED_RVA: 0x4a9c1f0
        public static bool IsAllowed(string actionId, bool syncScene)
        {
            if (actionId == "Battle/SyncSpell1" || actionId == "Battle/SyncSpell2" || actionId == "Battle/SyncSpell3")
            {
                return syncScene;
            }

            if (actionId == "General/Store" || actionId == "General/Season" || actionId == "General/TrophyRoad" || actionId == "General/EndGameShop")
            {
                return !syncScene;
            }

            return true;
        }
    }
}
