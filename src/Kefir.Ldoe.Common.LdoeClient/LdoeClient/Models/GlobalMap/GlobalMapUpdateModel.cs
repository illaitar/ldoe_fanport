// PORTED_CLASS: LdoeClient.Models.GlobalMap.GlobalMapUpdateModel
namespace LdoeClient.Models.GlobalMap
{
    public class GlobalMapUpdateModel : IGlobalMapUpdateModel
    {
        private bool _isNeedUpdate;

        // PORTED_RVA: 0x8995a34
        public bool IsNeedUpdate => _isNeedUpdate;

        // PORTED_RVA: 0x8995a20
        public void NeedUpdate()
        {
            _isNeedUpdate = true;
        }

        // PORTED_RVA: 0x8995a2c
        public void UpdateComplete()
        {
            _isNeedUpdate = false;
        }

        // PORTED_RVA: 0x8995a3c
        public GlobalMapUpdateModel()
        {
        }
    }
}
