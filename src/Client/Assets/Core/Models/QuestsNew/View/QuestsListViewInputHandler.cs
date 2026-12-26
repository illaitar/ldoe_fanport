// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestsListViewInputHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestsListViewInputHandler
    {
        private readonly QuestsListViewContainer _container;
        private readonly IReadOnlyDictionary<string, QuestViewController> _itemsControllers;

        // PORTED_RVA: 0x5c6cd1c
        public QuestsListViewInputHandler(QuestsListViewContainer container, IReadOnlyDictionary<string, QuestViewController> itemsControllers)
        {
            _container = container;
            _itemsControllers = itemsControllers;
        }

        // PORTED_RVA: 0x5c6d1fc
        public void OnQuestFocusRequested(int index)
        {
            if (_container.ScrollRect == null)
            {
                return;
            }

            QuestViewController controller = _itemsControllers.Values.FirstOrDefault(c => c.CachedTransform.GetSiblingIndex() == index);
            if (controller == null)
            {
                return;
            }

            if (_container.ExpandStateGroup.State == 0)
            {
                _container.ExpandStateGroup.State = 1;
            }

            ScrollToGivenQuest((RectTransform)controller.CachedTransform);
            controller.FocusQuest();
        }

        // PORTED_RVA: 0x5c6d1a4
        public void OnQuestsListOpenRequested()
        {
            _container.ExpandStateGroup.State = _container.ExpandStateGroup.State == 0 ? 1 : 0;
        }

        // PORTED_RVA: 0x5c70710
        private void ScrollToGivenQuest(RectTransform questTransform)
        {
            Vector3[] viewportCorners = new Vector3[4];
            Vector3[] questCorners = new Vector3[4];
            _container.Viewport.GetWorldCorners(viewportCorners);
            questTransform.GetWorldCorners(questCorners);

            if (!ScrollToPositionRequired(viewportCorners, questCorners))
            {
                return;
            }

            int direction = GetDirectionFromViewportCenterToQuest(viewportCorners, questCorners);
            float distance = FindVerticalDistanceToQuest(direction, viewportCorners, questCorners, _container.ItemsRoot.worldToLocalMatrix);
            float scrollVelocity = FindApproximateScrollVelocity(distance, direction, _container.ScrollRect.decelerationRate);
            Vector2 velocity = new Vector2(0f, scrollVelocity);
            _container.ScrollRect.velocity = velocity;
            _container.StartCoroutine(ReapplyVelocityIfScrollRectWasResetBySpringMotion(velocity));
        }

        // PORTED_RVA: 0x5c70ad8
        private float FindVerticalDistanceToQuest(int direction, IReadOnlyList<Vector3> viewportCorners, IReadOnlyList<Vector3> questCorners, Matrix4x4 contentWorldToLocal)
        {
            Vector3 viewportCorner;
            Vector3 questCorner;
            if (direction == -1)
            {
                viewportCorner = viewportCorners[0];
                questCorner = questCorners[0];
            }
            else
            {
                viewportCorner = viewportCorners[1];
                questCorner = questCorners[1];
            }

            float viewportLocalY = contentWorldToLocal.MultiplyPoint3x4(viewportCorner).y;
            float questLocalY = contentWorldToLocal.MultiplyPoint3x4(questCorner).y;
            return Mathf.Abs(Mathf.Abs(viewportLocalY) - Mathf.Abs(questLocalY));
        }

        // PORTED_RVA: 0x5c708ac
        private bool ScrollToPositionRequired(IReadOnlyList<Vector3> viewportCorners, IReadOnlyList<Vector3> questCorners)
        {
            return questCorners[0].y < viewportCorners[0].y || questCorners[1].y > viewportCorners[1].y;
        }

        // PORTED_RVA: 0x5c70a98
        private int GetDirectionFromViewportCenterToQuest(IReadOnlyList<Vector3> viewportCorners, IReadOnlyList<Vector3> questCorners)
        {
            Vector2 viewportMiddle = GetWorldMiddlePointOfRectTransform(viewportCorners);
            Vector2 questMiddle = GetWorldMiddlePointOfRectTransform(questCorners);
            return (int)Mathf.Sign(questMiddle.y - viewportMiddle.y);
        }

        // PORTED_RVA: 0x5c70df0
        private Vector2 GetWorldMiddlePointOfRectTransform(IReadOnlyList<Vector3> worldCorners)
        {
            float x = worldCorners[0].x + Mathf.Abs(worldCorners[1].x - worldCorners[2].x) * 0.5f;
            float y = worldCorners[0].y + Mathf.Abs(worldCorners[0].y - worldCorners[1].y) * 0.5f;
            return new Vector2(x, y);
        }

        // PORTED_RVA: 0x5c70d28
        private float FindApproximateScrollVelocity(float distance, int directionToQuest, float decelerationRate)
        {
            float baseVelocity = Mathf.Abs(Mathf.Log(decelerationRate)) * distance;
            return (baseVelocity + baseVelocity * 0.035f) * -directionToQuest;
        }

        // PORTED_RVA: 0x5c70d70
        private IEnumerator ReapplyVelocityIfScrollRectWasResetBySpringMotion(Vector2 velocity)
        {
            yield return new WaitForEndOfFrame();
            if (_container.ScrollRect.velocity.y < 1f)
            {
                _container.ScrollRect.velocity = velocity;
            }
        }
    }
}
