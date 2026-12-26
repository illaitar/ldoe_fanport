// PORTED_CLASS: Models.InterpolateTableFunction.InterpolateTableFunction
using System.Collections.Generic;

namespace Models.InterpolateTableFunction
{
    public class InterpolateTableFunction : IInterpolateTableFunction
    {
        private readonly IList<(int, float)> _items;

        // PORTED_RVA: 0x8c111e0
        public InterpolateTableFunction(IList<(int, float)> items)
        {
            _items = items;
        }
    }
}
