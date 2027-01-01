// Native Apple Silicon HEIC (Hardware ImageIO/VideoToolbox) -> Metal Compute GPU ASTC Transcoder
// Cross-platform Apple Silicon: builds identically for macOS ARM64 (.dylib / CLI) AND iOS ARM64 (static .mm plugin)!
#import <Foundation/Foundation.h>
#import <CoreGraphics/CoreGraphics.h>
#import <ImageIO/ImageIO.h>
#import <Metal/Metal.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>

#include <TargetConditionals.h>
#include <algorithm>
#include <atomic>
#include <chrono>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <fstream>
#include <mutex>
#include <string>
#include <vector>

struct TranscodeParams {
    uint32_t width;
    uint32_t height;
    uint32_t blockW;
    uint32_t blockH;
    uint32_t blocksX;
    uint32_t blocksY;
};

enum LdoeGpuTexFormat : int {
    LDOE_FMT_ASTC_4x4 = 2, // 8 bpp (Apple Silicon macOS + iOS)
    LDOE_FMT_ASTC_6x6 = 3, // 3.56 bpp (Apple Silicon macOS + iOS)
    LDOE_FMT_ASTC_8x8 = 4, // 2.0 bpp (Apple Silicon macOS + iOS)
};

// EMBEDDED_MSL_PLACEHOLDER

struct MetalTexContext {
    id<MTLDevice> device = nil;
    id<MTLCommandQueue> queue = nil;
    id<MTLLibrary> library = nil;
    id<MTLComputePipelineState> psoASTC = nil;
    id<MTLComputePipelineState> psoVerify = nil;
    bool initialized = false;
    std::mutex initLock;
};

static MetalTexContext g_ctx;

static bool initMetalContext(const char* metalSourcePath) {
    std::lock_guard<std::mutex> lk(g_ctx.initLock);
    if (g_ctx.initialized) return true;
    g_ctx.device = MTLCreateSystemDefaultDevice();
    if (!g_ctx.device) return false;
    g_ctx.queue = [g_ctx.device newCommandQueue];

    NSError* err = nil;
    NSString* src = nil;
    if (metalSourcePath && metalSourcePath[0] != '\0') {
        src = [NSString stringWithContentsOfFile:[NSString stringWithUTF8String:metalSourcePath]
                                        encoding:NSUTF8StringEncoding
                                           error:&err];
    }
#ifdef LDOE_HAS_EMBEDDED_MSL
    if (!src) {
        src = [NSString stringWithUTF8String:kEmbeddedMetalShaderSource];
    }
#endif
    if (!src) {
        fprintf(stderr, "[LdoeMetalTex] Missing Metal shader source\n");
        return false;
    }

    MTLCompileOptions* opts = [[MTLCompileOptions alloc] init];
    g_ctx.library = [g_ctx.device newLibraryWithSource:src options:opts error:&err];
    if (!g_ctx.library) {
        fprintf(stderr, "[LdoeMetalTex] Metal shader compile failed: %s\n",
                err ? err.localizedDescription.UTF8String : "unknown");
        return false;
    }

    auto makePSO = [&](NSString* name) -> id<MTLComputePipelineState> {
        id<MTLFunction> fn = [g_ctx.library newFunctionWithName:name];
        if (!fn) return nil;
        NSError* perr = nil;
        return [g_ctx.device newComputePipelineStateWithFunction:fn error:&perr];
    };

    g_ctx.psoASTC   = makePSO(@"encode_astc_from_tex");
    g_ctx.psoVerify = makePSO(@"hw_sample_verify");
    g_ctx.initialized = (g_ctx.psoASTC != nil);
    return g_ctx.initialized;
}

static bool decodeImageDataToRGBA(
    CFDataRef data,
    std::vector<uint8_t>& outRGBA,
    uint32_t& outW,
    uint32_t& outH,
    bool flipVerticalForUnity)
{
    CGImageSourceRef src = CGImageSourceCreateWithData(data, nullptr);
    if (!src) return false;
    CGImageRef cgImg = CGImageSourceCreateImageAtIndex(src, 0, nullptr);
    CFRelease(src);
    if (!cgImg) return false;

    outW = (uint32_t)CGImageGetWidth(cgImg);
    outH = (uint32_t)CGImageGetHeight(cgImg);
    outRGBA.resize((size_t)outW * outH * 4);

    CGColorSpaceRef cs = CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
    CGBitmapInfo bi = kCGImageAlphaPremultipliedLast | kCGBitmapByteOrder32Big;
    CGContextRef ctx = CGBitmapContextCreate(outRGBA.data(), outW, outH, 8, outW * 4, cs, bi);
    CGColorSpaceRelease(cs);
    if (!ctx) {
        CGImageRelease(cgImg);
        return false;
    }
    CGContextSetBlendMode(ctx, kCGBlendModeCopy);
    if (flipVerticalForUnity) {
        // Unity Metal Texture2D expects row 0 = bottom (v=0), matching flipped UV convention
        CGContextTranslateCTM(ctx, 0.0, (CGFloat)outH);
        CGContextScaleCTM(ctx, 1.0, -1.0);
    }
    CGContextDrawImage(ctx, CGRectMake(0, 0, outW, outH), cgImg);
    CGContextRelease(ctx);
    CGImageRelease(cgImg);

    for (size_t i = 0; i < outRGBA.size(); i += 4) {
        uint8_t a = outRGBA[i + 3];
        if (a > 0 && a < 255) {
            outRGBA[i + 0] = (uint8_t)std::min(255u, ((uint32_t)outRGBA[i + 0] * 255u + a / 2u) / a);
            outRGBA[i + 1] = (uint8_t)std::min(255u, ((uint32_t)outRGBA[i + 1] * 255u + a / 2u) / a);
            outRGBA[i + 2] = (uint8_t)std::min(255u, ((uint32_t)outRGBA[i + 2] * 255u + a / 2u) / a);
        }
    }
    return true;
}

static uint32_t calcMipCount(uint32_t w, uint32_t h) {
    uint32_t m = 1;
    uint32_t d = std::max(w, h);
    while (d > 1) { d >>= 1; m++; }
    return m;
}

static id<MTLTexture> gpuTranscodeRGBAToASTC(
    const uint8_t* rgba,
    uint32_t w,
    uint32_t h,
    LdoeGpuTexFormat fmt,
    bool generateMipmaps,
    double& outGpuMs,
    size_t& outVramBytes)
{
    uint32_t bw = 4, bh = 4;
    MTLPixelFormat mtlFmt = MTLPixelFormatASTC_4x4_sRGB;
    if (fmt == LDOE_FMT_ASTC_6x6) {
        bw = 6; bh = 6; mtlFmt = MTLPixelFormatASTC_6x6_sRGB;
    } else if (fmt == LDOE_FMT_ASTC_8x8) {
        bw = 8; bh = 8; mtlFmt = MTLPixelFormatASTC_8x8_sRGB;
    }

    // Unity's LDOE color space is Gamma (ActiveColorSpace == 0): use UNorm (linear/gamma-passthrough)
    // so sRGB hardware decode does NOT darken Gamma-space textures!
    MTLPixelFormat dstFmt = MTLPixelFormatASTC_4x4_LDR;
    if (fmt == LDOE_FMT_ASTC_6x6) dstFmt = MTLPixelFormatASTC_6x6_LDR;
    else if (fmt == LDOE_FMT_ASTC_8x8) dstFmt = MTLPixelFormatASTC_8x8_LDR;
    (void)mtlFmt;

    uint32_t mipCount = generateMipmaps ? calcMipCount(w, h) : 1u;

    MTLTextureDescriptor* srcDesc = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:MTLPixelFormatRGBA8Unorm
                                                                                       width:w
                                                                                      height:h
                                                                                   mipmapped:generateMipmaps];
    srcDesc.storageMode = MTLStorageModeShared;
    srcDesc.usage = MTLTextureUsageShaderRead;
    id<MTLTexture> srcTex = [g_ctx.device newTextureWithDescriptor:srcDesc];
    [srcTex replaceRegion:MTLRegionMake2D(0, 0, w, h) mipmapLevel:0 withBytes:rgba bytesPerRow:(size_t)w * 4];

    MTLTextureDescriptor* dstDesc = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:dstFmt
                                                                                       width:w
                                                                                      height:h
                                                                                   mipmapped:generateMipmaps];
    dstDesc.storageMode = MTLStorageModePrivate;
    dstDesc.usage = MTLTextureUsageShaderRead;
    id<MTLTexture> dstTex = [g_ctx.device newTextureWithDescriptor:dstDesc];

    // Calculate total staging buffer size across all mip levels
    size_t totalBytes = 0;
    std::vector<size_t> mipOffsets(mipCount);
    std::vector<uint32_t> mipW(mipCount), mipH(mipCount), mipBX(mipCount), mipBY(mipCount);
    for (uint32_t m = 0; m < mipCount; ++m) {
        uint32_t mw = std::max(1u, w >> m);
        uint32_t mh = std::max(1u, h >> m);
        uint32_t bx = (mw + bw - 1u) / bw;
        uint32_t by = (mh + bh - 1u) / bh;
        size_t sz = (size_t)bx * by * 16u;
        mipOffsets[m] = totalBytes;
        mipW[m] = mw; mipH[m] = mh; mipBX[m] = bx; mipBY[m] = by;
        totalBytes += ((sz + 255u) & ~size_t(255u));
    }
    outVramBytes = totalBytes;

    id<MTLBuffer> stageBuf = [g_ctx.device newBufferWithLength:totalBytes
                                                       options:MTLResourceStorageModePrivate];

    auto t0 = std::chrono::high_resolution_clock::now();
    id<MTLCommandBuffer> cb = [g_ctx.queue commandBuffer];

    if (generateMipmaps && mipCount > 1) {
        id<MTLBlitCommandEncoder> mipBlit = [cb blitCommandEncoder];
        [mipBlit generateMipmapsForTexture:srcTex];
        [mipBlit endEncoding];
    }

    id<MTLComputeCommandEncoder> enc = [cb computeCommandEncoder];
    [enc setComputePipelineState:g_ctx.psoASTC];
    for (uint32_t m = 0; m < mipCount; ++m) {
        id<MTLTexture> view = [srcTex newTextureViewWithPixelFormat:MTLPixelFormatRGBA8Unorm
                                                        textureType:MTLTextureType2D
                                                             levels:NSMakeRange(m, 1)
                                                             slices:NSMakeRange(0, 1)];
        TranscodeParams params = { mipW[m], mipH[m], bw, bh, mipBX[m], mipBY[m] };
        [enc setTexture:view atIndex:0];
        [enc setBuffer:stageBuf offset:mipOffsets[m] atIndex:0];
        [enc setBytes:&params length:sizeof(params) atIndex:1];
        MTLSize tg = MTLSizeMake(std::min(8u, mipBX[m]), std::min(8u, mipBY[m]), 1);
        [enc dispatchThreads:MTLSizeMake(mipBX[m], mipBY[m], 1) threadsPerThreadgroup:tg];
    }
    [enc endEncoding];

    id<MTLBlitCommandEncoder> blit = [cb blitCommandEncoder];
    for (uint32_t m = 0; m < mipCount; ++m) {
        size_t bpr = (size_t)mipBX[m] * 16u;
        size_t bpi = bpr * mipBY[m];
        [blit copyFromBuffer:stageBuf
                sourceOffset:mipOffsets[m]
           sourceBytesPerRow:bpr
         sourceBytesPerImage:bpi
                  sourceSize:MTLSizeMake(mipW[m], mipH[m], 1)
                   toTexture:dstTex
            destinationSlice:0
            destinationLevel:m
           destinationOrigin:MTLOriginMake(0, 0, 0)];
    }
    [blit endEncoding];

    [cb commit];
    [cb waitUntilCompleted];
    auto t1 = std::chrono::high_resolution_clock::now();
    outGpuMs = std::chrono::duration<double, std::milli>(t1 - t0).count();
    return dstTex;
}

extern "C" {
bool LdoeMetalTex_Init(const char* metalSourcePath) {
    @autoreleasepool {
        return initMetalContext(metalSourcePath);
    }
}

void* LdoeMetalTex_DecodeHeicToMetalTexture(
    const void* heicBytes,
    int heicLength,
    int fmt,
    int generateMipmaps,
    int flipVertical,
    int* outWidth,
    int* outHeight,
    double* outDecodeMs,
    double* outGpuMs)
{
    @autoreleasepool {
        if (!g_ctx.initialized) {
            if (!initMetalContext(nullptr)) return nullptr;
        }
        if (!heicBytes || heicLength <= 0) return nullptr;

        auto td0 = std::chrono::high_resolution_clock::now();
        CFDataRef cfData = CFDataCreateWithBytesNoCopy(
            kCFAllocatorDefault, (const UInt8*)heicBytes, heicLength, kCFAllocatorNull);
        std::vector<uint8_t> rgba;
        uint32_t w = 0, h = 0;
        bool ok = decodeImageDataToRGBA(cfData, rgba, w, h, flipVertical != 0);
        CFRelease(cfData);
        auto td1 = std::chrono::high_resolution_clock::now();
        if (!ok || w == 0 || h == 0) return nullptr;

        double gpuMs = 0.0;
        size_t vramBytes = 0;
        id<MTLTexture> tex = gpuTranscodeRGBAToASTC(
            rgba.data(), w, h, (LdoeGpuTexFormat)fmt, generateMipmaps != 0, gpuMs, vramBytes);
        if (!tex) return nullptr;

        if (outWidth) *outWidth = (int)w;
        if (outHeight) *outHeight = (int)h;
        if (outDecodeMs) *outDecodeMs = std::chrono::duration<double, std::milli>(td1 - td0).count();
        if (outGpuMs) *outGpuMs = gpuMs;
        return (__bridge_retained void*)tex;
    }
}

void LdoeMetalTex_ReleaseMetalTexture(void* ptr) {
    if (ptr) {
        CFRelease(ptr);
    }
}
} // extern "C"

#ifdef LDOE_METAL_TEX_CLI
static bool hasRealAlpha(const std::vector<uint8_t>& rgba) {
    for (size_t i = 3; i < rgba.size(); i += 4) {
        if (rgba[i] < 254) return true;
    }
    return false;
}

static NSData* encodeRGBAToHEIC(const uint8_t* rgba, uint32_t w, uint32_t h, float quality, bool hasAlpha) {
    std::vector<uint8_t> tmp;
    const uint8_t* srcPtr = rgba;
    CGBitmapInfo bi;
    if (hasAlpha) {
        tmp.resize((size_t)w * h * 4);
        for (size_t i = 0; i < tmp.size(); i += 4) {
            uint32_t a = rgba[i + 3];
            tmp[i + 0] = (uint8_t)((rgba[i + 0] * a + 127) / 255);
            tmp[i + 1] = (uint8_t)((rgba[i + 1] * a + 127) / 255);
            tmp[i + 2] = (uint8_t)((rgba[i + 2] * a + 127) / 255);
            tmp[i + 3] = (uint8_t)a;
        }
        srcPtr = tmp.data();
        bi = kCGImageAlphaPremultipliedLast | kCGBitmapByteOrder32Big;
    } else {
        bi = kCGImageAlphaNoneSkipLast | kCGBitmapByteOrder32Big;
    }

    CGColorSpaceRef cs = CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
    CGDataProviderRef prov = CGDataProviderCreateWithData(nullptr, srcPtr, (size_t)w * h * 4, nullptr);
    CGImageRef cgImg = CGImageCreate(w, h, 8, 32, w * 4, cs, bi, prov, nullptr, false, kCGRenderingIntentDefault);
    CGDataProviderRelease(prov);
    CGColorSpaceRelease(cs);
    if (!cgImg) return nil;

    NSMutableData* outData = [NSMutableData data];
    CGImageDestinationRef dst = CGImageDestinationCreateWithData(
        (__bridge CFMutableDataRef)outData,
        (__bridge CFStringRef)UTTypeHEIC.identifier,
        1,
        nullptr);
    if (!dst) { CGImageRelease(cgImg); return nil; }
    NSDictionary* opts = @{
        (__bridge NSString*)kCGImageDestinationLossyCompressionQuality: @(quality),
    };
    CGImageDestinationAddImage(dst, cgImg, (__bridge CFDictionaryRef)opts);
    bool ok = CGImageDestinationFinalize(dst);
    CFRelease(dst);
    CGImageRelease(cgImg);
    return ok ? outData : nil;
}

// Batch-encode a TSV manifest: <texName>\t<pngPath>\t<flags> -> binary ldoetex.pack
static int encodePackFromManifest(const char* manifestPath, const char* outPackPath, float quality) {
    struct Item {
        std::string name;
        std::string path;
        uint16_t flags;
        uint32_t w = 0, h = 0;
        std::vector<uint8_t> heic;
    };
    std::vector<Item> items;
    std::ifstream in(manifestPath);
    if (!in) {
        fprintf(stderr, "Cannot open manifest %s\n", manifestPath);
        return 1;
    }
    std::string line;
    while (std::getline(in, line)) {
        if (line.empty()) continue;
        size_t t1 = line.find('\t');
        size_t t2 = (t1 != std::string::npos) ? line.find('\t', t1 + 1) : std::string::npos;
        if (t1 == std::string::npos) continue;
        Item it;
        it.name = line.substr(0, t1);
        it.path = (t2 == std::string::npos) ? line.substr(t1 + 1) : line.substr(t1 + 1, t2 - t1 - 1);
        it.flags = (t2 == std::string::npos) ? 2 : (uint16_t)atoi(line.substr(t2 + 1).c_str());
        items.push_back(std::move(it));
    }

    auto t0 = std::chrono::high_resolution_clock::now();
    std::atomic<size_t> okCnt{0}, failCnt{0};
    auto* itemsPtr = &items;
    auto* okPtr = &okCnt;
    auto* failPtr = &failCnt;

    dispatch_apply(items.size(), dispatch_get_global_queue(QOS_CLASS_USER_INITIATED, 0), ^(size_t i) {
        @autoreleasepool {
            Item& it = (*itemsPtr)[i];
            NSData* png = [NSData dataWithContentsOfFile:[NSString stringWithUTF8String:it.path.c_str()]];
            if (!png) { (*failPtr)++; return; }
            std::vector<uint8_t> rgba;
            uint32_t w = 0, h = 0;
            if (!decodeImageDataToRGBA((__bridge CFDataRef)png, rgba, w, h, false)) { (*failPtr)++; return; }
            bool alpha = hasRealAlpha(rgba);
            if (alpha) it.flags |= 1u;
            NSData* heic = encodeRGBAToHEIC(rgba.data(), w, h, quality, alpha);
            if (!heic || heic.length == 0) { (*failPtr)++; return; }
            it.w = w;
            it.h = h;
            it.heic.assign((const uint8_t*)heic.bytes, (const uint8_t*)heic.bytes + heic.length);
            (*okPtr)++;
        }
    });

    // Write binary pack:
    // Header: "LDTX" (4) + version=1 (u32) + count (u32) + reserved (u32)
    // Entries[count]: nameLen(u16) + flags(u16) + w(u32) + h(u32) + offset(u64) + length(u32) + name[nameLen]
    // Data blobs concatenated
    std::vector<Item*> valid;
    valid.reserve(items.size());
    for (auto& it : items) {
        if (!it.heic.empty()) valid.push_back(&it);
    }

    uint64_t headerSize = 16;
    for (Item* it : valid) {
        headerSize += 2 + 2 + 4 + 4 + 8 + 4 + it->name.size();
    }
    // Align data section to 16 bytes
    uint64_t dataOffset = (headerSize + 15u) & ~uint64_t(15u);

    std::ofstream out(outPackPath, std::ios::binary);
    if (!out) {
        fprintf(stderr, "Cannot write %s\n", outPackPath);
        return 1;
    }
    uint32_t ver = 1, cnt = (uint32_t)valid.size(), res = 0;
    out.write("LDTX", 4);
    out.write((const char*)&ver, 4);
    out.write((const char*)&cnt, 4);
    out.write((const char*)&res, 4);

    uint64_t curOff = dataOffset;
    for (Item* it : valid) {
        uint16_t nlen = (uint16_t)it->name.size();
        uint32_t hlen = (uint32_t)it->heic.size();
        out.write((const char*)&nlen, 2);
        out.write((const char*)&it->flags, 2);
        out.write((const char*)&it->w, 4);
        out.write((const char*)&it->h, 4);
        out.write((const char*)&curOff, 8);
        out.write((const char*)&hlen, 4);
        out.write(it->name.data(), nlen);
        curOff += hlen;
    }
    size_t pad = (size_t)(dataOffset - headerSize);
    if (pad > 0) {
        char zeros[16] = {0};
        out.write(zeros, pad);
    }
    for (Item* it : valid) {
        out.write((const char*)it->heic.data(), it->heic.size());
    }
    out.close();

    double sec = std::chrono::duration<double>(std::chrono::high_resolution_clock::now() - t0).count();
    printf("[ldoetex-pack] Encoded %zu textures (%zu failed) -> %s (%.2f MB) in %.2f s\n",
           valid.size(), failCnt.load(), outPackPath, curOff / 1048576.0, sec);
    return 0;
}

int main(int argc, char** argv) {
    @autoreleasepool {
        if (argc >= 4 && strcmp(argv[1], "--encode-pack") == 0) {
            float q = (argc >= 5) ? strtof(argv[4], nullptr) : 0.72f;
            return encodePackFromManifest(argv[2], argv[3], q);
        }
        if (!initMetalContext("tools/metal_tex_codec/LdoeGpuTexTranscode.metal")) {
            return 1;
        }
        printf("[LdoeMetalTex] Ready on %s (mipmapped ASTC 4x4/6x6/8x8 LDR)\n", g_ctx.device.name.UTF8String);
        return 0;
    }
}
#endif
