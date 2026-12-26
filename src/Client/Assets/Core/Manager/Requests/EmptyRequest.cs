namespace Assets.Core.Manager.Requests
{
    public class EmptyRequest : Request
    {
        public EmptyRequest()
            : base(string.Empty, string.Empty, null, null, null, 0f)
        {
        }

        public override void Load()
        {
        }

        public override bool CheckLoaded(double deltaTime)
        {
            return false;
        }

        public override string GetResponse()
        {
            return string.Empty;
        }

        public override string GetErrorResponse()
        {
            return string.Empty;
        }

        public override string GetError()
        {
            return string.Empty;
        }

        protected override void OnFinish()
        {
            if (_callbackError != null)
            {
                _callbackError(this, GetError());
            }
            if (_callback != null)
            {
                _callback(this, GetResponse());
            }
        }
    }
}
