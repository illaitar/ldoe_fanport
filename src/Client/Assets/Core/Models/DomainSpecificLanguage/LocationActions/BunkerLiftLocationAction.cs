// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerLiftLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerLiftLocationAction : LocationActionBase<BunkerLiftLocationActionDescription>
    {
        private BattleContext _battleContext;
        private List<string> _requirements;

        // PORTED_RVA: 0x452aff8
        // PORTED_RVA: 0x452b094
        public event Action OnLeaveLevel;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x452afe8
            get;
            // PORTED_RVA: 0x452aff0
            private set;
        }

        // PORTED_RVA: 0x452b130
        public BunkerLiftLocationAction(
            BunkerLiftLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Target = target;
            _battleContext = context;
            _requirements = _battleContext.References.ContentViews[Description.ContentView].ParamsNode.GetStringList("requirements");
        }

        // PORTED_RVA: 0x452b24c
        protected override void OnInit()
        {
            List<int> levels = Target.GetProperty<PrimitiveProperty<List<int>>>("level_indexes").Value;
            if (levels.Count == 2)
            {
                int currentLevel = _battleContext.Player.GlobalMapMovement.CurrentLevel;
                int currentIndex = levels.Contains(currentLevel) ? levels.IndexOf(currentLevel) : -1;
                foreach (int level in levels)
                {
                    if (level != currentIndex && _battleContext.References.Requirements[_requirements[level]].Requirement.Check(_battleContext.Player))
                    {
                        LoadLevel(level, Target.GetProperty<IPrimitiveProperty<string>>("entrance_point_id").Value);
                        return;
                    }
                }
            }

            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "code_location", Target.GetProperty<CodeLocation>("code_location") },
                { "levels", levels },
                { "entrance_point_id", Target.GetProperty<IPrimitiveProperty<string>>("entrance_point_id").Value },
                { "content_view", _battleContext.References.ContentViews[Description.ContentView] }
            };
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams("lift", data));
            _battleContext.ManagerModelView.DialogsModel.SetMainUiVisibility(true);
        }

        // PORTED_RVA: 0x452bbb0
        private void LoadLevel(int level, string entrancePointId)
        {
            if (_battleContext.Player.Character.Stats["health"].GetAmount() > 0.0)
            {
                _battleContext.LocationModel.StopOnLeave();
                _battleContext.Player.GlobalMapMovement.SetLocation(_battleContext.Player.GlobalMapMovement.GlobalMapLocationDescription, level, entrancePointId);
                CallOnLeave();
            }
        }

        // PORTED_RVA: 0x452bd80
        private void CallOnLeave()
        {
            OnLeaveLevel?.Invoke();
        }

        // PORTED_RVA: 0x452bd9c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x452bde4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x452bde8
        protected override void Disposed()
        {
        }
    }
}
