// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Emotions.EmotionsButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Emotions
{
    public class EmotionsButton : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IPointerEnterHandler, global::UnityEngine.EventSystems.IPointerExitHandler
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject EmotionButtonsRoot;
        public global::UnityEngine.GameObject PetEmotionsRoot;
        public global::Assets.Core.Game.UI.State.StateGroup CatEmotionButtonEnableGroup;
        public global::Assets.Core.Game.UI.State.StateGroup RobodogEmotionButtonEnableGroup;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image CloseImage;
        public global::UnityEngine.Color CloseImageActiveColor;
        public global::UnityEngine.Color CloseImagePushedColor;
        public global::UnityEngine.Color CloseImageInactiveColor;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Emotions.EmotionButton> Buttons;
        private string _currentId;
        private float _timer;
        private const float TapDelay = 0.6f;
        private bool _forceTouchAvailable;
        private bool _pressed;
        private global::Assets.Core.Models.Characters.CharacterModel _character;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusListener _enableStatusListener;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> _selection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string>();
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _dogRequirement;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _catRequirement;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _robodogRequirement;

        // PORTED_RVA: 0x4cdf744
        public event global::System.Action<string> OnSelect;

        // PORTED_RVA: 0x4cdf8a4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Characters.CharacterModel character)
        {
            _manager = manager;
            _character = character;
            _battleController = battleController;
            _enableStatusListener = new global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusListener();
            _enableStatusListener.Init(manager);

            var buttonDesc = manager.References.ButtonDescriptions["emotions_button"];
            foreach (var statusDesc in buttonDesc.StatusDescriptions)
            {
                var checker = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker>(statusDesc.Type);
                checker.Init(manager, statusDesc);
                _enableStatusListener.AddStatusChecker(checker);
            }
            _enableStatusListener.CheckAll();

            var avatarView = manager.References.AvatarsView[_character.AvatarDescription.Id];
            int idx = 0;
            foreach (var emotionId in avatarView.Emotions)
            {
                Buttons[idx].Init(_manager, _selection, emotionId);
                idx++;
            }
            for (; idx < Buttons.Count; idx++)
            {
                Buttons[idx].Root.SetSafeActive(false);
            }

            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("location", _battleController.Location);

            _dogRequirement = _manager.References.Requirements["pet_dog_emotions_available"].Requirement;
            PetEmotionsRoot.SetSafeActive(_dogRequirement.Check(_manager.Player, _arguments));

            _catRequirement = _manager.References.Requirements["pet_cat_emotions_available"].Requirement;
            CatEmotionButtonEnableGroup.State = _catRequirement.Check(_manager.Player, _arguments) ? 1 : 0;

            _robodogRequirement = _manager.References.Requirements["pet_robodog_emotions_available"].Requirement;
            RobodogEmotionButtonEnableGroup.State = _robodogRequirement.Check(_manager.Player, _arguments) ? 1 : 0;

            _selection.Selected += SelectionOnSelected;
            _forceTouchAvailable = global::Assets.Core.Manager.SystemRequirementHelper.ForceTouchAvailable();
        }

        // PORTED_RVA: 0x4ce0310
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _enableStatusListener.CheckAll();
            if (!_enableStatusListener.Enabled)
            {
                return;
            }
            if (_character.States["busy"].Activated)
            {
                return;
            }
            _pressed = true;
            CloseImage.SetPreparedColor(CloseImagePushedColor);
        }

        // PORTED_RVA: 0x4ce049c
        public void Update()
        {
            if (!_pressed)
            {
                return;
            }
            if (EmotionButtonsRoot.activeSelf)
            {
                if (global::UnityEngine.Input.touchCount > 1)
                {
                    SwichOff();
                }
                return;
            }
            if (_forceTouchAvailable)
            {
                if (global::UnityEngine.Input.touchCount < 1)
                {
                    return;
                }
                var touch = global::UnityEngine.Input.GetTouch(0);
                if (touch.pressure <= touch.maximumPossiblePressure * 0.5f)
                {
                    return;
                }
            }
            else
            {
                _timer += global::UnityEngine.Time.deltaTime;
                if (_timer <= TapDelay)
                {
                    return;
                }
            }

            EmotionButtonsRoot.SetSafeActive(true);
            PetEmotionsRoot.SetSafeActive(_dogRequirement.Check(_manager.Player, _arguments));
            CatEmotionButtonEnableGroup.State = _catRequirement.Check(_manager.Player, _arguments) ? 1 : 0;
            RobodogEmotionButtonEnableGroup.State = _robodogRequirement.Check(_manager.Player, _arguments) ? 1 : 0;
        }

        // PORTED_RVA: 0x4ce0800
        public void OnEnable()
        {
            SwichOff();
        }

        // PORTED_RVA: 0x4ce0804
        public void OnDisable()
        {
            SwichOff();
        }

        // PORTED_RVA: 0x4ce0808
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            SwichOff();
            TrySelect();
        }

        // PORTED_RVA: 0x4ce07c4
        private void SwichOff()
        {
            _pressed = false;
            EmotionButtonsRoot.SetSafeActive(false);
            CloseImage.SetPreparedColor(CloseImageInactiveColor);
            _timer = 0f;
        }

        // PORTED_RVA: 0x4ce0998
        public void TurnOff()
        {
            _currentId = string.Empty;
            SwichOff();
        }

        // PORTED_RVA: 0x4ce0820
        private void TrySelect()
        {
            foreach (var button in Buttons)
            {
                button.ResetColor();
            }
            if (OnSelect != null && !string.IsNullOrEmpty(_currentId))
            {
                OnSelect(_currentId);
            }
        }

        // PORTED_RVA: 0x4ce09c8
        private void SelectionOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<string> self, string oldItem, string newItem)
        {
            _currentId = newItem;
        }

        // PORTED_RVA: 0x4ce09d4
        public void OnPointerEnter(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _currentId = null;
            CloseImage.SetPreparedColor(CloseImageActiveColor);
        }

        // PORTED_RVA: 0x4ce0a04
        public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            CloseImage.SetPreparedColor(CloseImageInactiveColor);
        }

        // PORTED_RVA: 0x4ce0a1c
        public override void Dispose()
        {
            if (_selection != null)
            {
                _selection.Selected -= SelectionOnSelected;
            }
            if (_enableStatusListener != null)
            {
                _enableStatusListener.Dispose();
            }
        }

        // PORTED_RVA: 0x4ce0adc
        public EmotionsButton()
        {
        }
    }
}
