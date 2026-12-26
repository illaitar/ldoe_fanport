// PORTED_CLASS: Assets.Core.Models.Users.FrozenRewards.FrozenRewardState
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users.FrozenRewards
{
    public sealed class FrozenRewardState : IPlayerStorageItem, IIdentified, IModel, ISerializableObject
    {
        // PORTED_RVA: 0x6088038
        public event Action<IPlayerStorageItem> Changed = delegate { };

        // PORTED_RVA: 0x6088198
        public string Id { get; }

        // PORTED_RVA: 0x60881a0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x60881a8
        public string Outcome { get; private set; }

        // PORTED_RVA: 0x60881b8
        public long LifetimeMark { get; private set; }

        // PORTED_RVA: 0x60881c8
        public FrozenRewardState(string id, IDictionary<string, object> initNode)
        {
            Id = id;
            Outcome = initNode.GetString("outcome", string.Empty);
            LifetimeMark = initNode.GetLong("lifetime_mark", 0L);
        }

        // PORTED_RVA: 0x608835c
        public void Freeze(string outcome, long lifetimeMark)
        {
            Outcome = outcome;
            LifetimeMark = lifetimeMark;
            Changed(this);
        }

        // PORTED_RVA: 0x60883a8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("outcome", Outcome);
            writer.NextValue();
            writer.WriteKeyValue("lifetime_mark", LifetimeMark);
            writer.WriteDictionaryEnd();
        }
    }
}
