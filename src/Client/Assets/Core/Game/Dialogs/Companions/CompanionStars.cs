// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionStars
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal static class CompanionStars
    {
        // PORTED_RVA: 0x5306324
        public static void Draw(VisualElement stars, int rank, int maxRank, bool isNextHighlighted, string nextName = null)
        {
            while (stars.childCount < maxRank)
            {
                VisualElement star = new VisualElement
                {
                    pickingMode = PickingMode.Ignore
                };
                star.AddToClassList(CompanionViewNames.StarClass);
                star.Add(CreatePart(CompanionViewNames.StarGlowClass));
                star.Add(CreatePart(CompanionViewNames.StarIconClass));
                star.Add(CreatePart(CompanionViewNames.StarBurstClass));
                stars.Add(star);
            }

            for (int i = 0; i < stars.childCount; i++)
            {
                VisualElement star = stars[i];
                UiToolkitViewUtils.SetDisplayed(star, i < maxRank);
                star.EnableInClassList(CompanionViewNames.StarActiveClass, i < rank);
                bool isNext = isNextHighlighted && rank == i;
                star.EnableInClassList(CompanionViewNames.StarNextClass, isNext);
                star.name = isNext ? nextName : null;
                VisualElement burst = star.Q(CompanionViewNames.StarBurstClass);
                if (burst != null)
                {
                    burst.name = null;
                }
            }
        }

        // PORTED_RVA: 0x5312fd4
        private static VisualElement CreatePart(string className)
        {
            VisualElement part = new VisualElement
            {
                pickingMode = PickingMode.Ignore
            };
            part.AddToClassList(className);
            return part;
        }
    }
}
