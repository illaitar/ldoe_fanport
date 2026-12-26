// PORTED_CLASS: LdoeClient.Models.HidingZoneGridModel.HidingZoneModel
namespace LdoeClient.Models.HidingZoneGridModel
{
    public class HidingZoneModel : IHidingZoneModel
    {
        private readonly (int, int) _cell;

        // PORTED_RVA: 0x89924bc
        public (int, int) Cell => _cell;

        // PORTED_RVA: 0x8990d48
        public HidingZoneModel(int x, int y)
        {
            _cell = (x, y);
        }
    }
}
