// PORTED_CLASS: LdoeClient.Senders.Apartment.FindApartmentBattleSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Apartment;
using Models.Message.Dormitory;
using Models.Message.Friends;

namespace LdoeClient.Senders.Apartment
{
    public class FindApartmentBattleSender : DelayedResponseMessageSender
    {
        private readonly IClusterSelector _clusterSelector;

        // PORTED_RVA: 0x8936494
        public FindApartmentBattleSender(IUdpWrapper wrapper, IClusterSelector clusterSelector, IDelayedResponseModel delayedResponseModel)
            : base(wrapper, delayedResponseModel)
        {
            _clusterSelector = clusterSelector;
        }

        // PORTED_RVA: 0x89364c4
        public void FindHomeApartment(ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster =>
            {
                if (string.IsNullOrEmpty(cluster))
                {
                    callbacks.Fail(new StringValue("battle_server_not_found"));
                    return;
                }

                if (!CanSend)
                {
                    callbacks.Fail(new StringValue("still_requesting"));
                    return;
                }

                LockSender();
                _wrapper.SendMessage(new FindApartmentBattleMessage(cluster), new ProxyCallbacks(UnlockSender, UnlockSender, callbacks));
            });
        }

        // PORTED_RVA: 0x893660c
        public void FindFriendApartment(string friend, ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster =>
            {
                if (string.IsNullOrEmpty(cluster))
                {
                    callbacks.Fail(new StringValue("battle_server_not_found"));
                    return;
                }

                if (!CanSend)
                {
                    callbacks.Fail(new StringValue("still_requesting"));
                    return;
                }

                LockSender();
                _wrapper.SendMessage(new FindFriendApartmentBattleMessage(friend, cluster), CreateDelayedCallbacks(callbacks));
            });
        }

        // PORTED_RVA: 0x8936770
        public void FindDormitoryApartment(string dormitoryMember, ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster =>
            {
                if (string.IsNullOrEmpty(cluster))
                {
                    callbacks.Fail(new StringValue("battle_server_not_found"));
                    return;
                }

                if (!CanSend)
                {
                    callbacks.Fail(new StringValue("still_requesting"));
                    return;
                }

                LockSender();
                _wrapper.SendMessage(new FindDormitoryMemberApartmentBattleMessage(dormitoryMember, cluster), CreateDelayedCallbacks(callbacks));
            });
        }

        // PORTED_RVA: 0x89368d4
        public void FindClanApartment(string clanMember, ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster =>
            {
                if (string.IsNullOrEmpty(cluster))
                {
                    callbacks.Fail(new StringValue("battle_server_not_found"));
                    return;
                }

                if (!CanSend)
                {
                    callbacks.Fail(new StringValue("still_requesting"));
                    return;
                }

                LockSender();
                _wrapper.SendMessage(new FindClanMemberApartmentBattleMessage(clanMember, cluster), CreateDelayedCallbacks(callbacks));
            });
        }

        // PORTED_RVA: 0x8936a38
        public void FindRandomApartment(ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster =>
            {
                if (string.IsNullOrEmpty(cluster))
                {
                    callbacks.Fail(new StringValue("battle_server_not_found"));
                    return;
                }

                if (!CanSend)
                {
                    callbacks.Fail(new StringValue("still_requesting"));
                    return;
                }

                LockSender();
                _wrapper.SendMessage(new FindRandomApartmentBattleMessage(cluster), CreateDelayedCallbacks(callbacks));
            });
        }
    }
}
