// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public abstract class BehaviourNodeDescription : TypedDescription, IBehaviourNodeDescription
    {
        public Vector2 position;
        public string customName;
        public string comments;

        // PORTED_RVA: 0x4a44ff4
        public int IntId { get; private set; }

        // PORTED_RVA: 0x4a45030
        public bool IsExitNode { get; set; }

        // PORTED_RVA: 0x4a44ad4
        protected BehaviourNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            IntId = descrNode.GetInt("id", 0);
            customName = descrNode.GetString("custom_name", string.Empty);
            comments = descrNode.GetString("comments", string.Empty);
            position = descrNode.GetVector2("position");
            IsExitNode = descrNode.GetBool("is_exit", false);
        }

        // PORTED_RVA: 0x4a45004
        public void SetId(int id)
        {
            IntId = id;
            Id = id.ToString();
        }

        // PORTED_RVA: 0x4a45040
        public bool Run(BehaviourTreeContext treeContext)
        {
            treeContext.AddCurrentNode(this);
            return OnRun(treeContext);
        }

        protected abstract bool OnRun(BehaviourTreeContext treeContext);
    }
}
