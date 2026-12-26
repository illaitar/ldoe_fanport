// PORTED_CLASS: Assets.Core.Game.Battle.Location.UseOnTriggerObject
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle.Location
{
    public class UseOnTriggerObject : UseObject
    {
        private string _triggerid;
        private LocationModel _locationModel;

        // PORTED_RVA: 0x4abe730
        public void InitTrigger(LocationModel locationModel, string triggerid)
        {
            _triggerid = triggerid;
            _locationModel = locationModel;
        }

        // PORTED_RVA: 0x4abe764
        public override bool CheckUse(CharacterModel model = default)
        {
            if (_locationModel == null)
            {
                return false;
            }
            return _locationModel.CheckTrigger(_triggerid);
        }

        // PORTED_RVA: 0x4abe780
        public UseOnTriggerObject()
        {
        }
    }
}
