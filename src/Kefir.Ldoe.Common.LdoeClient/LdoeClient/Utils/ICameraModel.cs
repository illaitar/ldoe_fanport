// PORTED_CLASS: LdoeClient.Utils.ICameraModel
using System;
using Models.Maths;

namespace LdoeClient.Utils
{
    public interface ICameraModel
    {
        event Action<float> PitchAngleChanged;
        event Action<float> DistanceChanged;
        float PitchAngle { set; }
        float Distance { get; set; }
        Vector2D SwipeVector { get; set; }
        Vector2D GridScale { set; }
        void Reset();
        void OnPinchStart(float targetCameraDistance);
        void OnPinchProceed(float totalMagnitudePinch);
    }
}
