// PORTED_CLASS: LdoeClient.Models.Squad.UserSquadMemberModel
using System;
using Models.Model.Tag;

namespace LdoeClient.Models.Squad
{
    public class UserSquadMemberModel : ISquadMemberModel, ITaggedModel
    {
        private readonly IClientTagModel _tagModel;

#pragma warning disable 0067
        // PORTED_RVA: 0x89621dc
        public event Action<ISquadMemberModel> StateChanged;

        // PORTED_RVA: 0x896233c
        public event Action ReadyCheckStateChanged;
#pragma warning restore 0067

        // PORTED_RVA: 0x8962474
        public string Id => _tagModel.BattleTag;

        // PORTED_RVA: 0x8962518
        public string ServerId => null;

        // PORTED_RVA: 0x8962520
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x8962528
        public SquadMemberState State => SquadMemberState.ApprovedByServer;

        // PORTED_RVA: 0x8962530
        public SquadMemberReadyCheckState ReadyCheckState => SquadMemberReadyCheckState.None;

        // PORTED_RVA: 0x8962538
        public bool IsSelected => true;

        // PORTED_RVA: 0x8962540
        public bool IsKickEnabled => false;

        // PORTED_RVA: 0x8962548
        public bool IsMemberOnServer => true;

        // PORTED_RVA: 0x8962550
        public UserSquadMemberModel(IUserModel userModel, ITagDescription tagDescription)
        {
            _tagModel = new SquadTagModel(userModel.TagName, userModel.TagIndex, tagDescription);
        }
    }
}
