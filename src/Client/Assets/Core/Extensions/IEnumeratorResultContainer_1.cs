// PORTED_CLASS: Assets.Core.Extensions.IEnumeratorResultContainer`1
namespace Assets.Core.Extensions
{
    public class IEnumeratorResultContainer<T>
    {
        private T _result;

        // PORTED_RVA: 0x6c9e288
        public void SetResult(T result)
        {
            _result = result;
        }

        // PORTED_RVA: 0x6c9e290
        public T GetResult()
        {
            return _result;
        }

        // PORTED_RVA: 0x6c9e298
        public IEnumeratorResultContainer()
        {
        }
    }
}
