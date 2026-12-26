// PORTED_CLASS: Assets.Core.Models.Resources.Description.ResourceDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Client.Models.Resources.Behaviour;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public abstract class ResourceDescription : TypedDescription, IResourceDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5c404d8
        public bool IsChange { get; }

        // PORTED_RVA: 0x5c404e0
        public bool Serializable { get; }

        // PORTED_RVA: 0x5c404e8
        public bool NeedForcedSaveWhenLessThenZero { get; }

        // PORTED_RVA: 0x5c404f0
        public bool ChangeAmountNeedForPlayerAccept { get; }

        // PORTED_RVA: 0x5c404f8
        public List<IStatBehaviourDescription> Behaviours { get; }

        // PORTED_RVA: 0x5c3d608
        protected ResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsChange = descrNode.GetBool("is_change", true);
            NeedForcedSaveWhenLessThenZero = descrNode.GetBool("need_forced_save_when_less_then_zero", false);
            ChangeAmountNeedForPlayerAccept = descrNode.GetBool("change_amount_need_for_player_accept", false);
            Serializable = descrNode.GetBool("serializable", true);
            Behaviours = new List<IStatBehaviourDescription>();
            foreach (object obj in descrNode.GetObjectList("behaviours"))
            {
                IDictionary<string, object> node = (IDictionary<string, object>)obj;
                Behaviours.Add(FactoryManager.Factory.Build<IStatBehaviourDescription>(node.GetString("type", ""), node));
            }
        }

        // PORTED_RVA: 0x5c40500
        public IResource BuildResource(IEntity entity, IDictionary<string, object> initNode)
        {
            IDictionary<string, object> node = Serializable ? initNode.TryGetNode(Id) : EmptyRaw.Default;
            return FactoryManager.Factory.Build<IResource>(Type, Id, this, node, entity);
        }
    }
}
