// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class Requirement : IRequirement, ITyped
    {
        public static readonly TrueRequirement ExpliticTrueRequirement;
        private static IRequirement _constTrueRequirement;
        public static readonly FalseRequirement ExplicitFalseRequirement;
        private static IRequirement _constFalseRequirement;

        // PORTED_RVA: 0x47753b0
        public static IRequirement True
        {
            get
            {
                if (_constTrueRequirement == null)
                {
                    _constTrueRequirement = new TrueRequirement(Consts.TrueRequirementNode);
                }
                return _constTrueRequirement;
            }
        }

        // PORTED_RVA: 0x47754f0
        public static IRequirement False
        {
            get
            {
                if (_constFalseRequirement == null)
                {
                    _constFalseRequirement = new FalseRequirement(Consts.FalseRequirementNode);
                }
                return _constFalseRequirement;
            }
        }

        // PORTED_RVA: 0x4775680
        public string Type { get; }

        // PORTED_RVA: 0x47756c4
        static Requirement()
        {
            ExpliticTrueRequirement = new TrueRequirement(Consts.TrueRequirementNode);
            ExplicitFalseRequirement = new FalseRequirement(Consts.FalseRequirementNode);
        }

        // PORTED_RVA: 0x47755d0
        protected virtual void Validate(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x47755d4
        public bool StartValidate(References references, ReferencesLogFunc logFunc)
        {
            return Validate(references, logFunc, new Dictionary<string, object>());
        }

        // PORTED_RVA: 0x4775670
        public virtual bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            return true;
        }

        // PORTED_RVA: 0x4775678
        private void DebugCheck(bool result)
        {
        }

        // PORTED_RVA: 0x477567c
        private void SetupDebug(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x476502c
        protected Requirement(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
        }

        // PORTED_RVA: 0x4775688
        protected Requirement(string type)
        {
            Type = type;
        }

        // PORTED_RVA: 0x47756b8
        public bool Check(IEntity entity, IArguments arguments = null)
        {
            return OnCheck(entity, arguments);
        }

        protected abstract bool OnCheck(IEntity entity, IArguments arguments = null);

        // PORTED_RVA: 0x6817b90
        protected T BuildTyped<T>(IDictionary<string, object> rawData)
        {
            return FactoryManager.Factory.Build<T>(rawData.GetString("type", ""), rawData);
        }

        // PORTED_RVA: 0x6817a0c
        protected T BuildDescription<T>(params object[] param)
        {
            return FactoryManager.Factory.Build<T>(param);
        }
    }
}
