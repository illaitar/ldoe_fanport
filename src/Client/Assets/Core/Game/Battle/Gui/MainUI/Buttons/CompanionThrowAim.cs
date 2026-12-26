// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionThrowAim
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public sealed class CompanionThrowAim
    {
        private readonly Vector3[] _localArc = new Vector3[CompanionThrowReach.ArcSegments + 1];
        private readonly LineRenderer _trajectory;

        // PORTED_RVA: 0x4d04aa4
        public CompanionThrowReach Reach { get; }

        // PORTED_RVA: 0x4d04aac
        private CompanionThrowAim(GameManager manager, Transform parent, CompanionThrowReach reach, string trajectoryPrefab)
        {
            Reach = reach;
            if (string.IsNullOrEmpty(trajectoryPrefab))
            {
                return;
            }

            LineRenderer prefab = manager.LoadManager.GetLoader(LoaderType.Sfx).GetComponent<LineRenderer>(trajectoryPrefab);
            _trajectory = Object.Instantiate(prefab, parent);
            _trajectory.positionCount = _localArc.Length;
            _trajectory.gameObject.SetActive(true);
        }

        // PORTED_RVA: 0x4d00d5c
        public static CompanionThrowAim TryCreate(GameManager manager, Transform parent, string throwActionId, string trajectoryPrefab)
        {
            CompanionThrowReach reach = CompanionThrowReach.TryCreate(manager.References, throwActionId);
            return reach == null ? null : new CompanionThrowAim(manager, parent, reach, trajectoryPrefab);
        }

        // PORTED_RVA: 0x4d013f8
        public void Show(Vector3 thrower, Vector3 point)
        {
            if (_trajectory == null)
            {
                return;
            }

            Vector3 start = thrower + CompanionThrowReach.HandOffset;
            Reach.FillArc(start, point);
            Vector3[] arc = Reach.Arc;
            for (int i = 0; i < arc.Length; i++)
            {
                _localArc[i] = arc[i] - start;
            }

            _trajectory.transform.position = start;
            _trajectory.SetPositions(_localArc);
        }

        // PORTED_RVA: 0x4d01c24
        public void SetColor(Color color)
        {
            if (_trajectory == null)
            {
                return;
            }

            Color startColor = _trajectory.startColor;
            _trajectory.startColor = new Color(color.r, color.g, color.b, startColor.a);
            Color endColor = _trajectory.endColor;
            _trajectory.endColor = new Color(color.r, color.g, color.b, endColor.a);
        }

        // PORTED_RVA: 0x4d01d1c
        public void Destroy()
        {
            if (_trajectory != null)
            {
                Object.Destroy(_trajectory.gameObject);
            }
        }
    }
}
