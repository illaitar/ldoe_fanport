// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DelayRepeatProxyLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DelayRepeatProxyLocationAction : ProxyLocationActionBase<DelayRepeatProxyLocationActionDescription>
    {
        private int _repeatCount;
        private double _currentIterationTime;
        private double _currentIterationDelay;
        private double _finishDelay;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x454ba84
            get;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x454ba8c
            get => _target;
        }

        // PORTED_RVA: 0x454ba94
        public DelayRepeatProxyLocationAction(DelayRepeatProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)_owner;
            _repeatCount = (int)description.RepeatAmount.Generate(context.Player);
            _currentIterationDelay = CalculateCurrentRepetitionDelay();
            _finishDelay = description.FinishDelay;
        }

        // PORTED_RVA: 0x454bc28
        private float CalculateCurrentRepetitionDelay()
        {
            return Random.Range(Description.DelayRange[0], Description.DelayRange[1]);
        }

        // PORTED_RVA: 0x454bcc8
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x454bccc
        protected override void OnStart()
        {
            if (!Description.IsSimple)
            {
                Character.States.Activate("busy");
                Character.States.Deactivate("default");
            }
        }

        // PORTED_RVA: 0x454be50
        public override void Update(double deltaTime)
        {
            _currentIterationDelay -= deltaTime;
            if (_repeatCount == 0)
            {
                _finishDelay -= deltaTime;
            }

            if (_currentIterationDelay > 0.0)
            {
                return;
            }

            if (_repeatCount > 0)
            {
                _repeatCount--;
                _currentIterationDelay = CalculateCurrentRepetitionDelay();
                DoAction();
                return;
            }

            if (_finishDelay <= 0.0)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x454bf40
        protected override void Completed()
        {
            base.Completed();
            if (!Description.IsSimple)
            {
                Character.States.Deactivate("busy");
                Character.States.Activate("default");
            }
        }

        // PORTED_RVA: 0x454c0e4
        protected override void Disposed()
        {
        }
    }
}
