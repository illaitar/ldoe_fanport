// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.WardrobeSkinCollection.WardrobeSkinCollectionDialog
using System;
using System.Collections;
using System.Linq;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Models.Builder.Collections;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.WardrobeSkinCollection
{
    public class WardrobeSkinCollectionDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private WardrobeSkinCollectionDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private BuildingCollection _collection;
        private CharacterSkinViewerController _characterViewer;
        private double _endTime;
        private Coroutine _priceAnimation;
        private string _rewardStackId;
        private string _collectionStackId;
        private bool _attached;
        private string _leftTime;

        // PORTED_RVA: 0x508cdd4
        public override string DialogId => "wardrobe_skin_collection";

        // PORTED_RVA: 0x508ce14
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x508ce2c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x508ce30
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<WardrobeSkinCollectionDialogContainer>("wardrobe_skin_collection");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            string collectionId = GetParam<string>("collection_id");
            _collection = Player.Collections.Get<BuildingCollection>(collectionId);
            string endTimeAmountId = GetParam<string>("end_time_amount_id");
            _endTime = Manager.References.Amounts[endTimeAmountId].Amount.Generate(Player);
            string leftTimeTerm = GetParam<string>("time_left_term");
            _leftTime = LocalizationManager.GetTranslation(leftTimeTerm);
            UpdateTimer();
            _container.SkinPreviewerContainer.gameObject.SetSafeActive(true);
            string skinId = GetParam<string>("skin_id");
            _characterViewer = new CharacterSkinViewerController(Manager);
            _characterViewer.Init(DialogsController.SceneController, _container.SkinPreviewerContainer);
            _characterViewer.DrawCharacter(Player.Character.Skins.GetSkin(skinId), true);
            _container.StackDrop.Init(Manager, InventoryUiController, _collection.Description.Collections.Keys.ToList());
            _container.ClaimButton.interactable = !_collection.IsCompleted && _collection.IsBuilt;
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _rewardStackId = GetParam<string>("reward_stack_id");
            _collectionStackId = GetParam<string>("collection_stack_id");
            SetCollectionProgress();
            _container.PriceLabel.enabled = !_collection.IsBuilt && !_collection.IsCompleted;
            SetCellImages();
            Attach();
        }

        // PORTED_RVA: 0x508da08
        private void SetCellImages()
        {
            _container.CollectionCellImage.sprite = Manager.LoadManager.GetSprite(Manager.References.InventoryStackViews[_collectionStackId].Sprite);
            _container.CollectionCellImage.SetNativeSize();
            _container.RewardCellImage.sprite = Manager.LoadManager.GetSprite(Manager.References.InventoryStackViews[_rewardStackId].Sprite);
            _container.RewardCellImage.SetNativeSize();
        }

        // PORTED_RVA: 0x508d638
        private void UpdateTimer()
        {
            int seconds = Math.Max(0, (int)(_endTime - Manager.TsNow.Now));
            _container.Timer.text = _leftTime + " " + TextHelper.ParsTimeWithoutSeconds(seconds);
        }

        // PORTED_RVA: 0x508def0
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
        }

        // PORTED_RVA: 0x508e134
        private void OnCollectionItemChanged(IBuildingCollection collection, string stackId, int oldAmount, int newAmount)
        {
            SetCollectionProgress();
        }

        // PORTED_RVA: 0x508d790
        private void SetCollectionProgress()
        {
            int target = _collection.Description.Collections[_collectionStackId].GetValue();
            int current = _collection.Amounts[_collectionStackId].GetValue();
            _container.CollectionProgress.text = string.Format("{0}/{1}", current, target);
            _container.ProgressBar.fillAmount = (float)current / (float)target;
        }

        // PORTED_RVA: 0x508e138
        private void OnCompleted(IBuildingCollection collection)
        {
            _container.ClaimButton.interactable = false;
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x508e174
        private void OnBuilt(IBuildingCollection collection)
        {
            _container.ClaimButton.interactable = true;
            _container.PriceLabel.enabled = false;
        }

        // PORTED_RVA: 0x508e1bc
        private void OnDropStack(Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            int amount = cell.Stack.GetAmount();
            if (_collection.CheckCollect(Player.Character.Inventories, cell.Stack))
            {
                _collection.Collect(Player.Character.Inventories, cell.Stack);
            }
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }
            _priceAnimation = StartCoroutine(AnimatePrice(amount, 0.3f));
        }

        // PORTED_RVA: 0x508e454
        // PORTED_RVA: 0x508e4e0
        // PORTED_RVA: 0x508ec4c
        // PORTED_RVA: 0x508ec50
        // PORTED_RVA: 0x508ee10
        // PORTED_RVA: 0x508ee18
        // PORTED_RVA: 0x508ee50
        private IEnumerator AnimatePrice(int amount, float duration)
        {
            _container.PriceLabel.enabled = true;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                int current = (int)(amount - elapsed * amount / duration);
                _container.PriceLabel.text = current.ToString();
                yield return new WaitForEndOfFrame();
                elapsed += Time.deltaTime;
            }
            _container.PriceLabel.text = string.Empty;
            _container.PriceLabel.enabled = false;
            _priceAnimation = null;
        }

        // PORTED_RVA: 0x508e508
        private void OnTick()
        {
            UpdateTimer();
        }

        // PORTED_RVA: 0x508e50c
        private void OnClaimClick()
        {
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_collection.CheckToComplete(Player))
            {
                _collection.StartComplete(Player, null);
            }
        }

        // PORTED_RVA: 0x508e5a4
        private void ShowCollectionCellTooltip(PointerEventData eventData, bool pressed)
        {
            if (pressed)
            {
                RectTransform rectTransform = _container.CollectionCell.transform as RectTransform;
                float height = rectTransform.rect.height;
                Manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(_collectionStackId, rectTransform.position, Vector3.up * (height * 0.5f));
            }
            else
            {
                Manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x508e720
        private void ShowRewardCellTooltip(PointerEventData eventData, bool pressed)
        {
            if (pressed)
            {
                RectTransform rectTransform = _container.RewardCell.transform as RectTransform;
                float height = rectTransform.rect.height;
                Manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(_rewardStackId, rectTransform.position, Vector3.up * (height * 0.5f));
            }
            else
            {
                Manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x508e89c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x508e8a4
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x508db60
        private void Attach()
        {
            _collection.CollectionItemChanged += OnCollectionItemChanged;
            _collection.Completed += OnCompleted;
            _collection.Built += OnBuilt;
            _container.StackDrop.OnDropStack += OnDropStack;
            Manager.ModelView.SecondsRate.OnTick += OnTick;
            _container.ClaimButton.onClick.AddListener(OnClaimClick);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.RewardCell.AddOnTapAction(ShowRewardCellTooltip);
            _container.CollectionCell.AddOnTapAction(ShowCollectionCellTooltip);
            _attached = true;
        }

        // PORTED_RVA: 0x508e8ac
        private void Detach()
        {
            if (!_attached)
            {
                return;
            }
            _collection.CollectionItemChanged -= OnCollectionItemChanged;
            _collection.Completed -= OnCompleted;
            _collection.Built -= OnBuilt;
            _container.StackDrop.OnDropStack -= OnDropStack;
            Manager.ModelView.SecondsRate.OnTick -= OnTick;
            _container.ClaimButton.onClick.RemoveListener(OnClaimClick);
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.RewardCell.RemoveOnTapAction(ShowRewardCellTooltip);
            _container.CollectionCell.RemoveOnTapAction(ShowCollectionCellTooltip);
            _attached = false;
        }

        // PORTED_RVA: 0x508e03c
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }
            _buttonsHandler = null;
            if (_characterViewer != null)
            {
                _characterViewer.Dispose();
            }
            _characterViewer = null;
            if (_container)
            {
                _container.StackDrop.Dispose();
                _container = null;
            }
            CallDisposed();
        }

        // PORTED_RVA: 0x508ec40
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x508ec44
        public WardrobeSkinCollectionDialog()
        {
        }
    }
}
