// PORTED_CLASS: LdoeClient.Models.Clan.ClanExpBonusModel
using Models.Model.ClanMember;

namespace LdoeClient.Models.Clan
{
    public class ClanExpBonusModel : IClanExpBonusModel
    {
        private int _activeExpBonusCount;

        // PORTED_RVA: 0x89cac40
        // PORTED_RVA: 0x89cacdc
        public event ExpBonusCountChangedHandler ExpBonusCountChanged;

        // PORTED_RVA: 0x89cb234
        public int ExpBonusCount => _activeExpBonusCount;

        // PORTED_RVA: 0x89cad78
        public void AddBonusModel(IExpBonusModel memberBonus)
        {
            if (memberBonus.IsExpBonusExist)
            {
                SetExpBonusCount(_activeExpBonusCount + 1);
            }
            memberBonus.ExpBonusStarted += OnBonusStarted;
            memberBonus.ExpBonusExpired += OnBonusExpired;
        }

        // PORTED_RVA: 0x89cafac
        public void RemoveBonusModel(IExpBonusModel memberBonus)
        {
            if (memberBonus.IsExpBonusExist)
            {
                SetExpBonusCount(_activeExpBonusCount - 1);
            }
            memberBonus.ExpBonusStarted -= OnBonusStarted;
            memberBonus.ExpBonusExpired -= OnBonusExpired;
        }

        // PORTED_RVA: 0x89cb1bc
        public void Clear()
        {
            SetExpBonusCount(0);
        }

        // PORTED_RVA: 0x89cb1e4
        private void OnBonusStarted(IClanMember member)
        {
            SetExpBonusCount(_activeExpBonusCount + 1);
        }

        // PORTED_RVA: 0x89cb20c
        private void OnBonusExpired(IClanMember member)
        {
            SetExpBonusCount(_activeExpBonusCount - 1);
        }

        // PORTED_RVA: 0x89caf84
        private void SetExpBonusCount(int newCount)
        {
            int oldCount = _activeExpBonusCount;
            _activeExpBonusCount = newCount;
            ExpBonusCountChanged?.Invoke(oldCount, newCount);
        }

        // PORTED_RVA: 0x89cb23c
        public ClanExpBonusModel()
        {
        }
    }
}
