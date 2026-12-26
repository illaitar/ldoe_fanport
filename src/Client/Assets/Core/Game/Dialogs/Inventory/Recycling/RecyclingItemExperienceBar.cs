// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingItemExperienceBar
namespace Assets.Core.Game.Dialogs.Inventory.Recycling
{
    public class RecyclingItemExperienceBar : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText Caption;
        public global::TMPro.CustomText LevelAmount;
        public global::TMPro.CustomText LevelAmountInc;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Icon;
        public global::UnityEngine.UI.Image BarImage;
        public global::UnityEngine.UI.Image IncBarImage;
        protected global::Assets.Core.Models.Resources.IExperienceResource _resource;
        protected global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x50a9f80
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Resources.IExperienceResource resource)
        {
            _manager = manager;
            _resource = resource;
            var resView = _manager.References.ResourceViewDescriptions[_resource.Id];
            Caption.text = global::I2.Loc.LocalizationManager.GetTranslation(resView.Name);
            Icon.sprite = _manager.LoadManager.GetSprite(resView.Icon);
            _resource.AmountChanged += OnAmountChanged;
            _resource.LevelChanged += OnLevelChanged;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, true);
            UpdateResource(true);
        }

        // PORTED_RVA: 0x50abc24
        private void OnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateResource(false);
        }

        // PORTED_RVA: 0x50abc2c
        private void OnLevelChanged(global::Assets.Core.Models.Resources.IResource resource, int oldvalue, int newvalue)
        {
            UpdateResource(false);
        }

        // PORTED_RVA: 0x50ab884
        private void UpdateResource(bool immediate)
        {
            LevelAmount.text = _resource.CurrentLevelIndex == _resource.Levels.Count - 1
                ? global::I2.Loc.LocalizationManager.GetTranslation("ui_short_maximum")
                : (_resource.CurrentLevelIndex + 1).ToString();
            if (LevelAmountInc != null)
            {
                LevelAmountInc.text = string.Empty;
            }
            UpdateBar(CalculateExperiencePercent((int)_resource.GetAmount()), immediate);
        }

        // PORTED_RVA: 0x50a5f2c
        protected virtual void UpdateBar(float newBarAmount, bool immediate)
        {
            BarImage.fillAmount = newBarAmount;
            IncBarImage.fillAmount = newBarAmount;
        }

        // PORTED_RVA: 0x50aa2cc
        public void SetIncBarFillAmount(int inc)
        {
            if (_resource.CurrentLevelIndex == _resource.Levels.Count - 1)
            {
                IncBarImage.fillAmount = 0f;
                if (LevelAmountInc != null)
                {
                    LevelAmountInc.text = string.Empty;
                }
                return;
            }
            int currentAmount = (int)_resource.GetAmount();
            IncBarImage.fillAmount = CalculateExperiencePercent(currentAmount + inc);
            int targetLevel = GetLevel(currentAmount + inc);
            int diff = targetLevel - _resource.CurrentLevelIndex;
            if (LevelAmountInc != null)
            {
                LevelAmountInc.text = diff > 0 ? "+" + diff.ToString() : string.Empty;
            }
        }

        // PORTED_RVA: 0x50abed4
        private int GetLevel(int newAmount)
        {
            for (int i = 0; i < _resource.Levels.Count; i++)
            {
                if (newAmount < _resource.Levels[i].ExperienceAmount)
                {
                    return i;
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x50abc34
        protected float CalculateExperiencePercent(int resourceAmount)
        {
            int levelIndex = _resource.CurrentLevelIndex;
            int prevExp = levelIndex == 0 ? 0 : _resource.Levels[levelIndex - 1].ExperienceAmount;
            int curExp = _resource.Levels[levelIndex].ExperienceAmount;
            return 1f - (float)(curExp - resourceAmount) / (float)(curExp - prevExp);
        }

        // PORTED_RVA: 0x50a629c
        public override void Dispose()
        {
            if (_resource != null)
            {
                _resource.AmountChanged -= OnAmountChanged;
                _resource.LevelChanged -= OnLevelChanged;
                _resource = null;
            }
            if (Root.activeSelf)
            {
                Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x50a6484
        public RecyclingItemExperienceBar()
        {
        }
    }
}
