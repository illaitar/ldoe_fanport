// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.OSAProactiveNavigator

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.Core.SubComponents;

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    [RequireComponent(typeof(IOSA))]
    public class OSAProactiveNavigator : Selectable
    {
        [Tooltip("Note that if the OSA has looping active, you'll only be able to reach the transversal selectables (i.e. left/right for a vertical ScrollView)")]
        [SerializeField]
        private Selectables _Selectables = new Selectables();

        [Tooltip("What to do when the user navigates to a direction for which you didn't specify a selectable?")]
        [SerializeField]
        private OnNoSelectableSpecifiedEnum _OnNoSelectableSpecified;

        [Tooltip("This is a workaround to prevent the navigation from skipping the first item when entering OSA from outside, in case your items also contain an inner navigation logic using Unity's built-in system. Default is 0.4")]
        [SerializeField]
        private float _JoystickInputMultiplier = 0.3f;

        [Tooltip("See description of 'JoystickInputMultiplier'. The same thing applies here, but for arrows")]
        [SerializeField]
        private float _ArrowsInputMultiplier = 1f;

        [Tooltip("If at extremity and moving futher, the item at the other extremity will be selected. This will supersede the selectables you set in your item or in the Selectables section of this script")]
        [SerializeField]
        private bool _LoopAtExtremity;

        private IOSA _OSA;
        private SelectionWatcher _SelectionWatcher;
        private BaseNavigationManager _NavManager;
        private bool _Initialized;
        private float _LastInputProcessingUnscaledTime;
        private Vector2 _ScrollStartInputVec;
        private float _ScrollStartInputVecUnscaledTime;
        private NavEvents _LastNav = new NavEvents();
        private ScrollStateEnum _ScrollState;

        private ViewsHolderFinder ViewsHolderFinder
        {
            // PORTED_RVA: 0x9035720
            get { return _NavManager.ViewsHolderFinder; }
        }

        private ScrollStateEnum ScrollState
        {
            // PORTED_RVA: 0x9035738
            get { return _ScrollState; }
            // PORTED_RVA: 0x9035740
            set { _ScrollState = value; }
        }

        // PORTED_RVA: 0x9035748
        protected override void Awake()
        {
            base.Awake();
            _OSA = GetComponent(typeof(IOSA)) as IOSA;
            if (_OSA == null)
                throw new OSAException("OSAProactiveNavigatior: OSA component not found on this game object");

            SetNotInteractable();
        }

        // PORTED_RVA: 0x90358b8
        private void Update()
        {
            if (!Application.isPlaying)
                return;

            if (!_Initialized)
            {
                if (_OSA.IsInitialized)
                    InitializeOnOSAReady();
                return;
            }

            bool navEnabled = _OSA.BaseParameters.Navigation.Enabled;
            _SelectionWatcher.Enabled = navEnabled;
            _SelectionWatcher.OnUpdate();
            if (!navEnabled)
            {
                EnterState_NoneIfNeeded();
                return;
            }

            CheckNav();
        }

        // PORTED_RVA: 0x9035a60
        private void InitializeOnOSAReady()
        {
            SetNotInteractable();
            _NavManager = _OSA.GetBaseNavigationManager();
            if (_Selectables.SyncAllProvidedSelectables)
                _Selectables.SyncProvidedSelectables(this);

            _SelectionWatcher = new SelectionWatcher();
            _SelectionWatcher.NewObjectSelected += SelectionWatcher_NewObjectSelected;
            _Initialized = true;
        }

        // PORTED_RVA: 0x90361a0
        private void SelectionWatcher_NewObjectSelected(GameObject lastGO, GameObject newGO)
        {
            if (newGO == gameObject)
            {
                HandleOnOSASelected(lastGO);
                return;
            }

            if (_LastNav.New.Selectable && _LastNav.New.Selectable.gameObject == newGO)
                return;

            HandleUnityBuiltinNavSelection(lastGO, newGO);
        }

        // PORTED_RVA: 0x9036374
        private void HandleOnOSASelected(GameObject lastSelectedGO)
        {
            if (_OSA.VisibleItemsCount == 0)
                return;

            Selectable closest;
            AbstractViewsHolder containingVH;
            if (!GetClosestSelectableFromOSAsVHs(lastSelectedGO, out closest, out containingVH))
                return;

            Selectable lastSelectable = lastSelectedGO.GetComponent<Selectable>();
            AbstractViewsHolder lastVH = ViewsHolderFinder.GetViewsHolderFromSelectedGameObject(lastSelectedGO);
            SetOrFindNextSelectable(closest, Vector3.one, lastSelectable, lastVH);
            EnterState_WaitingForInitial();
        }

        // PORTED_RVA: 0x90362dc
        private void HandleUnityBuiltinNavSelection(GameObject _, GameObject newGO)
        {
            Selectable s = newGO.GetComponent<Selectable>();
            AbstractViewsHolder vh = ViewsHolderFinder.GetViewsHolderFromSelectedGameObject(newGO);
            _LastNav.OnNewEvent_UnityBuiltinNav(s, vh, NavMoveType.UNKNOWN);
        }

        // PORTED_RVA: 0x9036144
        private void EnterState_NoneIfNeeded()
        {
            if (ScrollState != ScrollStateEnum.NONE)
            {
                ScrollState = ScrollStateEnum.NONE;
                _ScrollStartInputVec = Vector2.zero;
            }
        }

        // PORTED_RVA: 0x9036d10
        private void EnterState_WaitingForInitial()
        {
            _ScrollStartInputVecUnscaledTime = Time.unscaledTime;
            _ScrollStartInputVec = GetCurrentInputVector();
            ScrollState = ScrollStateEnum.WAITING_FOR_FIRST_DELAY;
        }

        // PORTED_RVA: 0x9035bd8
        private void CheckNav()
        {
            Selectable curSelectable;
            AbstractViewsHolder curSelectableVH;
            if (!NavPreChecks(out curSelectable, out curSelectableVH))
                return;

            Vector3 inputVec = GetCurrentInputVector();
            Navigation.Mode navMode = curSelectable.navigation.mode;
            NavEvent lastNew = _LastNav.New;
            if (lastNew.Selectable)
            {
                if (((int)lastNew.Type < 2 && lastNew.Selectable == curSelectable)
                    || ((int)lastNew.Type >= 2 && lastNew.IsUnityBuiltinEvent))
                {
                    if (!DidEnoughTimePassSinceBoundaryCrossinEventOrPreEvent(lastNew))
                        return;
                }
            }

            if (!_OSA.IsVertical)
                return;

            Selectable nextSelectable;
            Vector3 autoDir;
            if (Math.Abs(inputVec.x) <= Math.Abs(inputVec.y))
            {
                int ySign = Math.Sign(inputVec.y);
                int nextOSAItemDirSign = -ySign;
                Selectable explicitSelectable;
                if (nextOSAItemDirSign < 0)
                {
                    explicitSelectable = curSelectable.navigation.selectOnUp;
                    nextSelectable = _Selectables.Up;
                    autoDir = Vector3.up;
                }
                else
                {
                    explicitSelectable = curSelectable.navigation.selectOnDown;
                    nextSelectable = _Selectables.Down;
                    autoDir = Vector3.down;
                }

                if (curSelectableVH != null)
                {
                    if (navMode == Navigation.Mode.Explicit && explicitSelectable)
                        return;

                    int itemsCount = _OSA.GetItemsCount();
                    int extremityItemIndex = nextOSAItemDirSign < 0 ? 0 : itemsCount - 1;
                    int itemIndex = curSelectableVH.ItemIndex;
                    if (itemIndex == extremityItemIndex)
                    {
                        if (!_LoopAtExtremity)
                        {
                            SetOrFindNextSelectable(nextSelectable, autoDir, curSelectable, curSelectableVH);
                            return;
                        }
                        itemIndex = (itemsCount - 1 + ySign) - extremityItemIndex;
                    }

                    nextSelectable = FindVHSelectableInDirectionOrDefault(itemIndex, nextOSAItemDirSign, extremityItemIndex, this, nextSelectable);
                }
                else
                {
                    if (navMode != Navigation.Mode.Explicit || !explicitSelectable || explicitSelectable != this)
                        return;
                    nextSelectable = null;
                }
            }
            else
            {
                int xSign = Math.Sign(inputVec.x);
                Selectable explicitSelectable;
                if (xSign < 0)
                {
                    explicitSelectable = curSelectable.navigation.selectOnLeft;
                    nextSelectable = _Selectables.Left;
                    autoDir = Vector3.left;
                }
                else
                {
                    explicitSelectable = curSelectable.navigation.selectOnRight;
                    nextSelectable = _Selectables.Right;
                    autoDir = Vector3.right;
                }

                if (curSelectableVH == null)
                {
                    if (navMode != Navigation.Mode.Explicit || !explicitSelectable || explicitSelectable != this)
                        return;
                    nextSelectable = null;
                }
                else
                {
                    if (navMode == Navigation.Mode.Explicit && explicitSelectable)
                        return;
                }
            }

            SetOrFindNextSelectable(nextSelectable, autoDir, curSelectable, curSelectableVH);
        }

        // PORTED_RVA: 0x9037230
        private Selectable FindVHSelectableInDirectionOrDefault(int itemIndex, int nextOSAItemDirSign, int extremityItemIndex, Selectable curSelectable, Selectable defaultSelectable)
        {
            Selectable found = null;
            int iterations = 0;
            while (!found)
            {
                if (itemIndex == extremityItemIndex)
                    return defaultSelectable;

                itemIndex += nextOSAItemDirSign;
                _OSA.BringToView(itemIndex, null);
                _OSA.BringToView(itemIndex, null);
                BaseItemViewsHolder vh = _OSA.GetBaseItemViewsHolderIfVisible(itemIndex);
                if (vh == null)
                    return defaultSelectable;

                List<Selectable> selectables = new List<Selectable>();
                vh.root.GetComponentsInChildren<Selectable>(selectables);
                found = GetClosestActiveSelectable(selectables, curSelectable.gameObject);
                iterations++;
                if (iterations == 1000)
                    return found;
            }
            return found;
        }

        // PORTED_RVA: 0x9036ec0
        private bool NavPreChecks(out Selectable curSelectable, out AbstractViewsHolder curSelectableVH)
        {
            if (_OSA.BaseParameters.effects.LoopItems)
                throw new NotImplementedException("loop items nav");

            curSelectable = null;
            curSelectableVH = null;
            if (_OSA.VisibleItemsCount == 0 || !EventSystem.current)
            {
                EnterState_NoneIfNeeded();
                return false;
            }

            curSelectable = GetCurrentSelectable();
            if (!curSelectable)
            {
                EnterState_NoneIfNeeded();
                return false;
            }

            Vector3 inputVec = GetCurrentInputVector();
            if (!CheckInputStrength(inputVec))
                return false;

            curSelectableVH = ViewsHolderFinder.GetViewsHolderFromSelectedGameObject(curSelectable.gameObject);
            return CheckScrollState(curSelectable, inputVec, curSelectableVH);
        }

        // PORTED_RVA: 0x90377a8
        private bool CheckInputStrength(Vector2 inputVec)
        {
            bool strong = Math.Abs(inputVec.x) >= 0.15f || Math.Abs(inputVec.y) >= 0.15f;
            if (!strong)
                EnterState_NoneIfNeeded();
            return strong;
        }

        // PORTED_RVA: 0x9037838
        private bool CheckScrollState(Selectable curSelectable, Vector2 inputVec, AbstractViewsHolder curSelectableVH)
        {
            Navigation.Mode mode = curSelectable.navigation.mode;
            if (mode == Navigation.Mode.Horizontal || mode == Navigation.Mode.Vertical || mode == Navigation.Mode.Automatic)
            {
                EnterState_NoneIfNeeded();
                return false;
            }

            int curSign;
            bool prevSameAxis;
            float prevAxisVal;
            if (Math.Abs(inputVec.y) <= Math.Abs(inputVec.x))
            {
                curSign = Math.Sign(inputVec.x);
                prevSameAxis = Math.Abs(_ScrollStartInputVec.y) <= Math.Abs(_ScrollStartInputVec.x);
                prevAxisVal = _ScrollStartInputVec.x;
            }
            else
            {
                curSign = Math.Sign(inputVec.y);
                prevSameAxis = Math.Abs(_ScrollStartInputVec.x) < Math.Abs(_ScrollStartInputVec.y);
                prevAxisVal = _ScrollStartInputVec.y;
            }

            bool sameDir = prevSameAxis && Math.Sign(prevAxisVal) == curSign;
            if (ScrollState == ScrollStateEnum.SCROLLING)
            {
                if (sameDir)
                    return CheckAndUpdateInputFrequency();
                ScrollState = ScrollStateEnum.NONE;
                return true;
            }

            if (ScrollState == ScrollStateEnum.WAITING_FOR_FIRST_DELAY)
            {
                if (!sameDir)
                {
                    EnterState_NoneIfNeeded();
                    return false;
                }
                if (Time.unscaledTime - _ScrollStartInputVecUnscaledTime < 0.4f)
                    return false;
                ScrollState = ScrollStateEnum.SCROLLING;
                return true;
            }

            if (ScrollState == ScrollStateEnum.NONE)
            {
                EnterState_WaitingForInitial();
                return true;
            }

            return true;
        }

        // PORTED_RVA: 0x90379c4
        private bool CheckAndUpdateInputFrequency()
        {
            float maxActionsPerSec = _NavManager.GetMaxInputModuleActionsPerSecondToExpect();
            float minDelay = maxActionsPerSec == 0f ? 0.1f : 1f / maxActionsPerSec;
            float elapsed = Time.unscaledTime - _LastInputProcessingUnscaledTime;
            if (elapsed >= minDelay)
            {
                _LastInputProcessingUnscaledTime = Time.unscaledTime;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x90368a8
        private void SetOrFindNextSelectable(Selectable nextSelectable, Vector3 findNextSelectableAuto_Vector, Selectable curSelectable, AbstractViewsHolder curSelectableVH)
        {
            EventSystem eventSystem = EventSystem.current;
            AbstractViewsHolder nextVH = null;
            if (nextSelectable)
            {
                nextVH = ViewsHolderFinder.GetViewsHolderFromSelectedGameObject(nextSelectable.gameObject);
            }
            else if (_OnNoSelectableSpecified == OnNoSelectableSpecifiedEnum.AUTO_FIND)
            {
                if (curSelectableVH == null)
                {
                    GetClosestSelectableFromOSAsVHs(curSelectable.gameObject, out nextSelectable, out nextVH);
                }
                else
                {
                    nextSelectable = curSelectable.FindSelectable(findNextSelectableAuto_Vector);
                    nextVH = nextSelectable ? ViewsHolderFinder.GetViewsHolderFromSelectedGameObject(nextSelectable.gameObject) : null;
                }
            }
            else
            {
                nextSelectable = null;
                nextVH = null;
            }

            if (curSelectable != _LastNav.New.Selectable)
                throw new OSAException("[Please report this full error] Expecting curSelectable == _LastNavCommand.New.Selectable; curSelectable = " + curSelectable + ", _LastNav.New.Selectable = " + _LastNav.New.Selectable + ", _LastNav.New = " + _LastNav.New);

            if (!nextSelectable)
                return;

            NavMoveType moveType;
            if (curSelectableVH == null)
            {
                moveType = nextVH != null ? NavMoveType.ENTER_OSA : NavMoveType.UNKNOWN;
            }
            else
            {
                moveType = nextVH != null ? NavMoveType.UNKNOWN : NavMoveType.EXIT_OSA;
                if (_LastNav.New.IsUnityBuiltinEvent && nextVH == null && ScrollState != ScrollStateEnum.SCROLLING)
                {
                    if (!DidEnoughTimePassSinceBoundaryCrossinEventOrPreEvent(_LastNav.New))
                        return;
                }
            }

            eventSystem.SetSelectedGameObject(nextSelectable.gameObject);
            _LastNav.OnNewEvent_OSANav(nextSelectable, nextVH, moveType);
        }

        // PORTED_RVA: 0x9035858
        private void SetNotInteractable()
        {
            targetGraphic = null;
            image = null;
            Navigation nav = navigation;
            nav.mode = Navigation.Mode.None;
            navigation = nav;
        }

        // PORTED_RVA: 0x9036510
        private bool GetClosestSelectableFromOSAsVHs(GameObject fromGO, out Selectable selectable, out AbstractViewsHolder containingVH)
        {
            List<Selectable> selectables = new List<Selectable>();
            Dictionary<Selectable, AbstractViewsHolder> map = new Dictionary<Selectable, AbstractViewsHolder>();
            for (int i = 0; i < _OSA.VisibleItemsCount; i++)
            {
                BaseItemViewsHolder vh = _OSA.GetBaseItemViewsHolder(i);
                Selectable[] vhSelectables = vh.root.GetComponentsInChildren<Selectable>();
                for (int j = 0; j < vhSelectables.Length; j++)
                {
                    Selectable s = vhSelectables[j];
                    selectables.Add(s);
                    map[s] = vh;
                }
            }

            Selectable closest = GetClosestActiveSelectable(selectables, fromGO);
            if (closest)
            {
                selectable = closest;
                containingVH = map[closest];
                return true;
            }

            selectable = null;
            containingVH = null;
            return false;
        }

        // PORTED_RVA: 0x90374e0
        private Selectable GetClosestActiveSelectable(List<Selectable> selectables, GameObject fromGO)
        {
            if (selectables.Count == 0)
                return fromGO.GetComponent<Selectable>().FindSelectable(GetCurrentInputVector());

            Vector3 fromPos = fromGO.transform.position;
            selectables.Sort((a, b) => (int)Math.Round((Vector3.Distance(fromPos, a.transform.position) - Vector3.Distance(fromPos, b.transform.position)) * 50f));
            for (int i = 0; i < selectables.Count; i++)
            {
                Selectable s = selectables[i];
                if (CanSelect(s))
                    return s;
            }
            return null;
        }

        // PORTED_RVA: 0x9037a38
        private bool CanSelect(Selectable s)
        {
            return s.interactable;
        }

        // PORTED_RVA: 0x9036d44
        private Vector3 GetCurrentInputVector()
        {
            bool downArrow = Input.GetKey(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.DownArrow);
            bool upArrow = Input.GetKey(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.UpArrow);
            bool leftArrow = Input.GetKey(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.LeftArrow);
            bool rightArrow = Input.GetKey(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.RightArrow);

            bool vertArrow = upArrow || downArrow;
            bool horArrow = rightArrow || leftArrow;

            string[] joysticks = Input.GetJoystickNames();
            float defaultMult = (joysticks != null && joysticks.Length > 0) ? _JoystickInputMultiplier : _ArrowsInputMultiplier;

            float vert = Input.GetAxis("Vertical");
            float vertMult = vertArrow ? _ArrowsInputMultiplier : defaultMult;

            float hor = Input.GetAxis("Horizontal");
            float horMult = horArrow ? _ArrowsInputMultiplier : defaultMult;

            return new Vector3(hor * horMult, vert * vertMult, 0f);
        }

        // PORTED_RVA: 0x90376b8
        private Selectable GetCurrentSelectable()
        {
            EventSystem cur = EventSystem.current;
            if (!cur.currentSelectedGameObject)
                return null;

            Selectable s = cur.currentSelectedGameObject.GetComponent<Selectable>();
            return s ? s : null;
        }

        // PORTED_RVA: 0x9037194
        private bool DidEnoughTimePassSinceBoundaryCrossinEventOrPreEvent(NavEvent ev)
        {
            float minTime = Math.Max(0.05f, Time.unscaledDeltaTime * 5f);
            return ev.ElapsedUnscaledTime >= minTime;
        }

        // PORTED_RVA: 0x9037a4c
        public OSAProactiveNavigator()
        {
        }
    }
}
