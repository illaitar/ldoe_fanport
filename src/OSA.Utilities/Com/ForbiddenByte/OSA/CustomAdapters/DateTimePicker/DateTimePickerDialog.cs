// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker
{
    public class DateTimePickerDialog : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private bool _AutoInit;
        [global::UnityEngine.SerializeField]
        private bool _DisplaySelectedDateAsShort;
        [global::UnityEngine.SerializeField]
        private bool _DisplaySelectedTimeAsShort;
        [global::UnityEngine.TooltipAttribute("If true, animations won't be affected by Time.timeScale")]
        [global::UnityEngine.SerializeField]
        private bool _UseUnscaledTime = true;
        private const float SCROLL_DURATION1 = 0.2f;
        private const float SCROLL_DURATION2 = 0.35f;
        private const float SCROLL_DURATION3 = 0.5f;
        private const float ANIM_DURATION = 0.25f;
        private const float DEFAULT_WIDTH = 660f;
        private const float DEFAULT_HEIGHT = 330f;
        private global::UnityEngine.Transform _DatePanel;
        private global::UnityEngine.Transform _TimePanel;
        private global::UnityEngine.UI.Text _SelectedDateText;
        private global::UnityEngine.UI.Text _SelectedTimeText;
        private bool _Initialized;
        private global::System.Nullable<global::System.DateTime> _DateToInitWith;
        private bool _Animating;
        private float _AnimStart;
        private float _AnimEnd;
        private float _AnimStartTime;
        private global::System.Action _ActionOnAnimDone;
        private global::UnityEngine.CanvasGroup _CanvasGroup;
        private global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter[] _AllAdapters = new global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter[6];
        public event global::System.Action<global::System.DateTime> OnDateSelected;
        public global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter DayAdapter { get; private set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter MonthAdapter { get; private set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter YearAdapter { get; private set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter HourAdapter { get; private set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter MinuteAdapter { get; private set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter SecondAdapter { get; private set; }

        // PORTED_RVA: 0x904da3c
        public global::System.DateTime SelectedValue
        {
            get
            {
                return new global::System.DateTime(
                    YearAdapter.SelectedValue,
                    MonthAdapter.SelectedValue,
                    DayAdapter.SelectedValue,
                    HourAdapter.SelectedValue,
                    MinuteAdapter.SelectedValue,
                    SecondAdapter.SelectedValue);
            }
        }

        // PORTED_RVA: 0x904daa8
        private float AnimElapsedTime01
        {
            get
            {
                float t = global::UnityEngine.Mathf.Clamp01((Time - _AnimStartTime) / ANIM_DURATION);
                return t * t * t * t;
            }
        }

        // PORTED_RVA: 0x904db20
        private float AnimCurrentFloat
        {
            get => global::UnityEngine.Mathf.Lerp(_AnimStart, _AnimEnd, AnimElapsedTime01);
        }

        // PORTED_RVA: 0x904db08
        private float Time
        {
            get => _UseUnscaledTime ? global::UnityEngine.Time.unscaledTime : global::UnityEngine.Time.time;
        }

        // PORTED_RVA: 0x904db60
        public static global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog Show(global::System.Action<global::System.DateTime> onSelected)
        {
            return Show(global::System.DateTime.Now, onSelected);
        }

        // PORTED_RVA: 0x904dbe0
        public static global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog Show(global::System.Action<global::System.DateTime> onSelected, string prefabPathInResources)
        {
            return Show(global::System.DateTime.Now, onSelected, prefabPathInResources);
        }

        // PORTED_RVA: 0x904dbcc
        public static global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog Show(global::System.DateTime startingDate, global::System.Action<global::System.DateTime> onSelected)
        {
            return Show(startingDate, onSelected, DEFAULT_WIDTH, DEFAULT_HEIGHT);
        }

        // PORTED_RVA: 0x904dc5c
        public static global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog Show(global::System.DateTime startingDate, global::System.Action<global::System.DateTime> onSelected, string prefabPathInResources)
        {
            return Show(startingDate, onSelected, DEFAULT_WIDTH, DEFAULT_HEIGHT, prefabPathInResources);
        }

        // PORTED_RVA: 0x904dc70
        public static global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog Show(global::System.DateTime startingDate, global::System.Action<global::System.DateTime> onSelected, float width, float height)
        {
            return Show(startingDate, onSelected, width, height, "Com.ForbiddenByte.OSA/" + typeof(global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog).Name);
        }

        // PORTED_RVA: 0x904dd44
        public static global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog Show(global::System.DateTime startingDate, global::System.Action<global::System.DateTime> onSelected, float width, float height, string prefabPathInResources)
        {
            var go = global::UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(prefabPathInResources));
            var dialog = go.GetComponent<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog>();
            var canvas = global::UnityEngine.Object.FindObjectOfType<global::UnityEngine.Canvas>();
            if (!canvas)
                throw new global::Com.ForbiddenByte.OSA.Core.OSAException(typeof(global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerDialog).Name + ": no Canvas was found in the scene");

            var canvasRT = canvas.transform as global::UnityEngine.RectTransform;
            var rt = dialog.transform as global::UnityEngine.RectTransform;
            rt.SetParent(canvasRT, false);
            rt.SetAsLastSibling();
            dialog._DateToInitWith = startingDate;
            if (onSelected != null)
                dialog.OnDateSelected += onSelected;

            rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(global::UnityEngine.RectTransform.Edge.Left, (canvasRT.rect.width - width) * 0.5f, width);
            rt.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(global::UnityEngine.RectTransform.Edge.Top, (canvasRT.rect.height - height) * 0.5f, height);
            return dialog;
        }

        // PORTED_RVA: 0x904e084
        private void Awake()
        {
            _CanvasGroup = GetComponent<global::UnityEngine.CanvasGroup>();
            _CanvasGroup.alpha = 0f;
            _AnimEnd = 1f;
            _AnimStartTime = Time;
            _Animating = true;
        }

        // PORTED_RVA: 0x904e128
        private void Start()
        {
            var adapters = transform.Find("Adapters");
            _DatePanel = adapters.Find("Date");
            _DatePanel.GetComponentAtPath("SelectedIndicatorText", out _SelectedDateText);
            _AllAdapters[0] = DayAdapter = _DatePanel.GetComponentAtPath<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter>("Panel/Day");
            _AllAdapters[1] = MonthAdapter = _DatePanel.GetComponentAtPath<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter>("Panel/Month");
            _AllAdapters[2] = YearAdapter = _DatePanel.GetComponentAtPath<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter>("Panel/Year");

            _TimePanel = adapters.Find("Time");
            _TimePanel.GetComponentAtPath("SelectedIndicatorText", out _SelectedTimeText);
            _AllAdapters[3] = HourAdapter = _TimePanel.GetComponentAtPath<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter>("Panel/Hour");
            _AllAdapters[4] = MinuteAdapter = _TimePanel.GetComponentAtPath<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter>("Panel/Minute");
            _AllAdapters[5] = SecondAdapter = _TimePanel.GetComponentAtPath<global::Com.ForbiddenByte.OSA.CustomAdapters.DateTimePicker.DateTimePickerAdapter>("Panel/Second");

            for (int i = 0; i < _AllAdapters.Length; ++i)
                _AllAdapters[i].Parameters.UseUnscaledTime = _UseUnscaledTime;

            if (_AutoInit)
                ExecuteAfter(0.2f, AutoInit);
        }

        // PORTED_RVA: 0x904e638
        private void Update()
        {
            if (_Animating)
            {
                _CanvasGroup.alpha = AnimCurrentFloat;
                if (AnimElapsedTime01 == 1f)
                {
                    _Animating = false;
                    if (_ActionOnAnimDone != null)
                        _ActionOnAnimDone();
                }
                return;
            }

            if (!_Initialized)
                return;

            var selected = SelectedValue;
            _SelectedDateText.text = _DisplaySelectedDateAsShort ? selected.ToShortDateString() : selected.ToLongDateString();
            _SelectedTimeText.text = _DisplaySelectedTimeAsShort ? selected.ToShortTimeString() : selected.ToLongTimeString();
        }

        // PORTED_RVA: 0x904e8a4
        public void InitWithNow()
        {
            InitWithDate(global::System.DateTime.Now);
        }

        // PORTED_RVA: 0x904e904
        public void InitWithDate(global::System.DateTime dateTime)
        {
            StopAnimations();
            _DateToInitWith = null;
            UnregisterAutoCorrection();

            int done = 0;
            int targetDone = 2;
            global::System.Action onDone = () =>
            {
                if (++done == targetDone)
                {
                    _Initialized = true;
                    RegisterAutoCorrection();
                }
            };

            YearAdapter.ResetItems(3000, false, false);
            YearAdapter.SmoothScrollTo(dateTime.Year - 1, SCROLL_DURATION1, 0.5f, 0.5f, null, null, false);

            MonthAdapter.ResetItems(12, false, false);
            MonthAdapter.SmoothScrollTo(dateTime.Month - 1, SCROLL_DURATION2, 0.5f, 0.5f, null, null, false);

            DayAdapter.ResetItems(global::System.DateTime.DaysInMonth(dateTime.Year, dateTime.Month), false, false);
            DayAdapter.SmoothScrollTo(dateTime.Day - 1, SCROLL_DURATION3, 0.5f, 0.5f, null, onDone, true);

            SecondAdapter.ResetItems(60, false, false);
            SecondAdapter.SmoothScrollTo(dateTime.Second, SCROLL_DURATION1, 0.5f, 0.5f, null, null, false);

            MinuteAdapter.ResetItems(60, false, false);
            MinuteAdapter.SmoothScrollTo(dateTime.Minute, SCROLL_DURATION2, 0.5f, 0.5f, null, null, false);

            HourAdapter.ResetItems(24, false, false);
            HourAdapter.SmoothScrollTo(dateTime.Hour, SCROLL_DURATION3, 0.5f, 0.5f, null, onDone, true);
        }

        // PORTED_RVA: 0x904ee6c
        public void ReturnCurrent()
        {
            _AnimStart = _CanvasGroup.alpha;
            _AnimEnd = 0f;
            _AnimStartTime = Time;
            _Animating = true;
            _ActionOnAnimDone = () =>
            {
                _ActionOnAnimDone = null;
                if (OnDateSelected != null)
                    OnDateSelected(SelectedValue);
                global::UnityEngine.Object.Destroy(gameObject);
            };
        }

        // PORTED_RVA: 0x904ef28
        private void AutoInit()
        {
            _DateToInitWith = _DateToInitWith ?? global::System.DateTime.Now;
            InitWithDate(_DateToInitWith.Value);
        }

        // PORTED_RVA: 0x904ed9c
        private void UnregisterAutoCorrection()
        {
            YearAdapter.OnSelectedValueChanged -= OnYearChanged;
            MonthAdapter.OnSelectedValueChanged -= OnMonthChanged;
        }

        // PORTED_RVA: 0x904f018
        private void RegisterAutoCorrection()
        {
            YearAdapter.OnSelectedValueChanged += OnYearChanged;
            MonthAdapter.OnSelectedValueChanged += OnMonthChanged;
        }

        // PORTED_RVA: 0x904f0e8
        private void OnYearChanged(int year)
        {
            OnMonthChanged(MonthAdapter.SelectedValue);
        }

        // PORTED_RVA: 0x904f100
        private void OnMonthChanged(int month)
        {
            int selectedDay = DayAdapter.SelectedValue;
            int daysInMonth = global::System.DateTime.DaysInMonth(YearAdapter.SelectedValue, month);
            if (daysInMonth == DayAdapter.GetItemsCount())
                return;

            DayAdapter.ResetItems(daysInMonth, false, false);
            DayAdapter.ScrollTo(global::System.Math.Min(daysInMonth, selectedDay) - 1, 0.5f, 0.5f);
        }

        // PORTED_RVA: 0x904ecc4
        private void StopAnimations()
        {
            for (int i = 0; i < _AllAdapters.Length; ++i)
            {
                var adapter = _AllAdapters[i];
                if (adapter)
                    adapter.CancelAllAnimations();
            }
        }

        // PORTED_RVA: 0x904e618
        private void ExecuteAfter(float seconds, global::System.Action action)
        {
            StartCoroutine(ExecuteAfterCoroutine(seconds, action));
        }

        // PORTED_RVA: 0x904f23c
        private global::System.Collections.IEnumerator ExecuteAfterCoroutine(float seconds, global::System.Action action)
        {
            if (seconds > 0f)
            {
                yield return null;
                yield return null;
            }

            if (_UseUnscaledTime)
                yield return new global::UnityEngine.WaitForSecondsRealtime(seconds);
            else
                yield return new global::UnityEngine.WaitForSeconds(seconds);

            action();
        }

        // PORTED_RVA: 0x904f2fc
        public DateTimePickerDialog()
        {
        }
    }
}
