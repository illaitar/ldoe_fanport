// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ToiletUseLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ToiletUseLocationAction : SimpleCharacterLocationActionBase<ToiletUseLocationActionDescription>
    {
        public readonly DecorationFurnitureBuilding Building;
        private bool _entering;
        private bool _waiting;
        private bool _exiting;
        private double _elapsedTime;
        private readonly BattleContext _context;
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x45ba4d8
        // PORTED_RVA: 0x45ba574
        public event Action OnEnter;

        // PORTED_RVA: 0x45ba610
        // PORTED_RVA: 0x45ba6ac
        public event Action OnWait;

        // PORTED_RVA: 0x45ba748
        // PORTED_RVA: 0x45ba7e4
        public event Action OnExit;

        public float CurrentTime
        {
            // PORTED_RVA: 0x45ba880
            get;
            // PORTED_RVA: 0x45ba888
            private set;
        }

        // PORTED_RVA: 0x45ba890
        public ToiletUseLocationAction(ToiletUseLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Building = (DecorationFurnitureBuilding)target;
            _character = (CharacterModel)owner;
            _context = context;
        }

        // PORTED_RVA: 0x45ba9f4
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45ba9f8
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
            _elapsedTime += deltaTime;
            if (_elapsedTime < Description.EndTime)
            {
                if (_elapsedTime >= Description.ExitTime)
                {
                    if (!_exiting)
                    {
                        _exiting = true;
                        OnExit?.Invoke();
                    }
                    CurrentTime = (float)((_elapsedTime - Description.ExitTime) / (Description.EndTime - Description.ExitTime));
                }
                else if (_elapsedTime >= Description.WaitTime)
                {
                    if (!_waiting)
                    {
                        _waiting = true;
                        OnWait?.Invoke();
                    }
                }
                else if (_elapsedTime >= Description.EnterTime)
                {
                    if (!_entering)
                    {
                        _entering = true;
                        OnEnter?.Invoke();
                    }
                    CurrentTime = (float)(_elapsedTime / Description.WaitTime);
                }
                return;
            }
            IActionDescription actionDescription = _context.References.Actions[Description.UseAction];
            if (actionDescription.Check(_character))
            {
                actionDescription.Make(_character);
            }
            Complete();
        }
    }
}
