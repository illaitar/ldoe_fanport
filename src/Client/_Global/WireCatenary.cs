// PORTED_CLASS: WireCatenary
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.LineRenderer))]
public class WireCatenary : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.RangeAttribute(0.05f, 1f)]
    public float Radius = 0.2f;
    [global::UnityEngine.RangeAttribute(1.5f, 100f)]
    public float Catenary = 10f;
    [global::UnityEngine.RangeAttribute(-0.5f, 3f)]
    public float Intensity = 1f;
    public float Resolution = 2f;
    public global::UnityEngine.Transform StartPoint;
    public global::UnityEngine.Transform EndPoint;
    private global::UnityEngine.LineRenderer _lineRenderer;

    // PORTED_RVA: 0x44afad8
    private void Awake()
    {
        _lineRenderer = GetComponent<global::UnityEngine.LineRenderer>();
    }

    // PORTED_RVA: 0x44afb30
    private void Update()
    {
        Generate();
    }

    // PORTED_RVA: 0x44b0048
    private float CosH(float t)
    {
        return (global::UnityEngine.Mathf.Exp(t) + global::UnityEngine.Mathf.Exp(-t)) * 0.5f;
    }

    // PORTED_RVA: 0x44b0080
    public float CalculateCatenary(float a, float x)
    {
        return a * CosH(x / a);
    }

    // PORTED_RVA: 0x44afb34
    public void Generate()
    {
        if (_lineRenderer == null)
        {
            _lineRenderer = GetComponent<global::UnityEngine.LineRenderer>();
        }

        float totalDist = global::UnityEngine.Vector3.Distance(StartPoint.position, EndPoint.position);
        int count = (int)(totalDist / Resolution + 1f);
        global::UnityEngine.Vector3[] positions = new global::UnityEngine.Vector3[count];
        positions[0] = StartPoint.position;
        positions[count - 1] = EndPoint.position;
        global::UnityEngine.Vector3 dir = (EndPoint.position - StartPoint.position).normalized;
        float edgeCatenary = CalculateCatenary(Catenary, -totalDist * 0.5f);

        for (int i = 1; i < count - 1; i++)
        {
            float step = global::UnityEngine.Vector3.Distance(StartPoint.position, EndPoint.position) / (count - 1);
            float d = step * i;
            global::UnityEngine.Vector3 pos = StartPoint.position + dir * d;
            pos.y -= Intensity * (edgeCatenary - CalculateCatenary(Catenary, d - totalDist * 0.5f));
            positions[i] = pos;
        }

        _lineRenderer.positionCount = positions.Length;
        _lineRenderer.widthMultiplier = Radius;
        for (int i = 0; i < positions.Length; i++)
        {
            _lineRenderer.SetPosition(i, positions[i]);
        }
    }

    // PORTED_RVA: 0x44b00c4
    private void OnValidate()
    {
        Generate();
    }

    // PORTED_RVA: 0x44b00c8
    public WireCatenary()
    {
    }
}
