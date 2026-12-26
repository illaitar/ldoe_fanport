// PORTED_CLASS: Assets.Core.Any.OutputController
using System;
using Assets.Core.Game.Battle.Location.SunLight;
using UnityEngine;

namespace Assets.Core.Any
{
    public class OutputController : MonoBehaviour
    {
        private Vector2Int _currentResolution;
        private Resolution _current;
        private ValueTuple<Vector2Int, Vector2Int, Vector2Int, ScreenOrientation, Rect, bool, bool, ValueTuple<bool, bool, int>> _lastScreenState;

        // PORTED_RVA: 0x5319c30
        public event Action<Vector2Int> ResolutionChanged;

        // PORTED_RVA: 0x53231e4
        public Vector2Int CurrentResolution => _currentResolution;

        // PORTED_RVA: 0x53231ec
        public float AspectRatio => (float)_currentResolution.y / _currentResolution.x;

        // PORTED_RVA: 0x5323200
        private void Awake()
        {
            _currentResolution = new Vector2Int(Screen.height, Screen.width);
            _current = Screen.currentResolution;
        }

        // PORTED_RVA: 0x5323244
        private void Update()
        {
            ScreenResolutionHelper.RefreshResolution();
            int width = Screen.width;
            int height = Screen.height;
            if (width > 0 && height > 0)
            {
                Resolution currentResolution = Screen.currentResolution;
                if (_currentResolution.x != height
                    || _currentResolution.y != width
                    || _current.height != currentResolution.height
                    || _current.width != currentResolution.width)
                {
                    _current = currentResolution;
                    _currentResolution = new Vector2Int(height, width);
                    ResolutionChanged?.Invoke(_currentResolution);
                }
            }
        }

        // PORTED_RVA: 0x5323338
        private void LogScreenState()
        {
            Display main = Display.main;
            var state = (
                new Vector2Int(Screen.width, Screen.height),
                new Vector2Int(main.systemWidth, main.systemHeight),
                new Vector2Int(main.renderingWidth, main.renderingHeight),
                Screen.orientation,
                Screen.safeArea,
                Screen.autorotateToPortrait,
                Screen.autorotateToPortraitUpsideDown,
                Screen.autorotateToLandscapeLeft,
                Screen.autorotateToLandscapeRight,
                QualitySettings.GetQualityLevel()
            );
            if (!_lastScreenState.Equals(state))
            {
                _lastScreenState = state;
            }
        }

        // PORTED_RVA: 0x5323580
        public OutputController()
        {
        }
    }
}
