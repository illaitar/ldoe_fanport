// PORTED_CLASS: Assets.Core.Models.Producers.IndependentEventService
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Tasks;

namespace Assets.Core.Models.Producers
{
    public sealed class IndependentEventService
    {
        private sealed class Handler
        {
            private readonly Step[] _steps;

            // PORTED_RVA: 0x5c81a3c
            public Handler(IDictionary<string, object> data)
            {
                IList<object> rawSteps = data.GetObjectList("steps");
                _steps = new Step[rawSteps.Count];
                for (int i = 0; i < rawSteps.Count; i++)
                {
                    _steps[i] = new Step((IDictionary<string, object>)rawSteps[i]);
                }
            }

            // PORTED_RVA: 0x5c81ce0
            public void Execute(IEntity player, IArguments arguments)
            {
                if (_steps.Length == 0)
                {
                    return;
                }

                int idx = 0;
                int guard = _steps.Length + 1;
                do
                {
                    if (idx >= _steps.Length || --guard == 0)
                    {
                        throw new InvalidOperationException("Invalid independent handler control flow");
                    }

                    idx = _steps[idx].Execute(player, arguments);
                }
                while (idx >= 0);
            }
        }

        private sealed class Step
        {
            private readonly IReward[] _rewards;
            private readonly IRequirement[] _requirements;
            private readonly int _next;
            private readonly int _fail;
            private readonly LogTaskDescription _log;
            private readonly Dictionary<string, IAmount> _amountInputs;

            // PORTED_RVA: 0x5c81e2c
            public Step(IDictionary<string, object> data)
            {
                _next = data.GetInt("next", -1);
                _fail = data.GetInt("fail", -1);

                IList<object> amountInputs = data.GetObjectList("amount_inputs");
                if (amountInputs.Count > 0)
                {
                    _amountInputs = new Dictionary<string, IAmount>(amountInputs.Count);
                }

                foreach (object item in amountInputs)
                {
                    IDictionary<string, object> inputDict = (IDictionary<string, object>)item;
                    string target = inputDict.GetString("target", string.Empty);
                    IAmount amount = AmountTaskDescription.BuildAmount(inputDict["amount"]);
                    _amountInputs.Add(target, amount);
                }

                string type = data.GetString("type", string.Empty);
                if (type == "log")
                {
                    _log = new LogTaskDescription(data);
                    return;
                }

                if (type == "reward")
                {
                    IList<object> rewards = data.GetObjectList("rewards");
                    _rewards = new IReward[rewards.Count];
                    for (int i = 0; i < rewards.Count; i++)
                    {
                        IDictionary<string, object> rewardNode = (IDictionary<string, object>)rewards[i];
                        _rewards[i] = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), rewardNode);
                    }
                    return;
                }

                if (type == "requirement")
                {
                    IList<object> requirements = data.GetObjectList("requirements");
                    _requirements = new IRequirement[requirements.Count];
                    for (int i = 0; i < requirements.Count; i++)
                    {
                        IDictionary<string, object> reqNode = (IDictionary<string, object>)requirements[i];
                        _requirements[i] = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);
                    }
                    return;
                }

                throw new InvalidOperationException("Unsupported independent handler step");
            }

            // PORTED_RVA: 0x5c82b04
            public int Execute(IEntity player, IArguments arguments)
            {
                if (_log != null && (_log.IncludeInBuild || LogBuildContext.IsDebugBuild()))
                {
                    string message = ReadLogValue("message", _log.message, player, arguments);
                    for (int i = 0; i < _log.args.Count; i++)
                    {
                        string placeholder = string.Format("{{{0}}}", i);
                        string field = string.Format("arg_{0}", i);
                        string argValue = ReadLogValue(field, _log.args[i], player, arguments);
                        message = message.Replace(placeholder, argValue);
                    }

                    string formatted = string.Format("[IndependentEvent] {0} '{1}': {2}", _log.logType, _log.Id, message);
                    ProducerLogOutput.Write(_log.logType, _log.Output, formatted);
                }

                if (_requirements != null)
                {
                    for (int i = 0; i < _requirements.Length; i++)
                    {
                        if (!_requirements[i].Check(player, arguments))
                        {
                            return _fail;
                        }
                    }
                }

                if (_rewards != null)
                {
                    for (int i = 0; i < _rewards.Length; i++)
                    {
                        _rewards[i].Award(player, arguments);
                    }
                }

                return _next;
            }

            // PORTED_RVA: 0x5c82efc
            private string ReadLogValue(string field, string fallback, IEntity player, IArguments arguments)
            {
                if (_amountInputs != null && _amountInputs.TryGetValue(field, out IAmount amount))
                {
                    return amount.Generate(player, arguments).ToString();
                }

                return fallback ?? string.Empty;
            }
        }

        private IDictionary<string, object> _routes;
        private readonly Dictionary<object, Handler> _compiled = new Dictionary<object, Handler>();
        private bool _dispatching;

        // PORTED_RVA: 0x5c8138c
        public void Initialize(IDictionary<string, object> data)
        {
            _routes = null;
            _compiled.Clear();
            if (data == null)
            {
                return;
            }

            if (data.GetInt("schema_version") != 1)
            {
                return;
            }

            _routes = data.TryGetNode("routes");
        }

        // PORTED_RVA: 0x5c8146c
        public void Dispatch(string eventId, string filterValue, IEntity player, IArguments arguments)
        {
            IndependentEventCatalog.Definition definition = IndependentEventCatalog.Get(eventId);
            if (definition.RequiresFilter && string.IsNullOrEmpty(filterValue))
            {
                throw new ArgumentException(eventId + " requires " + definition.FilterKey);
            }

            string routeKey = definition.RequiresFilter ? filterValue : IndependentEventCatalog.GlobalRoute;
            if (_routes == null || !_routes.TryGetValue(eventId, out object eventRoutesObj) || !(eventRoutesObj is IDictionary<string, object> eventRoutes))
            {
                return;
            }

            if (!eventRoutes.TryGetValue(routeKey, out object handlersObj) || !(handlersObj is IList<object> handlers) || _dispatching)
            {
                return;
            }

            _dispatching = true;
            try
            {
                foreach (object item in handlers)
                {
                    if (!_compiled.TryGetValue(item, out Handler handler))
                    {
                        handler = new Handler(item as IDictionary<string, object>);
                        _compiled.Add(item, handler);
                    }

                    handler.Execute(player, arguments);
                }
            }
            finally
            {
                _dispatching = false;
            }
        }

        // PORTED_RVA: 0x5c81da4
        public IndependentEventService()
        {
        }
    }
}
