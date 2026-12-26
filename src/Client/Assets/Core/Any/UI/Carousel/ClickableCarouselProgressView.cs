// PORTED_CLASS: Assets.Core.Any.UI.Carousel.ClickableCarouselProgressView
using System;

namespace Assets.Core.Any.UI.Carousel
{
    public abstract class ClickableCarouselProgressView : CarouselProgressView
    {
        public abstract event Action<int> ElementClicked;

        // PORTED_RVA: 0x5334888
        protected ClickableCarouselProgressView()
        {
        }
    }
}
