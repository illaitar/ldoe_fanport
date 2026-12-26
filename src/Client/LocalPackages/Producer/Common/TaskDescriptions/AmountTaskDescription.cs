// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AmountTaskDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "amount")]
    [ValueNode]
    public class AmountTaskDescription : ProducerTaskDescription
    {
        [FieldExclude]
        public object amountRaw;

        [FieldExclude]
        [ValueOutput("Result")]
        public float result;

        // PORTED_RVA: 0x44d9d54
        [FieldExclude]
        public IAmount Amount { get; }

        // PORTED_RVA: 0x44d9d5c
        public AmountTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            amountRaw = descrNode.GetValue("amount", 0);
            if (HasAnyInputBindingUnder("amount"))
            {
                Amount = null;
                return;
            }

            try
            {
                Amount = BuildAmount(amountRaw);
            }
            catch (Exception ex)
            {
                Amount = null;
                AddParseDiagnostic("amount", "Не удалось собрать amount: " + ex.Message);
            }
        }

        // PORTED_RVA: 0x44da058
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!context.HasAnyInputBindingUnder("amount") && Amount == null)
            {
                context.ErrorAt("amount-source", "amount", "Amount нужен либо корректный литерал, либо привязка к рантайм-источнику");
            }
        }

        // PORTED_RVA: 0x44d9f68
        public static IAmount BuildAmount(object amountRaw)
        {
            return FactoryManager.Factory.Build<IAmount>(amountRaw);
        }
    }
}
