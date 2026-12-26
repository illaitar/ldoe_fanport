// PORTED_CLASS: Framework.Legacy.Core.Now.SetNow
namespace Framework.Legacy.Core.Now
{
    public class SetNow : Now, ISetNow, INow
    {
        private long _time;

        public override double Get
        {
            // PORTED_RVA: 0x88ed7b8
            get => _time;
        }

        // PORTED_RVA: 0x88ed7c4
        public void Set(long time)
        {
            _time = time;
        }

        // PORTED_RVA: 0x88ed7cc
        public SetNow()
        {
        }
    }
}
