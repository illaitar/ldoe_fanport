// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerksLevelUpModel
using Assets.Core.Models.Users;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerksLevelUpModel
    {
        private PlayerPerkDescriptions _playerPerkDescriptions;
        private Player _player;

        // PORTED_RVA: 0x5c98e30
        public PlayerPerksLevelUpModel(Player player, PlayerPerkDescriptions description)
        {
            _player = player;
            _playerPerkDescriptions = description;
        }
    }
}
