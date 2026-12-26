// PORTED_CLASS: Assets.Core.Models.LocationEventAction.RandomCompositeLocationEventActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class RandomCompositeLocationEventActionDescription : LocationEventActionDescription
    {
        // PORTED_RVA: 0x5cdf0e4
        public IList<ValueTuple<IRequirement, IAmount, ILocationEventActionDescription>> Actions { get; }

        // PORTED_RVA: 0x5cdf0ec
        public RandomCompositeLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("actions");
            Actions = new List<ValueTuple<IRequirement, IAmount, ILocationEventActionDescription>>(nodeList.Count);
            foreach (IDictionary<string, object> item in nodeList)
            {
                IDictionary<string, object> reqNode = item.TryGetNode("requirement");
                IRequirement requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), new object[] { reqNode });
                IAmount weight = FactoryManager.Factory.Build<IAmount>(new object[] { item.GetValue("weight", (object)0) });
                IDictionary<string, object> actionNode = item.GetNode("action");
                ILocationEventActionDescription action = FactoryManager.Factory.Build<ILocationEventActionDescription>(actionNode.GetString("type", ""), new object[] { actionNode });
                Actions.Add(new ValueTuple<IRequirement, IAmount, ILocationEventActionDescription>(requirement, weight, action));
            }
        }

        // PORTED_RVA: 0x5cdf8d0
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            List<ValueTuple<IAmount, ILocationEventActionDescription>> list = new List<ValueTuple<IAmount, ILocationEventActionDescription>>();
            float totalWeight = 0f;
            foreach (ValueTuple<IRequirement, IAmount, ILocationEventActionDescription> action in Actions)
            {
                if (action.Item1.Check(player, arguments))
                {
                    list.Add(new ValueTuple<IAmount, ILocationEventActionDescription>(action.Item2, action.Item3));
                    totalWeight += (float)action.Item2.Generate(player, arguments);
                }
            }
            float roll = global::UnityEngine.Random.Range(0f, 1f);
            float cumulative = 0f;
            for (int i = 0; i < list.Count; i++)
            {
                ValueTuple<IAmount, ILocationEventActionDescription> item = list[i];
                float weight = (float)item.Item1.Generate(player, arguments);
                if (i == list.Count - 1)
                {
                    item.Item2.Make(player, location, arguments);
                    break;
                }
                cumulative += weight;
                if (roll <= cumulative / totalWeight)
                {
                    item.Item2.Make(player, location, arguments);
                    break;
                }
            }
        }
    }
}
