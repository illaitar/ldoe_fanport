using System;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class LogCounter
    {
        private readonly Action<int> _action;
        private int _counter;
        private bool _isCalled;

        public LogCounter(Action<int> action)
        {
            _action = action;
        }

        public void Inc()
        {
            if (!_isCalled)
            {
                _counter++;
            }
        }

        public void Call()
        {
            if (_action != null && !_isCalled)
            {
                _isCalled = true;
                _action(_counter);
            }
        }
    }
}
