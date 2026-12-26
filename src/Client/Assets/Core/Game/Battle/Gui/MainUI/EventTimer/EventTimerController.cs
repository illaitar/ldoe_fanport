// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class EventTimerController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer Container;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour> _timerBehaviourList;
        private global::Assets.Core.Models.Entity.IEntity _resourcesEntity;

        // PORTED_RVA: 0x4cdb028
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity resourcesEntity)
        {
            _resourcesEntity = resourcesEntity;
            CreateTimerBehaviour(manager, _resourcesEntity);
            foreach (TimerBehaviour timer in _timerBehaviourList)
            {
                timer.ReadyToStart += OnStopAllTimers;
                timer.Init();
            }
            Container.TimerTipsController.Init();
            enabled = _timerBehaviourList.Count != 0;
        }

        // PORTED_RVA: 0x4cdb22c
        private void CreateTimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity resourcesEntity)
        {
            IDictionary<string, object> paramsNode = manager.References.ContentViews["event_timer"].ParamsNode;
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", manager.Player);
            arguments.AddEntity("resourcesEntity", resourcesEntity);

            foreach (IDictionary<string, object> itemNode in paramsNode.GetNodeList("items"))
            {
                IDictionary<string, object> reqNode = itemNode.GetNode("activate_requirement");
                IRequirement requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), new object[] { reqNode });
                if (requirement.Check(manager.Player, arguments))
                {
                    _timerBehaviourList.Add(GetActiveTimerBehaviour(manager, resourcesEntity, Container, itemNode));
                }
            }
        }

        // PORTED_RVA: 0x4cdbd6c
        private void OnStopAllTimers(global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour timer)
        {
            StopAllTimers();
            timer.StartTimer();
        }

        // PORTED_RVA: 0x4cdbd8c
        private void StopAllTimers()
        {
            foreach (TimerBehaviour timer in _timerBehaviourList)
            {
                timer.StopTimer();
            }
        }

        // PORTED_RVA: 0x4cdbabc
        private global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour GetActiveTimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity resourcesEntity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container, global::System.Collections.Generic.IDictionary<string, object> contentParam)
        {
            string type = contentParam.GetString("type", "");
            if (type == "zombie_exploration_timer")
            {
                return new ZombieExplorationTimerBehaviour(manager, resourcesEntity, container, new PlayerTimerResourcesWatcher(manager, contentParam), contentParam);
            }
            if (type == "zombie_catching_timer")
            {
                return new ZombieCatchingTimerBehaviour(manager, resourcesEntity, container, new PlayerTimerResourcesWatcher(manager, contentParam), contentParam);
            }
            if (type == "simple_location_timer")
            {
                return new TimerBehaviour(manager, resourcesEntity, container, new LocationTimerResourcesWatcher(manager, contentParam), contentParam);
            }
            if (type == "simple_player_timer")
            {
                return new TimerBehaviour(manager, resourcesEntity, container, new PlayerTimerResourcesWatcher(manager, contentParam), contentParam);
            }
            if (type == "success_fail_player_timer")
            {
                return new SuccessTimerBehaviour(manager, resourcesEntity, container, new PlayerTimerResourcesWatcher(manager, contentParam), contentParam);
            }
            return new TimerBehaviour(manager, resourcesEntity, container, new PlayerTimerResourcesWatcher(manager, contentParam), contentParam);
        }

        // PORTED_RVA: 0x4cdcd30
        private void Update()
        {
            foreach (TimerBehaviour timer in _timerBehaviourList)
            {
                timer.Update(UnityEngine.Time.deltaTime);
            }
        }

        // PORTED_RVA: 0x4cdcef0
        public override void Dispose()
        {
            Container.TimerTipsController.Dispose();
            foreach (TimerBehaviour timer in _timerBehaviourList)
            {
                timer.ReadyToStart -= OnStopAllTimers;
                timer.Dispose();
            }
        }

        // PORTED_RVA: 0x4cdd154
        public EventTimerController()
        {
            _timerBehaviourList = new List<TimerBehaviour>();
        }
    }
}
