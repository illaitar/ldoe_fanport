// PORTED_CLASS: LdoeClient.Models.Squad.SquadLocationModel
using System;
using LdoeClient.Models.Battle.Business;
using Models.Model.Autopass.AutopassLocationDescription;
using Models.Model.SquadLocationDescription;

namespace LdoeClient.Models.Squad
{
    public class SquadLocationModel : ISquadLocationModel
    {
#pragma warning disable 0649
        private Action UnlockedChanged;
#pragma warning restore 0649
        private readonly ISquadLocationDescription _squadLocationDescription;
        private readonly IBusinessMinimapModel _businessMinimapModel;
        private readonly IAutopassLocationDescription _autopassLocationDescription;
        private readonly BusinessModel _businessModel;

        // PORTED_RVA: 0x895b7f8
        public string Id => _squadLocationDescription.Id;

        // PORTED_RVA: 0x895b898
        public ISquadLocationDescription Description => _squadLocationDescription;

        // PORTED_RVA: 0x895b8a0
        public IAutopassLocationDescription AutopassDescription => _autopassLocationDescription;

        // PORTED_RVA: 0x895b8a8
        public int UnlockBusinessGrade => _squadLocationDescription.RequiredBusinessGrade;

        // PORTED_RVA: 0x895b6c4
        public bool IsUnlocked => _squadLocationDescription.Unlocked || _businessModel.CheckGradeFinished(_squadLocationDescription.RequiredBusinessGrade);

        // PORTED_RVA: 0x895b500
        public SquadLocationModel(ISquadLocationDescription squadLocationDescription, IBusinessMinimapModel businessMinimapModel, IAutopassLocationDescription autopassLocationDescription, BusinessModel businessModel)
        {
            _squadLocationDescription = squadLocationDescription;
            _businessMinimapModel = businessMinimapModel;
            _autopassLocationDescription = autopassLocationDescription;
            _businessModel = businessModel;
        }

        // PORTED_RVA: 0x895b574
        private void OnGradeCountChanged(int oldValue, int newValue)
        {
            if (IsUnlocked)
            {
                _businessModel.GradeCountChanged -= OnGradeCountChanged;
                _businessMinimapModel.HighlightIcon(BusinessMinimapIconType.Squad, "squad");
                UnlockedChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x895b94c
        public void AddListeners()
        {
            if (!IsUnlocked)
            {
                _businessModel.GradeCountChanged += OnGradeCountChanged;
            }
        }

        // PORTED_RVA: 0x895b9ec
        public void RemoveListeners()
        {
            _businessModel.GradeCountChanged -= OnGradeCountChanged;
        }
    }
}
