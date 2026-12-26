// PORTED_CLASS: Assets.Core.Game.Battle.Builder.CollectionStructureController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class CollectionStructureController : BuilderStructureControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController, ICollectionCompleteFx
    {
        protected IBuildingCollection BuildingCollection;
        protected CollectionStructureContainer CollectionContainer;
        private CollectionView _view;

        // PORTED_RVA: 0x4c24b94
        // PORTED_RVA: 0x4c24c44
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c24cf4
        public virtual string ControllerTag => "collection";

        // PORTED_RVA: 0x4c24d34
        public ILocationObject LocationObject => Building;

        // PORTED_RVA: 0x4c24d3c
        public IBuildingCollection Collection => BuildingCollection;

        // PORTED_RVA: 0x4c24d44
        public override Collider UseCollider => Container.UseCollider;

        // PORTED_RVA: 0x4c24d5c
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4c24d80
        public Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c24d98
        // PORTED_RVA: 0x4c24da0
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c24da8
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c24dc0
        protected bool IsBuilt => BuildingCollection != null && BuildingCollection.IsBuilt;

        // PORTED_RVA: 0x4c24e70
        protected bool IsCompleted => BuildingCollection != null && BuildingCollection.IsCompleted;

        // PORTED_RVA: 0x4c24f20
        protected override void OnInit()
        {
            base.OnInit();
            CollectionContainer = (CollectionStructureContainer)Container;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c24fec
        protected override void OnAttach()
        {
            BuildingCollection = Building.Get<IBuildingCollection>("collection");
            BuildingCollection.CollectionItemChanged += OnCollectionItemChanged;
            BuildingCollection.Completed += BuildingCollectionOnCompleted;
            _view = Manager.References.CollectionViews[BuildingCollection.Description.Id];
            UpdateView();
        }

        // PORTED_RVA: 0x4c2538c
        protected override Bounds OnUpdateBounds()
        {
            return CollectionContainer.Collider.bounds;
        }

        // PORTED_RVA: 0x4c253d4
        protected override Vector3 OnUpdatePosition()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4c253f8
        private void BuildingCollectionOnCompleted(IBuildingCollection collection)
        {
            CompleteNotify();
            OnCollectionIsCompleted();
        }

        // PORTED_RVA: 0x4c2541c
        private void CompleteNotify()
        {
            if (string.IsNullOrEmpty(_view.CompleteNotifyDialogId))
            {
                return;
            }

            var dialog = BattleController.BattleContext.ManagerModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("custom_notify");
            dialog.Setup(_view.CompleteNotifyDialogId);
            dialog.Show();
        }

        // PORTED_RVA: 0x4c254fc
        private void OnCollectionItemChanged(IBuildingCollection collection, string stackId, int oldAmount, int newAmount)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c2550c
        public virtual void UpdateView()
        {
            if (IsBuilt || IsCompleted)
            {
                foreach (var obj in CollectionContainer.CollectionObjects)
                {
                    obj.SetSafeActive(true);
                }

                return;
            }

            foreach (var pair in BuildingCollection.Description.Collections)
            {
                int currentAmount = BuildingCollection.Amounts[pair.Key].GetValue();
                int targetAmount = pair.Value.GetValue();
                if (_view.Collections.TryGetValue(pair.Key, out int objectIndex))
                {
                    var obj = CollectionContainer.CollectionObjects[objectIndex];
                    if (currentAmount == targetAmount && !obj.activeInHierarchy)
                    {
                        OnCollectionPartComplete(pair.Key);
                    }

                    obj.SetSafeActive(currentAmount == targetAmount);
                }
            }
        }

        // PORTED_RVA: 0x4c25c08
        public virtual bool CheckUse(CharacterModel model = null)
        {
            return Building.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c25cd8
        public virtual void CompleteFx(bool isCompleted, List<string> completedItem)
        {
        }

        // PORTED_RVA: 0x4c25cdc
        protected virtual void OnCollectionPartComplete(string id)
        {
        }

        // PORTED_RVA: 0x4c25ce0
        protected virtual void OnCollectionIsCompleted()
        {
        }

        // PORTED_RVA: 0x4c25ce4
        protected override void OnDestroyGameObject()
        {
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c25d04
        public override void Dispose()
        {
            IsInitialized = false;
            if (BuildingCollection != null)
            {
                BuildingCollection.CollectionItemChanged -= OnCollectionItemChanged;
                BuildingCollection.Completed -= BuildingCollectionOnCompleted;
            }

            base.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c25eec
        public CollectionStructureController()
        {
        }
    }
}
