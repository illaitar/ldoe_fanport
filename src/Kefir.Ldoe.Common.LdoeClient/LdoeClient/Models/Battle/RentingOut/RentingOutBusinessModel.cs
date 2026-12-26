// PORTED_CLASS: LdoeClient.Models.Battle.RentingOut.RentingOutBusinessModel
using LdoeClient.Models.Battle.Business;
using Models.Model.RentedStoragesSettingsDescription;

namespace LdoeClient.Models.Battle.RentingOut
{
    public class RentingOutBusinessModel
    {
        private readonly IBusinessMinimapModel _minimap;
        private readonly IBusinessModel _business;
        private readonly IRentedStoragesSettingsDescription _settings;

        // PORTED_RVA: 0x8a2cc40
        public RentingOutBusinessModel(
            IBusinessMinimapModel minimap,
            IBusinessModel business,
            IRentedStoragesSettingsDescription settings)
        {
            _minimap = minimap;
            _business = business;
            _settings = settings;
        }

        // PORTED_RVA: 0x8a2cca0
        private void OnGradeCountChanged(int oldValue, int newValue)
        {
            if (_business.CheckGradeFinished(_settings.RequiredBusinessGrade))
            {
                _business.GradeCountChanged -= OnGradeCountChanged;
                _minimap.HighlightIcon(BusinessMinimapIconType.RentingOut, "npc");
            }
        }

        // PORTED_RVA: 0x8a2cf24
        public void AddListeners()
        {
            _business.GradeCountChanged += OnGradeCountChanged;
        }

        // PORTED_RVA: 0x8a2d014
        public void RemoveListeners()
        {
            _business.GradeCountChanged -= OnGradeCountChanged;
        }
    }
}
