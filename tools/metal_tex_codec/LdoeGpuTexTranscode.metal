#include <metal_stdlib>
using namespace metal;

struct TranscodeParams {
    uint width;
    uint height;
    uint blockW;
    uint blockH;
    uint blocksX;
    uint blocksY;
};

static inline void fitEndpointsRGB(thread const float3* px, int count, thread float3& cMin, thread float3& cMax) {
    float3 mean = float3(0.0f);
    float3 bmin = float3(1.0f);
    float3 bmax = float3(0.0f);
    for (int i = 0; i < count; ++i) {
        mean += px[i];
        bmin = min(bmin, px[i]);
        bmax = max(bmax, px[i]);
    }
    mean /= float(count);

    float cxx = 0, cxy = 0, cxz = 0, cyy = 0, cyz = 0, czz = 0;
    for (int i = 0; i < count; ++i) {
        float3 d = px[i] - mean;
        cxx += d.x * d.x; cxy += d.x * d.y; cxz += d.x * d.z;
        cyy += d.y * d.y; cyz += d.y * d.z; czz += d.z * d.z;
    }

    float3 axis = bmax - bmin;
    if (dot(axis, axis) < 1e-6f) {
        cMin = bmin;
        cMax = bmax;
        return;
    }
    axis = normalize(axis);

    for (int iter = 0; iter < 3; ++iter) {
        float3 nextAxis = float3(
            cxx * axis.x + cxy * axis.y + cxz * axis.z,
            cxy * axis.x + cyy * axis.y + cyz * axis.z,
            cxz * axis.x + cyz * axis.y + czz * axis.z
        );
        float lenSq = dot(nextAxis, nextAxis);
        if (lenSq > 1e-10f) axis = nextAxis * rsqrt(lenSq);
    }

    float tMin = 1e9f, tMax = -1e9f;
    int idxMin = 0, idxMax = 0;
    for (int i = 0; i < count; ++i) {
        float t = dot(px[i] - mean, axis);
        if (t < tMin) { tMin = t; idxMin = i; }
        if (t > tMax) { tMax = t; idxMax = i; }
    }

    float3 e0 = clamp(mean + axis * tMin, bmin, bmax);
    float3 e1 = clamp(mean + axis * tMax, bmin, bmax);
    cMin = mix(e0, px[idxMin], 0.35f);
    cMax = mix(e1, px[idxMax], 0.35f);
}

static inline void setBits128(thread uint4& blk, uint bitPos, uint val, uint bitCount) {
    for (uint i = 0; i < bitCount; ++i) {
        if ((val >> i) & 1u) {
            uint p = bitPos + i;
            uint w = p >> 5;
            uint b = p & 31u;
            if (w == 0) blk.x |= (1u << b);
            else if (w == 1) blk.y |= (1u << b);
            else if (w == 2) blk.z |= (1u << b);
            else blk.w |= (1u << b);
        }
    }
}

static inline void setReversedWeightBit(thread uint4& blk, uint streamBitIdx) {
    uint p = 127u - streamBitIdx;
    uint w = p >> 5;
    uint b = p & 31u;
    if (w == 0) blk.x |= (1u << b);
    else if (w == 1) blk.y |= (1u << b);
    else if (w == 2) blk.z |= (1u << b);
    else blk.w |= (1u << b);
}

// Native Apple Silicon ASTC 4x4 / 6x6 / 8x8 GPU Encoder reading directly from any mip level texture view!
kernel void encode_astc_from_tex(
    texture2d<float, access::read> srcTex [[texture(0)]],
    device uint4* dstBlocks               [[buffer(0)]],
    constant TranscodeParams& p           [[buffer(1)]],
    uint2 gid                             [[thread_position_in_grid]])
{
    if (gid.x >= p.blocksX || gid.y >= p.blocksY) return;

    uint bx = gid.x * p.blockW;
    uint by = gid.y * p.blockH;

    float4 grid[16];
    float3 gridRGB[16];
    float minA = 1.0f;
    float maxA = 0.0f;

    for (uint wy = 0; wy < 4; ++wy) {
        uint y0 = (wy * p.blockH) / 4u;
        uint y1 = max(y0 + 1u, ((wy + 1u) * p.blockH) / 4u);
        for (uint wx = 0; wx < 4; ++wx) {
            uint x0 = (wx * p.blockW) / 4u;
            uint x1 = max(x0 + 1u, ((wx + 1u) * p.blockW) / 4u);
            float4 acc = float4(0.0f);
            float cnt = 0.0f;
            for (uint y = y0; y < y1; ++y) {
                uint sy = min(by + y, p.height - 1u);
                for (uint x = x0; x < x1; ++x) {
                    uint sx = min(bx + x, p.width - 1u);
                    float4 cf = srcTex.read(uint2(sx, sy));
                    acc += cf;
                    minA = min(minA, cf.a);
                    maxA = max(maxA, cf.a);
                    cnt += 1.0f;
                }
            }
            float4 avg = acc / cnt;
            grid[wy * 4 + wx] = avg;
            gridRGB[wy * 4 + wx] = avg.rgb;
        }
    }

    float3 e0RGB, e1RGB;
    fitEndpointsRGB(gridRGB, 16, e0RGB, e1RGB);

    bool hasAlpha = (minA < 0.995f);
    uint4 blk = uint4(0u);

    if (!hasAlpha) {
        // CEM=8 (LDR RGB Direct 8-bit), R=7 (3-bit weights 0..7), A=2, B=0 (4x4 weight grid)
        setBits128(blk, 0u, 83u, 11u);
        setBits128(blk, 13u, 8u, 4u);

        uint r0 = uint(clamp(e0RGB.r, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint r1 = uint(clamp(e1RGB.r, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint g0 = uint(clamp(e0RGB.g, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint g1 = uint(clamp(e1RGB.g, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint b0 = uint(clamp(e0RGB.b, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint b1 = uint(clamp(e1RGB.b, 0.0f, 1.0f) * 255.0f + 0.5f);

        setBits128(blk, 17u, r0, 8u);
        setBits128(blk, 25u, r1, 8u);
        setBits128(blk, 33u, g0, 8u);
        setBits128(blk, 41u, g1, 8u);
        setBits128(blk, 49u, b0, 8u);
        setBits128(blk, 57u, b1, 8u);

        float3 q0 = float3(r0, g0, b0) * (1.0f / 255.0f);
        float3 q1 = float3(r1, g1, b1) * (1.0f / 255.0f);
        float3 dir = q1 - q0;
        float denom = dot(dir, dir);

        for (uint i = 0; i < 16; ++i) {
            float t = (denom > 1e-6f) ? clamp(dot(gridRGB[i] - q0, dir) / denom, 0.0f, 1.0f) : 0.0f;
            uint w = uint(t * 7.0f + 0.5f);
            for (uint b = 0; b < 3; ++b) {
                if ((w >> b) & 1u) setReversedWeightBit(blk, i * 3u + b);
            }
        }
    } else {
        // CEM=12 (LDR RGBA Direct 8-bit), R=4 (2-bit weights 0..3), A=2, B=0 (4x4 weight grid)
        setBits128(blk, 0u, 66u, 11u);
        setBits128(blk, 13u, 12u, 4u);

        float4 e0 = float4(e0RGB, minA);
        float4 e1 = float4(e1RGB, maxA);
        float errDirect = 0.0f, errSwap = 0.0f;
        float3 rgbDir = e1RGB - e0RGB;
        float rgbDen = dot(rgbDir, rgbDir) + 1e-6f;
        for (uint i = 0; i < 16; ++i) {
            float tr = clamp(dot(gridRGB[i] - e0RGB, rgbDir) / rgbDen, 0.0f, 1.0f);
            float ad = mix(minA, maxA, tr) - grid[i].a;
            float as = mix(maxA, minA, tr) - grid[i].a;
            errDirect += ad * ad;
            errSwap += as * as;
        }
        if (errSwap < errDirect) { e0.a = maxA; e1.a = minA; }

        uint r0 = uint(clamp(e0.r, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint r1 = uint(clamp(e1.r, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint g0 = uint(clamp(e0.g, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint g1 = uint(clamp(e1.g, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint b0 = uint(clamp(e0.b, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint b1 = uint(clamp(e1.b, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint a0 = uint(clamp(e0.a, 0.0f, 1.0f) * 255.0f + 0.5f);
        uint a1 = uint(clamp(e1.a, 0.0f, 1.0f) * 255.0f + 0.5f);

        setBits128(blk, 17u, r0, 8u);
        setBits128(blk, 25u, r1, 8u);
        setBits128(blk, 33u, g0, 8u);
        setBits128(blk, 41u, g1, 8u);
        setBits128(blk, 49u, b0, 8u);
        setBits128(blk, 57u, b1, 8u);
        setBits128(blk, 65u, a0, 8u);
        setBits128(blk, 73u, a1, 8u);

        float4 q0 = float4(r0, g0, b0, a0) * (1.0f / 255.0f);
        float4 q1 = float4(r1, g1, b1, a1) * (1.0f / 255.0f);
        float4 dir = q1 - q0;
        float denom = dot(dir, dir);

        for (uint i = 0; i < 16; ++i) {
            float t = (denom > 1e-6f) ? clamp(dot(grid[i] - q0, dir) / denom, 0.0f, 1.0f) : 0.0f;
            uint w = uint(t * 3.0f + 0.5f);
            for (uint b = 0; b < 2; ++b) {
                if ((w >> b) & 1u) setReversedWeightBit(blk, i * 2u + b);
            }
        }
    }

    dstBlocks[gid.y * p.blocksX + gid.x] = blk;
}

static inline float linearToSrgb(float x) {
    x = clamp(x, 0.0f, 1.0f);
    return (x <= 0.0031308f) ? (x * 12.92f) : (1.055f * pow(x, 1.0f / 2.4f) - 0.055f);
}

kernel void hw_sample_verify(
    texture2d<float, access::sample> compTex [[texture(0)]],
    device uchar4* outRGBA                   [[buffer(0)]],
    constant TranscodeParams& p              [[buffer(1)]],
    uint2 gid                                [[thread_position_in_grid]])
{
    if (gid.x >= p.width || gid.y >= p.height) return;
    constexpr sampler s(coord::pixel, filter::nearest, address::clamp_to_edge);
    float4 lin = compTex.sample(s, float2(gid) + 0.5f);
    outRGBA[gid.y * p.width + gid.x] = uchar4(
        uchar(clamp(linearToSrgb(lin.r) * 255.0f + 0.5f, 0.0f, 255.0f)),
        uchar(clamp(linearToSrgb(lin.g) * 255.0f + 0.5f, 0.0f, 255.0f)),
        uchar(clamp(linearToSrgb(lin.b) * 255.0f + 0.5f, 0.0f, 255.0f)),
        uchar(clamp(lin.a * 255.0f + 0.5f, 0.0f, 255.0f))
    );
}
