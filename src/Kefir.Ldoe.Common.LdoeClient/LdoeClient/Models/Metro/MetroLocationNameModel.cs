// PORTED_CLASS: LdoeClient.Models.Metro.MetroLocationNameModel
using LdoeClient.Models.Battle.Updater;
using Models.BattleType;
using Models.Entities;

namespace LdoeClient.Models.Metro
{
    public class MetroLocationNameModel : IMetroLocationNameModel
    {
        private readonly IUserEntity _user;
        private readonly IBadWordsModel _badWordsModel;

        // PORTED_RVA: 0x89823e4
        public bool IsDormitory => _user.CurrentBattle.Value?.IsDormitory ?? false;

        // PORTED_RVA: 0x8982584
        public string LocationName
        {
            get
            {
                if (IsMetro)
                {
                    return MetroLocationName;
                }

                if (IsClan)
                {
                    return _badWordsModel.Filter(ClanName);
                }

                return string.Empty;
            }
        }

        // PORTED_RVA: 0x89827a8
        private bool IsClan => _user.CurrentBattle.Value?.IsClan ?? false;

        // PORTED_RVA: 0x898267c
        private bool IsMetro => (BattleType)_user.CurrentBattleType.Value == BattleType.Metro;

        // PORTED_RVA: 0x8982948
        private string ClanName => _user.Strings["clan_name"].Value;

        // PORTED_RVA: 0x8982af8
        private string MetroLocationName => _user.Strings["current_metro_name"].Value;

        // PORTED_RVA: 0x8982ca8
        public MetroLocationNameModel(IUpdater<IUserEntity> updater, IBadWordsModel badWordsModel)
        {
            _user = updater.Entity;
            _badWordsModel = badWordsModel;
        }
    }
}
