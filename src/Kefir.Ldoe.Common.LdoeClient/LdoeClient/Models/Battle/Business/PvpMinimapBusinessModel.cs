// PORTED_CLASS: LdoeClient.Models.Battle.Business.PvpMinimapBusinessModel
namespace LdoeClient.Models.Battle.Business
{
    public class PvpMinimapBusinessModel
    {
        private readonly IBusinessMinimapModel _minimap;
        private readonly IBusinessModel _business;
        private readonly int _requiredGrade;

        // PORTED_RVA: 0x8a5db6c
        private bool IsUnlocked => _business.CheckGradeFinished(_requiredGrade);

        // PORTED_RVA: 0x8a5d978
        public PvpMinimapBusinessModel(IBusinessMinimapModel minimap, IBusinessModel business, int requiredGrade)
        {
            _minimap = minimap;
            _business = business;
            _requiredGrade = requiredGrade;
        }

        // PORTED_RVA: 0x8a5d9d0
        private void OnGradeCountChanged(int oldValue, int newValue)
        {
            if (IsUnlocked)
            {
                _business.GradeCountChanged -= OnGradeCountChanged;
                _minimap.HighlightIcon(BusinessMinimapIconType.Pvp, "npc");
            }
        }

        // PORTED_RVA: 0x8a5dc18
        public void AddListeners()
        {
            if (!IsUnlocked)
            {
                _business.GradeCountChanged += OnGradeCountChanged;
            }
        }

        // PORTED_RVA: 0x8a5dd18
        public void RemoveListeners()
        {
            _business.GradeCountChanged -= OnGradeCountChanged;
        }
    }
}
