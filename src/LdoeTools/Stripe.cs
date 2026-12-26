// PORTED_CLASS: LdoeTools.Stripe.StripeData
// PORTED_CLASS: LdoeTools.Stripe.StripeModelComponent
using System;
using UnityEngine;

namespace LdoeTools.Stripe
{
    [Serializable]
    public class StripeData
    {
        public AnimationCurve HeightCurve;
        public AnimationCurve ThicknessCurve;
        public AnimationCurve EdgeWidthCurve;
        public float Start;
        public float End;
        public float GenerationHeight;
        public int ResolutionPerMeter;
        public bool UseProportion;
        public bool UseWidthAsProportion;
        public Material Material;
        public int SplineID;
        public GameObject MeshGameObject;

        // PORTED_RVA: 0x8c9d994
        public StripeData()
        {
        }
    }

    public class StripeModelComponent : MonoBehaviour
    {
        public StripeData Data;

        // PORTED_RVA: 0x8c9d99c
        public StripeModelComponent()
        {
        }
    }
}
