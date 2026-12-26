// PORTED_CLASS: Assets.Core.Game.Battle.Location.LocationDecorCollectionController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.DecorObjects.Views;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class LocationDecorCollectionController : UseDecorControllerBase, ICollectionCompleteFx
    {
        protected LocationDecorCollectionContainer DecorCollectionContainer;

        // PORTED_RVA: 0x4abc320
        public override Transform Transform => DecorCollectionContainer.UseTransform;

        // PORTED_RVA: 0x4abc338
        public IBuildingCollection Collection { get; private set; }

        // PORTED_RVA: 0x4abc348
        public override float Radius => DecorCollectionContainer.UseCircleRadius;

        // PORTED_RVA: 0x4abc360
        public override string ControllerTag => "decor_collection";

        // PORTED_RVA: 0x4abc3a0
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            DecorCollectionContainer = (LocationDecorCollectionContainer)Container;
            ContentView contentView = GameManager.References.ContentViews[View.Id];
            Collection = GameManager.Player.Collections.Get<IBuildingCollection>(contentView.ParamsNode.GetString("collection_id"));
            UpdateCollection();
        }

        // PORTED_RVA: 0x4abc578
        private void UpdateCollection()
        {
            DecorCollectionContainer.CollectionConpleteGo.SetSafeActive(Collection.IsCompleted);
            DecorCollectionContainer.CollectionInconpleteGo.SetSafeActive(!Collection.IsCompleted);
        }

        // PORTED_RVA: 0x4abc6c4
        public override bool CheckUse(CharacterModel model = default)
        {
            return !Collection.IsCompleted;
        }

        // PORTED_RVA: 0x4abc774
        public virtual void CompleteFx(bool isCompleted, List<string> completedItem)
        {
            UpdateCollection();
        }

        // PORTED_RVA: 0x4abc778
        public LocationDecorCollectionController()
        {
        }
    }
}
