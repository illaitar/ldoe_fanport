// PORTED_CLASS: LdoeClient.Models.AutoPass.AutoPassSelectedLocationModel
using Models.Model.Autopass.AutopassLocationDescription;

namespace LdoeClient.Models.AutoPass
{
    public class AutoPassSelectedLocationModel : IAutoPassSelectedLocationModel
    {
        private IAutopassLocationDescription _location;

        // PORTED_RVA: 0x8a61928
        public IAutopassLocationDescription Location => _location;

        // PORTED_RVA: 0x8a61930
        public bool IsSelected => _location != null;

        // PORTED_RVA: 0x8a61920
        public void SetLocation(IAutopassLocationDescription locationDescription)
        {
            _location = locationDescription;
        }

        // PORTED_RVA: 0x8a61940
        public AutoPassSelectedLocationModel()
        {
        }
    }
}
