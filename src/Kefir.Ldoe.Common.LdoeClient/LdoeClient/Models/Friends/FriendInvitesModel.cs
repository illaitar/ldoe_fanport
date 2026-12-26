// PORTED_CLASS: LdoeClient.Models.Friends.FriendInvitesModel
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Chat;
using LdoeClient.Models.Fields.Base;
using Models.Model.FriendRequests;

namespace LdoeClient.Models.Friends
{
    public class FriendInvitesModel : BaseInvitesModel<IFriendRequest>, IFriendInvitesModel, IInvitesModel<IFriendRequest>, IListener
    {
        private readonly IFriendRequests _receivedRequests;
        private readonly IFriendsModel _friendsModel;
        private IBlackListModel _blackListModel;

        // PORTED_RVA: 0x89a5ad0
        public IBlackListModel BlackListModel
        {
            set => _blackListModel = value;
        }

        // PORTED_RVA: 0x89a5d24
        protected override long RealInviteDuration => _receivedRequests.Description.Time;

        // PORTED_RVA: 0x89a5800
        public FriendInvitesModel(IFriendsModel friends)
        {
            _receivedRequests = friends.FieldReceiveRequests;
            _friendsModel = friends;
        }

        // PORTED_RVA: 0x89a58ec
        public override void AddListener()
        {
            _receivedRequests.Added += OnRequestAdded;
        }

        // PORTED_RVA: 0x89a59dc
        public override void RemoveListener()
        {
            _receivedRequests.Added -= OnRequestAdded;
        }

        // PORTED_RVA: 0x89a5ad8
        private void OnRequestAdded(ICollectionModel<IFriendRequest> models, IFriendRequest item)
        {
            if ((_blackListModel == null || !_blackListModel.Contains(item.Name, item.Index)) && !_friendsModel.HasMaxFriends)
            {
                OnInviteAdded(item);
            }
        }
    }
}
