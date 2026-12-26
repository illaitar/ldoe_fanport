// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffCellController : global::Assets.Core.Game.ControllerBase
    {
        private const int OneBuffState = 0;
        private const int ManyBuffsState = 1;
        private const double SameInstanceToleranceSeconds = 2d;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffCellContainer _container;
        private global::Assets.Core.Models.PlayerPerks.ItemPerkGroup _group;
        private int _visibleIndex;
        private string _perkId;
        private int _grade;
        private double _endTs;
        private double _barStartTs;
        private bool _isPermanent;
        private global::Assets.Core.Models.Users.BuffProgressModel _buffProgress;

        // PORTED_RVA: 0x4cfb90c
        public event global::System.Action<global::Assets.Core.Models.PlayerPerks.ItemPerkGroup, int> Clicked;

        // PORTED_RVA: 0x4cfba6c
        public void Init(global::Assets.Core.Models.PlayerPerks.ItemPerkGroup group, global::Assets.Core.Models.Users.BuffProgressModel buffProgress)
        {
            _buffProgress = buffProgress;
            _group = group;
            _container.ClickButton.onClick.AddListener(OnClicked);
        }

        // PORTED_RVA: 0x4cfbb2c
        public void Show(int visibleIndex, int count, global::Assets.Core.Models.Effects.ActiveItemPerkInfo oldestPerk, double now)
        {
            _visibleIndex = visibleIndex;
            _container.StateGroup.State = (int)_group;
            if (count >= 2)
            {
                _container.Amount.SetText(count.ToString());
                _container.AmountState.State = ManyBuffsState;
            }
            else
            {
                _container.AmountState.State = OneBuffState;
            }

            if (_perkId != oldestPerk.PerkId || _grade != oldestPerk.Grade || IsAnotherInstance(oldestPerk))
            {
                bool isSwitch = false;
                if (_perkId != null)
                {
                    isSwitch = oldestPerk.EndTs > _endTs + SameInstanceToleranceSeconds;
                    _buffProgress.Clear(GetBuffKey(_perkId, _grade));
                }

                _perkId = oldestPerk.PerkId;
                _grade = oldestPerk.Grade;
                _endTs = oldestPerk.EndTs;
                _isPermanent = oldestPerk.IsPermanent;
                _barStartTs = ResolveBarStartTs(oldestPerk, isSwitch, now);
            }

            _container.gameObject.SetActive(true);
            SetBarFill(ComputeBarFill(now));
        }

        // PORTED_RVA: 0x4cfbf94
        public void Hide()
        {
            if (_perkId != null)
            {
                _buffProgress.Clear(GetBuffKey(_perkId, _grade));
            }
            _perkId = null;
            _container.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x4cfbd60
        private bool IsAnotherInstance(global::Assets.Core.Models.Effects.ActiveItemPerkInfo perk)
        {
            if (perk.IsPermanent)
            {
                return false;
            }
            return global::System.Math.Abs(perk.EndTs - _endTs) > SameInstanceToleranceSeconds;
        }

        // PORTED_RVA: 0x4cfbe60
        private double ResolveBarStartTs(global::Assets.Core.Models.Effects.ActiveItemPerkInfo perk, bool isSwitch, double now)
        {
            double startTs = perk.EndTs - perk.TotalSeconds;
            if (perk.IsPermanent)
            {
                return startTs;
            }

            string key = GetBuffKey(perk.PerkId, perk.Grade);
            if (isSwitch)
            {
                _buffProgress.SetStartTs(key, now);
                return now;
            }

            if (_buffProgress.TryGetStartTs(key, out double savedStartTs) && savedStartTs > startTs && savedStartTs < perk.EndTs)
            {
                return savedStartTs;
            }

            return startTs;
        }

        // PORTED_RVA: 0x4cfbde4
        private static string GetBuffKey(string perkId, int grade)
        {
            return string.Format("{0}#{1}", perkId, grade);
        }

        // PORTED_RVA: 0x4cfc008
        public void Tick(double now)
        {
            if (_perkId == null)
            {
                return;
            }
            SetBarFill(ComputeBarFill(now));
        }

        // PORTED_RVA: 0x4cfbf18
        private float ComputeBarFill(double now)
        {
            if (_isPermanent)
            {
                return 1f;
            }
            double remaining = _endTs - now;
            if (remaining <= 0.0)
            {
                return 0f;
            }
            double duration = _endTs - _barStartTs;
            if (duration <= 0.0)
            {
                return 0f;
            }
            return global::UnityEngine.Mathf.Clamp01((float)(remaining / duration));
        }

        // PORTED_RVA: 0x4cfbf70
        private void SetBarFill(float fillAmount)
        {
            _container.Bar.fillAmount = fillAmount;
        }

        // PORTED_RVA: 0x4cfc070
        private void OnClicked()
        {
            Clicked?.Invoke(_group, _visibleIndex);
        }

        // PORTED_RVA: 0x4cfc094
        public override void Dispose()
        {
            _container.ClickButton.onClick.RemoveListener(OnClicked);
        }

        // PORTED_RVA: 0x4cfc12c
        public BuffCellController()
        {
        }
    }
}
