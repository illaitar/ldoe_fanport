// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ObjectHealthComponentController
using System.Collections;
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ObjectHealthComponentController : LocationObjectModelComponentController<ObjectHealthComponentDescription>
    {
        private DataItem<int> _resource;
        private readonly ILocationIntDataItemObjectContainer _intDataItemContainer;
        private MainUiHudLocationObjectController _hpHudController;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x4b14e60
        public ObjectHealthComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ObjectHealthComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _intDataItemContainer = container as ILocationIntDataItemObjectContainer;
        }

        // PORTED_RVA: 0x4b14f1c
        protected override void OnInit()
        {
            _resource = ComponentDescription.GetLocationResource(_context.LocationModel, _locationObject);
            _resource.OnChange += OnChange;
            if (_intDataItemContainer != null)
            {
                _intDataItemContainer.InitLocationIntDataItem(ComponentDescription.GetAmount(_context.LocationModel, _locationObject));
            }

            CreateHpBar();
        }

        // PORTED_RVA: 0x4b150b0
        private void CreateHpBar()
        {
            if (!ComponentDescription.ShowHpBar || _hpHudController != null)
            {
                return;
            }

            int value = _resource.GetValue();
            if (value <= 0)
            {
                return;
            }

            _hpHudController = _context.ManagerModelView.CacheManager.Take<MainUiHudLocationObjectController>(CacheType.Object, ComponentDescription.HpBarPrefabPoolId);
            _hpHudController.Init(_context.ManagerModelView.ViewContext, _locationObjectContainer.GetHpBarTransform(), ComponentDescription.HpBarOffset, value, ComponentDescription.Amount);
            if (_locationObjectContainer is IHpBarObjectContainer hpBarObjectContainer)
            {
                hpBarObjectContainer.SetHpHudController(_hpHudController);
            }
        }

        // PORTED_RVA: 0x4b15314
        private void OnChange(int oldValue, int newValue)
        {
            if (oldValue <= 0 && newValue > 0 && _hpHudController == null)
            {
                CreateHpBar();
            }

            if (_intDataItemContainer != null)
            {
                _intDataItemContainer.UpdateLocationIntDataItem(oldValue, newValue, ComponentDescription.Delay);
            }

            if (_hpHudController == null)
            {
                return;
            }

            _hpHudController.UpdateHp(newValue, ComponentDescription.Amount);
            if (newValue > 0)
            {
                return;
            }

            if (_hpHudController.gameObject.activeInHierarchy)
            {
                _coroutine = _hpHudController.StartCoroutine(DisposeHPBarWithDelay(1f));
            }
            else
            {
                DisposeHudController();
            }
        }

        // PORTED_RVA: 0x4b15518
        private IEnumerator DisposeHPBarWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            DisposeHudController();
        }

        // PORTED_RVA: 0x4b15680
        protected override void OnDispose()
        {
            if (_resource != null)
            {
                _resource.OnChange -= OnChange;
            }

            _resource = null;
            DisposeHudController();
        }

        // PORTED_RVA: 0x4b15594
        private void DisposeHudController()
        {
            if (_hpHudController == null)
            {
                return;
            }

            if (_coroutine != null)
            {
                _hpHudController.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            _hpHudController.Dispose();
            _hpHudController = null;
        }
    }
}
