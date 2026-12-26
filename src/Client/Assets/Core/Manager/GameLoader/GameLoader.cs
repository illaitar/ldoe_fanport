namespace Assets.Core.Manager.GameLoader
{
    public class GameLoader
    {
        private readonly global::System.Collections.Generic.Queue<global::Core.Manager.GameLoader.GameLoadSteps.IGameLoadStep> _loadSteps =
            new global::System.Collections.Generic.Queue<global::Core.Manager.GameLoader.GameLoadSteps.IGameLoadStep>();
        private global::Core.Manager.GameLoader.GameLoadSteps.IGameLoadStep _currentStep = global::Core.Manager.GameLoader.GameLoadSteps.CompletedStep.Instance;
        private global::System.DateTime _startLoadStep;
        private global::System.DateTime _startLoad;
        private string _category;
        private bool _waitingLoadingScreenHide;
        private int _stepNumber;
        private readonly global::Assets.Core.Manager.ILoadStepAnalyticsSender _loadStepAnalyticsSender;
        private readonly global::Assets.Core.Manager.GameManager _manager;

        public event global::System.Action Completed;
        public event global::System.Action Failed;

        public bool Loading { get; private set; }

        public string CurrentLoadStepId => _currentStep.StepId;

        public GameLoader(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            _loadStepAnalyticsSender = new global::Assets.Core.Manager.LoadStepAnalyticsSender(
                manager,
                new global::Assets.Core.Manager.LoadStepEndpointAnalyticsSender());
        }

        public void AddLoadStep(global::Core.Manager.GameLoader.GameLoadSteps.IGameLoadStep loadStep)
        {
            _loadSteps.Enqueue(loadStep);
        }

        public void Update()
        {
            if (!Loading || !_currentStep.Completed)
            {
                return;
            }

            if (_currentStep.Failed)
            {
                Loading = false;
                CallFailed();
                return;
            }

            if (_currentStep != global::Core.Manager.GameLoader.GameLoadSteps.CompletedStep.Instance)
            {
                global::System.DateTime utcNow = global::System.DateTime.UtcNow;
                _loadStepAnalyticsSender.SendLoadStepEvent(
                    _currentStep.StepId,
                    _currentStep.StepDescription,
                    _startLoadStep,
                    utcNow,
                    _currentStep.StepAdditionalData);
            }

            if (_loadSteps.Count == 0)
            {
                Loading = false;
                _waitingLoadingScreenHide = true;
                CallCompleted();
            }
            else
            {
                _currentStep = _loadSteps.Dequeue();
                ShowCurrentStep();
                _currentStep.Load();
                _startLoadStep = global::System.DateTime.UtcNow;
            }
        }

        public void ReportLoadingScreenHidden()
        {
            if (_waitingLoadingScreenHide)
            {
                _waitingLoadingScreenHide = false;
            }
        }

        public void Load(string categoryForAnalytics)
        {
            _loadStepAnalyticsSender.SetCategoryForAnalytics(categoryForAnalytics);
            _category = categoryForAnalytics;
            _startLoad = global::System.DateTime.UtcNow;
            _waitingLoadingScreenHide = false;
            Loading = true;
            _stepNumber = 0;
            _currentStep = global::Core.Manager.GameLoader.GameLoadSteps.CompletedStep.Instance;
        }

        private void ShowCurrentStep()
        {
            _stepNumber++;
            _manager.LoadingScreensManager.DefaultScreen.SetLoadingInfo(
                string.Format("{0:D2}. {1}", _stepNumber, _currentStep.StepId));
            global::Assets.Core.Manager.CrashlyticsManager.SetSystemLog(_currentStep.StepId);
        }

        private static long ElapsedMilliseconds(global::System.DateTime start)
        {
            return (long)(global::System.DateTime.UtcNow - start).TotalMilliseconds;
        }

        public void Unpause()
        {
            if (_currentStep != null)
            {
                _currentStep.Unpause();
            }
        }

        private void CallCompleted()
        {
            Completed?.Invoke();
        }

        private void CallFailed()
        {
            Failed?.Invoke();
        }
    }
}
