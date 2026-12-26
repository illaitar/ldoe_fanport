// PORTED_CLASS: LdoeClient.Models.Clan.ClanBuffsModel
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Buffs;

namespace LdoeClient.Models.Clan
{
    public class ClanBuffsModel : IListener
    {
        private readonly IBuffs _buffs;
        private readonly ClanMembersBuffsField _clanMembersBuffsField;

        // PORTED_RVA: 0x89ca5a8
        public IBuffs Buffs => _buffs;

        // PORTED_RVA: 0x89ca5b0
        public ClanMembersBuffsField ClanMembersBuffsField => _clanMembersBuffsField;

        // PORTED_RVA: 0x89ca3f8
        public ClanBuffsModel(IUpdater<IClanEntity> updater)
        {
            _buffs = updater.Entity.Get<IBuffs>("buffs");
            _clanMembersBuffsField = new ClanMembersBuffsField(updater);
        }

        // PORTED_RVA: 0x89ca5b8
        public void AddListener()
        {
            _clanMembersBuffsField.AddListener();
        }

        // PORTED_RVA: 0x89ca5cc
        public void RemoveListener()
        {
            _clanMembersBuffsField.RemoveListener();
        }
    }
}
