// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers.StackAmountInventoryChecker
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers
{
    public class StackAmountInventoryChecker : TypedDescription, ICommonInventoryChecker, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly Func<int, int, bool> _operation;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47820c8
        public StackAmountInventoryChecker(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            _amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
            _operation = GetComparison(descrNode.GetString("operation", ""));
        }

        // PORTED_RVA: 0x4782428
        public bool Check(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            if (_operation == Bigger || _operation == BiggerOrEqual)
            {
                return CheckForBigger(entity, stacks);
            }
            if (_operation == Less || _operation == LessOrEqual)
            {
                return CheckForLesser(entity, stacks);
            }
            return CheckForEqual(entity, stacks);
        }

        // PORTED_RVA: 0x47825ec
        public bool CheckForBigger(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            int targetAmount = (int)_amount.Generate(entity.Context.Player);
            int total = 0;
            foreach (InventoryStackContext stack in stacks)
            {
                total += stack.StackAmount;
                if (_operation(total, targetAmount))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4782a28
        public bool CheckForLesser(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            int targetAmount = (int)_amount.Generate(entity.Context.Player);
            int total = 0;
            foreach (InventoryStackContext stack in stacks)
            {
                total += stack.StackAmount;
                if (!_operation(total, targetAmount))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x4782e5c
        public bool CheckForEqual(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            int targetAmount = (int)_amount.Generate(entity.Context.Player);
            int total = stacks.Sum(stackContext => stackContext.StackAmount);
            return _operation(total, targetAmount);
        }

        // PORTED_RVA: 0x478225c
        private static Func<int, int, bool> GetComparison(string operationId)
        {
            if (operationId == ">")
            {
                return Bigger;
            }
            if (operationId == ">=")
            {
                return BiggerOrEqual;
            }
            if (operationId == "<")
            {
                return Less;
            }
            if (operationId == "<=")
            {
                return LessOrEqual;
            }
            if (operationId == "=")
            {
                return Equal;
            }
            return GetNotImplemented(operationId);
        }

        // PORTED_RVA: 0x4783114
        private static bool Less(int first, int second)
        {
            return first < second;
        }

        // PORTED_RVA: 0x4783120
        private static bool LessOrEqual(int first, int second)
        {
            return first <= second;
        }

        // PORTED_RVA: 0x478312c
        private static bool Bigger(int first, int second)
        {
            return first > second;
        }

        // PORTED_RVA: 0x4783138
        private static bool BiggerOrEqual(int first, int second)
        {
            return first >= second;
        }

        // PORTED_RVA: 0x4783144
        private static bool Equal(int first, int second)
        {
            return first == second;
        }

        // PORTED_RVA: 0x47830a4
        private static Func<int, int, bool> GetNotImplemented(string operationId)
        {
            return NotImplemented;
        }

        // PORTED_RVA: 0x4783150
        private static bool NotImplemented(int first, int second)
        {
            return false;
        }
    }
}
