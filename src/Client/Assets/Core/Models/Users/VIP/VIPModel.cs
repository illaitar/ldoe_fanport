// PORTED_CLASS: Assets.Core.Models.Users.VIP.VIPModel
namespace Assets.Core.Models.Users.VIP
{
    public class VIPModel
    {
        private readonly Player _player;

        // PORTED_RVA: 0x5faca78
        public VipWheelModel VipWheelModel { get; }

        // PORTED_RVA: 0x5f98c9c
        public VIPModel(Player player)
        {
            _player = player;
            VipWheelModel = new VipWheelModel(_player);
        }

        // PORTED_RVA: 0x5facb1c
        public string GetVipStatus()
        {
            return _player.References.Requirements["vip_sync_requirement"].Requirement.Check(_player)
                ? "vipActive"
                : "vipNotActive";
        }

        // PORTED_RVA: 0x5faccc8
        public string GetSuperVipStatus()
        {
            return _player.References.Requirements["super_vip_requirement"].Requirement.Check(_player)
                ? "superVipActive"
                : "superVipNotActive";
        }

        // PORTED_RVA: 0x5face74
        public int GetVipLevel()
        {
            return (int)_player.References.Amounts["vip_level_sync_amount"].Amount.Generate(_player);
        }

        // PORTED_RVA: 0x5facffc
        public string GetVipStringValue()
        {
            return GetVipLevel() + "_" + GetVipStatus() + "_" + GetSuperVipStatus();
        }
    }
}
