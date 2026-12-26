// PORTED_CLASS: LdoeClient.Models.Battle.Business.BikeBusinessMinimapModel
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Battle.Business
{
    public class BikeBusinessMinimapModel : IListener
    {
        private readonly BusinessModel _businessModel;
        private readonly BusinessMinimapModel _minimapModel;
        private readonly int _gradeLock;

        // PORTED_RVA: 0x8a5a6f8
        private bool IsGradeFinished => _businessModel.CheckGradeFinished(_gradeLock);

        // PORTED_RVA: 0x8a5a5b4
        public BikeBusinessMinimapModel(BusinessModel businessModel, BusinessMinimapModel minimapModel, int gradeLock)
        {
            _businessModel = businessModel;
            _minimapModel = minimapModel;
            _gradeLock = gradeLock;
        }

        // PORTED_RVA: 0x8a5a60c
        private void OnGradeCountChanged(int oldValue, int newValue)
        {
            if (IsGradeFinished)
            {
                _businessModel.GradeCountChanged -= OnGradeCountChanged;
                _minimapModel.HighlightIcon(BusinessMinimapIconType.Bike, "bike");
                _minimapModel.HighlightIcon(BusinessMinimapIconType.Bike, "mechanic");
            }
        }

        // PORTED_RVA: 0x8a5a91c
        public void AddListener()
        {
            if (!IsGradeFinished)
            {
                _businessModel.GradeCountChanged += OnGradeCountChanged;
            }
        }

        // PORTED_RVA: 0x8a5aa68
        public void RemoveListener()
        {
            _businessModel.GradeCountChanged -= OnGradeCountChanged;
        }
    }
}
