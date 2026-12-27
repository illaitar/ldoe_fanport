// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Collection.CollectionItem.CollectionItemHudController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Collection.CollectionItem
{
    public class CollectionItemHudController : BaseCoreController
    {
        private const string AddString = "+{0} {1}";
        private readonly GameManager _manager;
        private readonly TweenAnimation _animation;
        private readonly Transform _transform;
        private Coroutine _hudRoutine;
        private IBuildingCollection _collection;
        private string _stackId;

        // PORTED_RVA: 0x52b3f8c
        public CollectionItemHudController(GameManager manager, TweenAnimation animation, Transform transform)
        {
            _manager = manager;
            _animation = animation;
            _transform = transform;
        }

        // PORTED_RVA: 0x52b5290
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x52b3fec
        public void UpdateCollection(IBuildingCollection collection, string stackId)
        {
            if (_collection != null)
            {
                _collection.CollectionItemChanged -= CollectionOnCollectionItemChanged;
            }

            _collection = collection;
            _stackId = stackId;
            _collection.CollectionItemChanged += CollectionOnCollectionItemChanged;
        }

        // PORTED_RVA: 0x52b5294
        private void CollectionOnCollectionItemChanged(IBuildingCollection collection, string stackId, int oldAmount, int newAmount)
        {
            if (stackId != _stackId)
            {
                return;
            }

            if (_hudRoutine != null)
            {
                _manager.StopCoroutine(_hudRoutine);
            }

            _hudRoutine = _manager.StartCoroutine(HudRoutine(stackId, oldAmount, newAmount));
        }

        // PORTED_RVA: 0x52b5348
        private IEnumerator HudRoutine(string stackId, int oldAmount, int newAmount)
        {
            yield return new WaitForEndOfFrame();
            _manager.SoundManager.PlaySound("sounds_interfce_drop");
            UiNotifyHudController hud = _manager.CacheManager.Take<UiNotifyHudController>(CacheType.GUI, "ui_hud");
            hud.Init(_manager);
            hud.CachedTransform.position = _transform.position;
            _animation.Play();
            string message;
            NotifyHudType type;
            if (_collection.CheckItemIsBuilt(_stackId))
            {
                message = LocalizationManager.GetTermTranslation("ui_collection_complete_notify", true);
                type = NotifyHudType.Good;
            }
            else
            {
                InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
                message = string.Format(AddString, newAmount - oldAmount, LocalizationManager.GetTermTranslation(stackView.Name, true));
                type = NotifyHudType.Neutral;
            }

            hud.Show(message, 26, 0.6f, 1.5f, type);
            _hudRoutine = null;
        }

        // PORTED_RVA: 0x52b540c
        protected override void OnDeactivate()
        {
            if (_collection != null)
            {
                _collection.CollectionItemChanged -= CollectionOnCollectionItemChanged;
            }

            if (_hudRoutine != null)
            {
                _manager.StopCoroutine(_hudRoutine);
            }
        }
    }
}
