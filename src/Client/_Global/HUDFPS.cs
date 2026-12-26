// PORTED_CLASS: HUDFPS
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.AddComponentMenu("Utilities/HUDFPS")]
public class HUDFPS : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Rect startRect;
    public bool updateColor = true;
    public bool allowDrag = true;
    public float frequency = 0.5f;
    public int nbDecimal = 1;
    private float accum;
    private int frames;
    private global::UnityEngine.Color color = global::UnityEngine.Color.white;
    private string sFPS = "";
    private global::UnityEngine.GUIStyle style;
    private bool isPositionInitialized;

    // PORTED_RVA: 0x44a34d0
    public HUDFPS()
    {
    }
}
