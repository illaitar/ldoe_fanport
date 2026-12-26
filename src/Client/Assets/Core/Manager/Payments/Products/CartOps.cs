// PORTED_CLASS: Assets.Core.Manager.Payments.Products.CartOps
using System.Collections.Generic;
using Assets.Core.Extensions;
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Products
{
    public class CartOps : ICart
    {
        // PORTED_RVA: 0x5812d9c
        public CartOps()
        {
        }

        // PORTED_RVA: 0x5816480
        public IReadOnlyList<CartItem> Items()
        {
            return CollectionExtension.EmptyList<CartItem>.Instance;
        }
    }
}
