// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationConveyorController
using System.Collections;
using Assets.Core.Models.Arguments;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationConveyorController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        public global::Assets.Core.Game.Battle.Location.Generation.ConveyorType Type;
        private bool _conveyorStarted;
        private bool _lootUnlocked;
        private float _beltOffset;
        private float _workTimer;
        private float _workTimerCurve;
        private int _gateOpenState;
        private int _propertyOpen;
        private int _propertyClose;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _unlockRequirement;
        private global::Assets.Core.Game.Battle.Location.Generation.ConveyorChest _chest;
        private global::Assets.Core.Game.Battle.Location.Generation.LocationConveyorContainer _container;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4acf974
        public override string ControllerTag => "conveyor";

        // PORTED_RVA: 0x4acf9b4
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            base.Init(container, locationObject, context, viewContext);
            PrepareСonveyor();
            _chest = _container.SetChest(Type);
            if (_chest != null)
            {
                Container.ChestLidTransform = _chest.Lid;
            }
            _unlockRequirement = LootModel.UnlockModel.GetCurrentLockModel().Description.UnlockRequirement;
            _lootUnlocked = _unlockRequirement.Check(_context.LocationModel);
            Container.UseCollider.enabled = _lootUnlocked;
            if (!_lootUnlocked)
            {
                StartCoroutine(ObservRequirement());
            }
            else
            {
                _container.ChestParent.position = _container.ChestEndPosition.position;
            }
            _arguments = new Arguments();
            _arguments.AddEntity("player", _context.Player);
            _arguments.AddEntity("loot", LootModel);
        }

        // PORTED_RVA: 0x4acfc94
        private void PrepareСonveyor()
        {
            _container = (LocationConveyorContainer)Container;
            _propertyOpen = Animator.StringToHash("Open");
            _propertyClose = Animator.StringToHash("Close");
        }

        // PORTED_RVA: 0x4acfd98
        // PORTED_RVA: 0x4ad0288
        private global::System.Collections.IEnumerator ObservRequirement()
        {
            while (!_unlockRequirement.Check(_context.LocationModel))
            {
                yield return new WaitForSeconds(0.1f);
            }
            if (!LootModel.UnlockModel.IsUnlocked)
            {
                LootModel.UnlockModel.Unlock(_context.LocationModel, _arguments);
            }
            StartСonveyor();
        }

        // PORTED_RVA: 0x4acfe2c
        public void StartСonveyor()
        {
            _gateOpenState = 0;
            _conveyorStarted = true;
            _workTimer = 0f;
            _viewContext.SoundManager.PlaySound("sounds_bunker_conveyor");
        }

        // PORTED_RVA: 0x4acff74
        public void OnConveyorComplete()
        {
            _lootUnlocked = true;
            Container.UseCollider.enabled = true;
        }

        // PORTED_RVA: 0x4acffa4
        public void Update()
        {
            if (!_conveyorStarted)
            {
                return;
            }
            if (_workTimer > _container.WorkTime)
            {
                _conveyorStarted = false;
                OnConveyorComplete();
                return;
            }
            _workTimer += Time.deltaTime;
            _workTimerCurve = _container.WorkTimerCurve.Evaluate(_workTimer / _container.WorkTime);
            UpdateGate();
            UpdateBelt();
        }

        // PORTED_RVA: 0x4ad0040
        private void UpdateGate()
        {
            if (_gateOpenState == 0)
            {
                if (_workTimerCurve * _container.WorkTime < _container.OpenTime)
                {
                    return;
                }
                _container.GateAnimator.SetTrigger(_propertyOpen);
                _gateOpenState = 1;
            }
            if (_gateOpenState == 1 && _workTimerCurve * _container.WorkTime >= _container.CloseTime)
            {
                _container.GateAnimator.SetTrigger(_propertyClose);
                _gateOpenState = 2;
            }
        }

        // PORTED_RVA: 0x4ad00dc
        private void UpdateBelt()
        {
            _container.ChestParent.position = Vector3.Lerp(_container.ChestStartPosition.position, _container.ChestEndPosition.position, _workTimerCurve);
            _beltOffset = Mathf.Lerp(0f, _container.BeltScrollDistance, _workTimerCurve);
            MaterialPropertyBlock properties = new MaterialPropertyBlock();
            properties.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, _beltOffset));
            _container.BeltRenderer.SetPropertyBlock(properties);
        }

        // PORTED_RVA: 0x4ad0258
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _lootUnlocked;
        }

        // PORTED_RVA: 0x4ad0260
        public override void Dispose()
        {
            StopAllCoroutines();
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad027c
        public LocationConveyorController()
        {
        }
    }
}
