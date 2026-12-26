using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Common.Layout
{
    [AddComponentMenu("UICommon/Adjustable Grid Layout Group")]
    public class AdjustableGridLayoutGroup : GridLayoutGroup
    {
        public override void SetLayoutHorizontal()
        {
            SetCellsAlongAxis(0);
        }

        public override void SetLayoutVertical()
        {
            SetCellsAlongAxis(1);
        }

        private void SetCellsAlongAxis(int axis)
        {
            int count = rectChildren.Count;
            if (axis == 0)
            {
                for (int i = 0; i < count; i++)
                {
                    RectTransform rect = rectChildren[i];
                    m_Tracker.Add(this, rect, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta);
                    rect.anchorMin = Vector2.up;
                    rect.anchorMax = Vector2.up;
                    rect.sizeDelta = cellSize;
                }
                return;
            }

            float width = rectTransform.rect.size.x;
            float height = rectTransform.rect.size.y;

            int cellCountX = 1;
            int cellCountY = 1;
            if (m_Constraint == Constraint.FixedColumnCount)
            {
                cellCountX = m_ConstraintCount;
                if (count > cellCountX)
                {
                    cellCountY = count / cellCountX + (count % cellCountX > 0 ? 1 : 0);
                }
            }
            else if (m_Constraint == Constraint.FixedRowCount)
            {
                cellCountY = m_ConstraintCount;
                if (count > cellCountY)
                {
                    cellCountX = count / cellCountY + (count % cellCountY > 0 ? 1 : 0);
                }
            }
            else
            {
                if (cellSize.x + spacing.x <= 0f)
                {
                    cellCountX = int.MaxValue;
                }
                else
                {
                    cellCountX = Mathf.Max(1, Mathf.FloorToInt((width - padding.horizontal + spacing.x + 0.001f) / (cellSize.x + spacing.x)));
                }

                if (cellSize.y + spacing.y <= 0f)
                {
                    cellCountY = int.MaxValue;
                }
                else
                {
                    cellCountY = Mathf.Max(1, Mathf.FloorToInt((height - padding.vertical + spacing.y + 0.001f) / (cellSize.y + spacing.y)));
                }
            }

            int cornerX = (int)startCorner % 2;
            int cornerY = (int)startCorner / 2;

            int cellsPerMainAxis;
            int actualCellCountX;
            int actualCellCountY;
            if (startAxis == Axis.Horizontal)
            {
                cellsPerMainAxis = cellCountX;
                actualCellCountX = Mathf.Clamp(cellCountX, 1, count);
                actualCellCountY = Mathf.Clamp(cellCountY, 1, Mathf.CeilToInt((float)count / cellsPerMainAxis));
            }
            else
            {
                cellsPerMainAxis = cellCountY;
                actualCellCountY = Mathf.Clamp(cellCountY, 1, count);
                actualCellCountX = Mathf.Clamp(cellCountX, 1, Mathf.CeilToInt((float)count / cellsPerMainAxis));
            }

            int lastCellsCount = count % cellsPerMainAxis;
            Vector2 requiredSpace = new Vector2(
                actualCellCountX * cellSize.x + (actualCellCountX - 1) * spacing.x,
                actualCellCountY * cellSize.y + (actualCellCountY - 1) * spacing.y);
            Vector2 startOffset = new Vector2(
                GetStartOffset(0, requiredSpace.x),
                GetStartOffset(1, requiredSpace.y));

            if (lastCellsCount == 0)
            {
                lastCellsCount = cellsPerMainAxis;
            }

            int actualLastCellsCountX = startAxis == Axis.Horizontal ? lastCellsCount : actualCellCountX;
            int actualLastCellsCountY = startAxis == Axis.Vertical ? lastCellsCount : actualCellCountY;
            Vector2 lastRequiredSpace = new Vector2(
                actualLastCellsCountX * cellSize.x + (actualLastCellsCountX - 1) * spacing.x,
                actualLastCellsCountY * cellSize.y + (actualLastCellsCountY - 1) * spacing.y);
            Vector2 lastStartOffset = new Vector2(
                GetStartOffset(0, lastRequiredSpace.x),
                GetStartOffset(1, lastRequiredSpace.y));

            for (int i = 0; i < count; i++)
            {
                Vector2 offset = i >= count - lastCellsCount ? lastStartOffset : startOffset;
                int positionX;
                int positionY;
                if (startAxis == Axis.Horizontal)
                {
                    positionX = i % cellsPerMainAxis;
                    positionY = i / cellsPerMainAxis;
                }
                else
                {
                    positionX = i / cellsPerMainAxis;
                    positionY = i % cellsPerMainAxis;
                }

                if (cornerX == 1)
                {
                    positionX = actualCellCountX - 1 - positionX;
                }
                if (cornerY == 1)
                {
                    positionY = actualCellCountY - 1 - positionY;
                }

                SetChildAlongAxis(rectChildren[i], 0, offset.x + (cellSize.x + spacing.x) * positionX);
                SetChildAlongAxis(rectChildren[i], 1, offset.y + (cellSize.y + spacing.y) * positionY);
            }
        }
    }
}
