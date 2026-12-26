using Framework.Legacy.Core.Either;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class ClientSyncVersionProcessor
    {
        private readonly string _versionSync;
        private readonly RequestManager _requestManager;
        private ClientSyncVersionRequest _currentRequest;

        public ClientSyncVersionProcessor(string versionSync, RequestManager requestManager)
        {
            _versionSync = versionSync;
            _requestManager = requestManager;
        }

        public void Start()
        {
            if (_currentRequest != null)
            {
                _currentRequest.Cancel();
            }
            _currentRequest = new ClientSyncVersionRequest(_requestManager, _versionSync);
        }

        public bool IsCompleted()
        {
            if (_currentRequest == null)
            {
                return false;
            }
            return _currentRequest.Stage == ClientSyncVersionRequest.StageEnum.Complete
                || _currentRequest.Stage == ClientSyncVersionRequest.StageEnum.Cancelled;
        }

        public void Reset()
        {
            if (_currentRequest != null)
            {
                _currentRequest.Cancel();
            }
            _currentRequest = null;
        }

        public IEither<string, string> GetResult()
        {
            if (_currentRequest == null)
            {
                return null;
            }
            return _currentRequest.Result;
        }

        public void Update()
        {
            if (_currentRequest != null && _currentRequest.Stage == ClientSyncVersionRequest.StageEnum.Ready)
            {
                _currentRequest.Start();
            }
        }
    }
}
