// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GatheringLocationAction
using System;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GatheringLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private bool _gathered;
        private float _gatherStartSpeed;
        private float _gatherEndingSpeed;
        private Arguments.Arguments _arguments;
        private double _elapsedTime;
        private ITool _tool;

        // PORTED_RVA: 0x455e3e8
        // PORTED_RVA: 0x455e498
        public event Action<IRewardResult, ITool> OnGathered;

        public ITool Tool
        {
            // PORTED_RVA: 0x455e548
            get => _tool;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x455e550
            get;
        }

        public IGatheredObject GatheredObject
        {
            // PORTED_RVA: 0x455e558
            get;
        }

        public bool IsPlayer
        {
            // PORTED_RVA: 0x455e560
            get;
        }

        // PORTED_RVA: 0x455e568
        public GatheringLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            GatheredObject = (IGatheredObject)target;
            IsPlayer = Character == _context.Player.Character;
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", _context.Player);
            _arguments.Set("location", _context.LocationModel);
        }

        // PORTED_RVA: 0x455e790
        protected override void OnInit()
        {
            _gathered = false;
            _elapsedTime = 0.0;
            Character.States.Activate("busy");
            Character.States.Activate("soft_lock");
            Character.States.Deactivate("default");
            SetTool(GatheredObject.ToolFinder.GetTool(Character));
            ToolDescription toolDescription = _tool.Description;
            float speedModifier = toolDescription.SpeedModifier * (float)Character.Stats["gathering_speed_modifier"].GetAmount();
            _gatherStartSpeed = toolDescription.StartTime / speedModifier;
            _gatherEndingSpeed = toolDescription.EndingTime / speedModifier;
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x455ecac
        private bool SetTool(ITool tool)
        {
            _tool = tool;
            if (_tool != null)
            {
                _tool.Activate();
            }

            return _tool != null;
        }

        // PORTED_RVA: 0x455ed78
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x455ed7c
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            Character.ClearDpadSpeed();
            Vector3 direction = (GatheredObject.Position - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector());

            if (_elapsedTime >= _gatherStartSpeed)
            {
                if (!_gathered)
                {
                    if (!SetTool(GatheredObject.ToolFinder.GetTool(Character)))
                    {
                        Complete();
                        return;
                    }

                    _tool.Use(Character, _arguments, GatheredObject.GatheringModifier);
                    int amountBefore = GatheredObject.Amount;
                    int newAmount = Math.Max(0, amountBefore - _tool.Description.GatherModifier);
                    GatheredObject.Amount = newAmount;

                    if (IsPlayer)
                    {
                        int gatheredCount = amountBefore - GatheredObject.Amount;
                        for (int i = 0; i < gatheredCount; i++)
                        {
                            GatheredObject.GatheringReward.Award(_context.Player, _arguments);
                        }
                    }

                    IRewardResult rewardResult = null;
                    if (GatheredObject.Amount == 0)
                    {
                        rewardResult = GatheredObject.CharacterGatheringReward.Award(Character, _arguments);
                        if (Character != _context.Player.Character)
                        {
                            Character.SetVar("gather_complete", 1.0);
                        }

                        if (IsPlayer)
                        {
                            int addedAmount = GetAddedAmount(rewardResult);
                            _context.ManagerModelView?.GameEventsManager?.TriggerEvent(
                                new ResourceGatheredEventData(GatheredObject.LocationObjectId, addedAmount));
                        }
                    }

                    OnGathered?.Invoke(rewardResult, _tool);
                    _gathered = true;
                    _elapsedTime -= _gatherStartSpeed;
                }

                if (_elapsedTime >= _gatherEndingSpeed)
                {
                    Complete();
                }
            }

            _tool.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x455f7d0
        private static int GetAddedAmount(IRewardResult rewardResult)
        {
            if (rewardResult is LimitedInventoryStackRewardResult limitedResult)
            {
                return limitedResult.AddAmount - limitedResult.RestAmount;
            }

            if (rewardResult is CompositeRewardResult compositeResult)
            {
                int total = 0;
                foreach (IRewardResult childResult in compositeResult.RewardResults)
                {
                    total += GetAddedAmount(childResult);
                }

                return total;
            }

            return 0;
        }

        // PORTED_RVA: 0x455fb10
        protected override void Completed()
        {
            base.Completed();
            _tool?.Deactivate();
            Character.States.Deactivate("busy");
            Character.States.Deactivate("soft_lock");
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x455fd88
        protected override void Disposed()
        {
        }
    }
}
