// PORTED_CLASS: Framework.Legacy.Core.Now.Now
namespace Framework.Legacy.Core.Now
{
    public abstract class Now : INow
    {
        public abstract double Get { get; }

        // PORTED_RVA: 0x88ed6b8
        protected Now()
        {
        }
    }
}
