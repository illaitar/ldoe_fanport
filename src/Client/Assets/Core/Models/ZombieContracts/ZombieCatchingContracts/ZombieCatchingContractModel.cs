// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.ZombieCatchingContractModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieCatchingContracts
{
    public class ZombieCatchingContractModel : global::Assets.Core.Models.Entity.Entity, IZombieContractModel
    {
        public double EndTs { get; private set; }
        public bool Selected { get; private set; }
        public bool Completed { get; private set; }
        public ZombieCatchingContractDescription Description { get; }

        // PORTED_RVA: 0x5b71510
        public ZombieContractDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x5b71518
        public ZombieCatchingContractModel(string id, EntityContext context, ZombieCatchingContractDescription description, IDictionary<string, object> initNode)
            : base(id, context)
        {
            Description = description;
            Selected = initNode.GetBool("selected", false);
            Completed = initNode.GetBool("completed", false);
            EndTs = initNode.GetDouble("end_ts", 0.0);
        }

        // PORTED_RVA: 0x5b7161c
        public void Select()
        {
            Selected = true;
            EndTs = _context.TsNow.Now + Description.Time;
            Description.StartReward.Award(_context.Player);
            MarkChanged();
        }

        // PORTED_RVA: 0x5b71844
        public void Complete()
        {
            Selected = false;
            Completed = true;
            Description.CompleteReward.Award(_context.Player);
            MarkChanged();
        }

        // PORTED_RVA: 0x5b71918
        public void Cancel()
        {
            Selected = false;
            Completed = false;
            Description.CancelReward.Award(_context.Player);
            MarkChanged();
        }

        // PORTED_RVA: 0x5b7177c
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5b719e8
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            if (Selected)
            {
                writer.WriteKeyValue("selected", Selected);
                needNext = true;
            }

            if (Completed)
            {
                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("completed", Completed);
                needNext = true;
            }

            if (EndTs > 0.0)
            {
                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("end_ts", EndTs);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
