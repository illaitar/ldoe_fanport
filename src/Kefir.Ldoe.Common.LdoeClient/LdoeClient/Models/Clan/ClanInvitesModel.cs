// PORTED_CLASS: LdoeClient.Models.Clan.ClanInvitesModel
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Fields.Base;
using Models.Model.ClanInvites;
using Models.Model.DictionaryModel;

namespace LdoeClient.Models.Clan
{
    public class ClanInvitesModel : BaseInvitesModel<IClanInvite>, IClanInvitesModel, IInvitesModel<IClanInvite>, IListener
    {
        private readonly IClanInvites _clanInvites;
        private readonly IUserModel _userModel;
        private readonly INow _now;

        // PORTED_RVA: 0x89cb898
        protected override long RealInviteDuration => _clanInvites.Description.InviteTime;

        // PORTED_RVA: 0x89cb244
        public ClanInvitesModel(IClanInvites invites, IUserModel userModel, INow now)
        {
            _clanInvites = invites;
            _userModel = userModel;
            _now = now;
        }

        // PORTED_RVA: 0x89cb2d8
        public override void AddListener()
        {
            _clanInvites.Added += OnClanInviteAdded;
        }

        // PORTED_RVA: 0x89cb3c8
        public override void RemoveListener()
        {
            _clanInvites.Added -= OnClanInviteAdded;
        }

        // PORTED_RVA: 0x89cb4bc
        private void OnClanInviteAdded(IDictionaryModel<IClanInvite> model, string key)
        {
            if (_userModel.HasClan)
            {
                return;
            }
            if (_now.Get <= _userModel.ClanEnterCooldownTs.Value)
            {
                return;
            }
            var invite = model[key];
            invite.TsChanged += OnInviteTsChanged;
            OnInviteAdded(invite);
        }

        // PORTED_RVA: 0x89cb840
        private void OnInviteTsChanged(IClanInvite model, long oldvalue, long newvalue)
        {
            OnInviteAdded(model);
        }
    }
}
