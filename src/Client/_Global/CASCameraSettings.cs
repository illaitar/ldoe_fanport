// PORTED_CLASS: CASCameraSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.CreateAssetMenuAttribute(fileName = "CASCameraSettingsArray", menuName = "ScriptableObjects/CameraSettingsArray", order = 2)]
public class CASCameraSettings : global::UnityEngine.ScriptableObject
{
    public global::UnityEngine.Vector3 defaultRotation;
    public global::UnityEngine.Vector3 defaultPosition;
    public global::UnityEngine.Vector3 lookAtPosition = new global::UnityEngine.Vector3(0f, 1f, 0f);
    public bool cameraSpring;
    public bool othographic;
    public float FOV;
    public bool allowXRotation;
    public float cameraSpeedX;
    public float cameraSpeedY;
    public float zoomSpeed;
    public float panningSpeedY;
    public float minZoom;
    public float maxZoom;
    public float defaultZoom;

    // PORTED_RVA: 0x44ab9b0
    public CASCameraSettings()
    {
    }
}
