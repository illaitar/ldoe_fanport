// PORTED_CLASS: Models.Entities.PartyRoom.PartyMembersModel
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.BoolModel;
using Models.Model.HybridStorageModel;
using Models.PartyRoom;

namespace Models.Entities.PartyRoom
{
    public class PartyMembersModel : HybridStorageModel, IEnumerable<PartyMemberModel>, IEnumerable
    {
        public const int MembersLimit = 4;
        private static readonly IStrategy _strategy;
        private static readonly IEither<IValue, IValue> _notMember;

        // PORTED_RVA: 0x8c44590
        public event UpdatedHandler<string> RequestedResourceLocationClientChanged
        {
            add => RequestedResourceLocation.Updated += value;
            remove => RequestedResourceLocation.Updated -= value;
        }

        // PORTED_RVA: 0x8c44640
        public SimpleTagModel PartyLeaderTag { get; }

        // PORTED_RVA: 0x8c44648
        public HybridStorageModel PartyMembers { get; }

        // PORTED_RVA: 0x8c44650
        public HybridStorageModel PartyMembersIndexes { get; }

        // PORTED_RVA: 0x8c44658
        public PartyRoomInvites PartyInvites { get; }

        // PORTED_RVA: 0x8c44660
        public PartyChatMessages Chat { get; }

        // PORTED_RVA: 0x8c44668
        public PartyRoomInvites BattleInvites { get; }

        // PORTED_RVA: 0x8c44670
        public PartyBattleModel WaitingRoomBattle { get; }

        // PORTED_RVA: 0x8c44678
        public PartyBattleModel ResourceLocationBattle { get; }

        // PORTED_RVA: 0x8c44680
        public BoolModel ReadyCheckInProcess { get; }

        // PORTED_RVA: 0x8c44688
        public StringProperty RequestedResourceLocation { get; }

        // PORTED_RVA: 0x8c451d0
        static PartyMembersModel()
        {
            _strategy = new DefinitionsStrategy(
                new Dictionary<Definition, IStrategy>
                {
                    { Definition.Room, AllKeysStrategy.Instance },
                    { Definition.Client, new ExceptStrategy(new string[] { "b" }) }
                },
                AllKeysStrategy.Instance);
            _notMember = new Left<IValue, IValue>(new StringValue("not_a_member"));
        }

        // PORTED_RVA: 0x8c40a70
        public PartyMembersModel(IEntity entity, IStrategy inviteStrategy = null)
            : base("party_members", entity, null, _strategy)
        {
            PartyLeaderTag = AddProperty(new SimpleTagModel(entity, "leader")).Item2;
            PartyMembers = AddProperty(new HybridStorageModel("m", entity, (tag, data) => BuildMemberFactory(tag, entity))).Item2;
            PartyInvites = AddProperty(new PartyRoomInvites("i", entity, inviteStrategy)).Item2;
            PartyMembersIndexes = AddProperty(new HybridStorageModel("mi", entity, (tag, data) => BuildMemberIndexesFactory(tag, entity))).Item2;
            Chat = AddProperty(new PartyChatMessages("c", entity)).Item2;
            BattleInvites = AddProperty(new PartyRoomInvites("bi", entity, inviteStrategy)).Item2;
            WaitingRoomBattle = AddProperty(new PartyBattleModel("wb", entity)).Item2;
            ResourceLocationBattle = AddProperty(new PartyBattleModel("rb", entity)).Item2;
            ReadyCheckInProcess = AddProperty(new BoolModel("rcip", entity)).Item2;
            RequestedResourceLocation = AddProperty(new StringProperty("rrl")).Item2;
            _data.SetOnFromAction(LeaveParty);
        }

        // PORTED_RVA: 0x8c44698
        public IEither<IValue, PartyMemberModel> GetMember(string tag)
        {
            if (PartyMembers.TryGetProperty<PartyMemberModel>(tag, out var member))
            {
                return new Right<IValue, PartyMemberModel>(member);
            }

            return new Left<IValue, PartyMemberModel>(new StringValue("no_such_member"));
        }

        // PORTED_RVA: 0x8c447d4
        public bool IsLeader(string name, long index)
        {
            return PartyLeaderTag.Name == name && PartyLeaderTag.Index == index;
        }

        // PORTED_RVA: 0x8c44838
        public bool HasMember(string tag)
        {
            return PartyMembers.ContainsProperty(tag);
        }

        // PORTED_RVA: 0x8c44850
        public IEither<IValue, Tuple<string, long>> GetMemberTagByIndexInParty(int partyIndex)
        {
            if (partyIndex == 9999)
            {
                return new Right<IValue, Tuple<string, long>>(new Tuple<string, long>("system", 0L));
            }

            foreach (var property in PartyMembersIndexes.GetProperties<StringProperty>())
            {
                if (property.Value == partyIndex.ToString())
                {
                    var member = GetMember(property.Id);
                    if (member.IsLeft)
                    {
                        return new Left<IValue, Tuple<string, long>>(new StringValue("no_such_member"));
                    }

                    return new Right<IValue, Tuple<string, long>>(new Tuple<string, long>(member.AsRight.Name, member.AsRight.Index));
                }
            }

            return new Left<IValue, Tuple<string, long>>(new StringValue("no_such_member"));
        }

        // PORTED_RVA: 0x8c44edc
        public void LeaveParty()
        {
            PartyLeaderTag.Clear();
            PartyMembers.Clear();
            PartyMembersIndexes.Clear();
            PartyInvites.ClearInvites();
            BattleInvites.ClearInvites();
            WaitingRoomBattle.ClearBattle();
            ResourceLocationBattle.ClearBattle();
            Chat.Clear();
            ReadyCheckInProcess.Value = false;
            RequestedResourceLocation.Value = string.Empty;
        }

        // PORTED_RVA: 0x8c44fcc
        public IEnumerator<PartyMemberModel> GetEnumerator()
        {
            return PartyMembers.GetProperties<PartyMemberModel>().GetEnumerator();
        }

        // PORTED_RVA: 0x8c45090
        public bool IsSolo()
        {
            return PartyMembers.Count() == 1;
        }

        // PORTED_RVA: 0x8c450b8
        public bool IsFullParty()
        {
            return PartyMembers.Count() >= MembersLimit;
        }

        // PORTED_RVA: 0x8c450e0
        public bool IsEmpty()
        {
            return PartyMembers.Count() <= 0;
        }

        // PORTED_RVA: 0x8c45108
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8c4510c
        private static IProperty BuildMemberFactory(string tag, IEntity entity)
        {
            return new PartyMemberModel(tag, entity);
        }

        // PORTED_RVA: 0x8c45174
        private static IProperty BuildMemberIndexesFactory(string tag, IEntity entity)
        {
            return new StringProperty(tag);
        }
    }
}
