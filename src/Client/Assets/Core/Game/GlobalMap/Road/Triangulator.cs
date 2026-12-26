// PORTED_CLASS: Assets.Core.Game.GlobalMap.Road.Triangulator
namespace Assets.Core.Game.GlobalMap.Road
{
    public class Triangulator
    {
        private global::System.Collections.Generic.List<global::UnityEngine.Vector2> m_points = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();

        // PORTED_RVA: 0x483e634
        public Triangulator(global::UnityEngine.Vector2[] points)
        {
            m_points = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>(points);
        }

        // PORTED_RVA: 0x483e708
        public int[] Triangulate()
        {
            global::System.Collections.Generic.List<int> indices = new global::System.Collections.Generic.List<int>();
            int n = m_points.Count;
            if (n < 3)
            {
                return indices.ToArray();
            }
            int[] V = new int[n];
            if (Area() > 0f)
            {
                for (int v = 0; v < n; v++)
                {
                    V[v] = v;
                }
            }
            else
            {
                for (int v = 0; v < n; v++)
                {
                    V[v] = (n - 1) - v;
                }
            }
            int nv = n;
            int count = 2 * nv;
            for (int v = nv - 1; nv > 2; )
            {
                if (count-- <= 0)
                {
                    return indices.ToArray();
                }
                int u = v;
                if (nv <= u)
                {
                    u = 0;
                }
                v = u + 1;
                if (nv <= v)
                {
                    v = 0;
                }
                int w = v + 1;
                if (nv <= w)
                {
                    w = 0;
                }
                if (Snip(u, v, w, nv, V))
                {
                    int a = V[u];
                    int b = V[v];
                    int c = V[w];
                    indices.Add(a);
                    indices.Add(b);
                    indices.Add(c);
                    for (int s = v, t = v + 1; t < nv; s++, t++)
                    {
                        V[s] = V[t];
                    }
                    nv--;
                    count = 2 * nv;
                }
            }
            indices.Reverse();
            return indices.ToArray();
        }

        // PORTED_RVA: 0x483eaa8
        private float Area()
        {
            int n = m_points.Count;
            float A = 0f;
            for (int p = n - 1, q = 0; q < n; p = q++)
            {
                global::UnityEngine.Vector2 pval = m_points[p];
                global::UnityEngine.Vector2 qval = m_points[q];
                A += pval.x * qval.y - qval.x * pval.y;
            }
            return A * 0.5f;
        }

        // PORTED_RVA: 0x483eb8c
        private bool Snip(int u, int v, int w, int n, int[] V)
        {
            global::UnityEngine.Vector2 A = m_points[V[u]];
            global::UnityEngine.Vector2 B = m_points[V[v]];
            global::UnityEngine.Vector2 C = m_points[V[w]];
            if (global::UnityEngine.Mathf.Epsilon > (B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x))
            {
                return false;
            }
            for (int p = 0; p < n; p++)
            {
                if (p == u || p == v || p == w)
                {
                    continue;
                }
                global::UnityEngine.Vector2 P = m_points[V[p]];
                if (InsideTriangle(A, B, C, P))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x483ed7c
        private bool InsideTriangle(global::UnityEngine.Vector2 A, global::UnityEngine.Vector2 B, global::UnityEngine.Vector2 C, global::UnityEngine.Vector2 P)
        {
            float ax = C.x - B.x;
            float ay = C.y - B.y;
            float bx = A.x - C.x;
            float by = A.y - C.y;
            float cx = B.x - A.x;
            float cy = B.y - A.y;
            float apx = P.x - A.x;
            float apy = P.y - A.y;
            float bpx = P.x - B.x;
            float bpy = P.y - B.y;
            float cpx = P.x - C.x;
            float cpy = P.y - C.y;
            float aCROSSbp = ax * bpy - ay * bpx;
            float cCROSSap = cx * apy - cy * apx;
            float bCROSScp = bx * cpy - by * cpx;
            return aCROSSbp >= 0f && bCROSScp >= 0f && cCROSSap >= 0f;
        }
    }
}
