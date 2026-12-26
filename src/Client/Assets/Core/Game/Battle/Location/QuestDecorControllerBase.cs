// PORTED_CLASS: Assets.Core.Game.Battle.Location.QuestDecorControllerBase
using System;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.DecorObjects.Views;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public abstract class QuestDecorControllerBase : LocationDecorController, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        private Arguments _arguments;
        private IActionDescription _action;
        private string _soundsQuestComplete;
        private ActualProperty<Bounds> _actualBounds;

        // PORTED_RVA: 0x4abd610
        public event Action<ITargetController> OnDestroyObject;

        public abstract string ContentId { get; }

        // PORTED_RVA: 0x4abd584
        public virtual string ControllerTag => "location_quest";

        // PORTED_RVA: 0x4abd5c4
        public virtual float Radius => 0.6f;

        // PORTED_RVA: 0x4abd5d0
        public Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4abd5e8
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4abd5f8
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4abd770
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            ContentView contentView = GameManager.References.ContentViews[ContentId];
            _action = GameManager.References.Actions[contentView.ParamsNode.GetString("action_id")];
            _arguments = new Arguments();
            _arguments.AddEntity("location", LocationModel);
            ((SimpleLocationObject)_locationObject).SetAsPrimitiveProperty("content_id", ContentId);
            LocationModel.TriggerChanged += OnLocationModelTriggerChanged;
            OnLocationTriggerChanged(LocationModel.CheckTrigger(View.TriggerId));
            _soundsQuestComplete = contentView.ParamsNode.GetString("sound_quest_complete");
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4abdbd0
        private Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4abdc18
        protected override string GetLocationObjectId()
        {
            return ControllerTag;
        }

        // PORTED_RVA: 0x4abdc28
        private void OnLocationModelTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == View.TriggerId)
            {
                OnLocationTriggerChanged(value);
            }
        }

        // PORTED_RVA: 0x4abdc88
        public bool CheckActivate()
        {
            return _action.Check(GameManager.Player, _arguments);
        }

        // PORTED_RVA: 0x4abdd4c
        public void Activate()
        {
            if (CheckActivate())
            {
                _action.Make(GameManager.Player, _arguments);
                GameManager.SoundManager.PlaySound(_soundsQuestComplete);
            }
        }

        protected abstract void OnLocationTriggerChanged(bool state);

        // PORTED_RVA: 0x4abde50
        public virtual bool CheckUse(CharacterModel model = default)
        {
            return !LocationModel.CheckTrigger(View.TriggerId);
        }

        // PORTED_RVA: 0x4abde84
        public override void Dispose()
        {
            IsInitialized = false;
            LocationModel.TriggerChanged -= OnLocationModelTriggerChanged;
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4abdfc0
        protected QuestDecorControllerBase()
        {
        }
    }
}
