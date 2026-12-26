// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SwampMineOreLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SwampMineOreLocationAction : LocationActionBase<SwampMineOreLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private readonly IActionDescription _action;
        private bool _startMine;
        private double _mineTime;
        private readonly IResource _resource;
        private Arguments.Arguments _arguments;

        // PORTED_RVA: 0x45b2464
        // PORTED_RVA: 0x45b2500
        public event Action StartMining;

        public LocationObjectModel Target
        {
            // PORTED_RVA: 0x45b259c
            get;
        }

        public double MineProgress
        {
            // PORTED_RVA: 0x45b25a4
            get;
            // PORTED_RVA: 0x45b25ac
            private set;
        }

        public float Duration
        {
            // PORTED_RVA: 0x45b25b4
            get => Description.MiningTime;
        }

        // PORTED_RVA: 0x45b25fc
        public SwampMineOreLocationAction(SwampMineOreLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
            Target = (LocationObjectModel)target;
            ResourceComponentDescription component = Target.Description.Components.Get<ResourceComponentDescription>("swamp_mine_ore");
            _resource = context.LocationModel.Resources.Get<IResource>(component.GetResourceId());
            _action = _context.References.Actions[Description.ActionId];
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("location", _context.LocationModel);
            _arguments.Set<IEntity>("player", _context.Player);
        }

        // PORTED_RVA: 0x45b296c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45b2970
        protected override void OnStart()
        {
            if (_resource.GetAmount() != 0.0)
            {
                StartMine();
                return;
            }

            ShowPayDialog();
        }

        // PORTED_RVA: 0x45b2cf0
        public override void Update(double deltaTime)
        {
            if (_startMine)
            {
                _mineTime += deltaTime;
                double duration = Description.MiningTime;
                MineProgress = _mineTime / duration;
                if (_mineTime > duration)
                {
                    CompliteMining();
                    Complete();
                }
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45b2db4
        private void CompliteMining()
        {
            _resource.SetAmount(3.0);
            Description.EndMineReward.Award(_context.Player, _arguments);
        }

        // PORTED_RVA: 0x45b2a30
        private void ShowPayDialog()
        {
            ActionStacksPayDialogController dialog = _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ActionStacksPayDialogController>("action_stacks_pay");
            if (dialog.IsShow || dialog.IsAnimate)
            {
                Complete();
                return;
            }

            dialog.Setup(_character, _action, Description.ContentViewId, true, false, null);
            dialog.AddOnConfirm(OnConfirmClick);
            dialog.Show();
        }

        // PORTED_RVA: 0x45b2f00
        private void OnConfirmClick(bool result)
        {
            if (!result)
            {
                Complete();
                return;
            }

            if (_action.Check(_context.Player, _arguments))
            {
                _action.Make(_context.Player, _arguments);
            }

            StartMine();
        }

        // PORTED_RVA: 0x45b2b84
        private void StartMine()
        {
            StartMining?.Invoke();
            _startMine = true;
            _resource.SetAmount(2.0);
            Description.StartMineReward.Award(_context.Player, _arguments);
        }

        // PORTED_RVA: 0x45b3080
        protected override void Disposed()
        {
        }
    }
}
