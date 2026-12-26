// PORTED_CLASS: Assets.Core.Extensions.RandomExtensions
using System.Linq;

namespace Assets.Core.Extensions
{
    public static class RandomExtensions
    {
        // PORTED_RVA: 0x6801ba0
        public static T GetRandomElement<T>(this global::Assets.Core.Models.Randoms.IRandomModel randomModel, global::System.Collections.Generic.IEnumerable<global::System.ValueTuple<T, double>> elements) where T : class
        {
            using (elements.ToListFromPool(out global::System.Collections.Generic.List<global::System.ValueTuple<T, double>> list))
            {
                double totalWeight = list.Sum(pair => pair.Item2);
                double sum = 0.0;
                double target = totalWeight * randomModel.GetValue01();
                foreach (global::System.ValueTuple<T, double> pair in list)
                {
                    sum += pair.Item2;
                    if (sum >= target)
                    {
                        return pair.Item1;
                    }
                }
                return null;
            }
        }

        // PORTED_RVA: 0x6801fac
        public static bool TryExtractRandomElement<T>(this global::System.Random random, global::System.Collections.Generic.IList<global::System.ValueTuple<T, double>> elements, out T result)
        {
            result = default;
            double totalWeight = elements.Sum(pair => pair.Item2);
            if (totalWeight <= 0.0)
            {
                return false;
            }
            double sum = 0.0;
            double target = totalWeight * random.NextDouble();
            for (int i = 0; i < elements.Count; i++)
            {
                global::System.ValueTuple<T, double> pair = elements[i];
                if (pair.Item2 > 0.0)
                {
                    sum += pair.Item2;
                    if (sum > target)
                    {
                        result = pair.Item1;
                        int lastIndex = elements.Count - 1;
                        global::System.ValueTuple<T, double> last = elements[lastIndex];
                        global::System.ValueTuple<T, double> current = elements[i];
                        elements[i] = last;
                        elements[lastIndex] = current;
                        elements.RemoveAt(elements.Count - 1);
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
