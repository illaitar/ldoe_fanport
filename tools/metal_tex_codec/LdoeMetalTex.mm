// Native Apple Silicon HEIC (Hardware VideoToolbox/ImageIO) -> Metal Compute GPU ASTC/BC Transcoder
// Supports both standalone benchmark CLI (-DLDOE_METAL_TEX_CLI) and Unity native Metal plugin (.dylib).
#import <Foundation/Foundation.h>
#import <CoreGraphics/CoreGraphics.h>
#import <ImageIO/ImageIO.h>
#import <Metal/Metal.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>

#include <atomic>
#include <chrono>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstring>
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
    LDOE_FMT_BC1      = 0, // 4 bpp (macOS)
    LDOE_FMT_BC3      = 1, // 8 bpp (macOS)
    LDOE_FMT_ASTC_4x4 = 2, // 8 bpp (Apple Silicon macOS + iOS)
    LDOE_FMT_ASTC_6x6 = 3, // 3.56 bpp (Apple Silicon macOS + iOS)
    LDOE_FMT_ASTC_8x8 = 4, // 2.0 bpp (Apple Silicon macOS + iOS)
};

struct MetalTexContext {
    id<MTLDevice> device = nil;
    id<MTLCommandQueue> queue = nil;
    id<MTLLibrary> library = nil;
    id<MTLComputePipelineState> psoBC1 = nil;
    id<MTLComputePipelineState> psoBC3 = nil;
    id<MTLComputePipelineState> psoASTC = nil;
    id<MTLComputePipelineState> psoVerify = nil;
    bool initialized = false;
};

static MetalTexContext g_ctx;

static bool initMetalContext(const char* metalSourcePath) {
    if (g_ctx.initialized) return true;
    g_ctx.device = MTLCreateSystemDefaultDevice();
    if (!g_ctx.device) return false;
    g_ctx.queue = [g_ctx.device newCommandQueue];

    NSError* err = nil;
    NSString* src = [NSString stringWithContentsOfFile:[NSString stringWithUTF8String:metalSourcePath]
                                              encoding:NSUTF8StringEncoding
                                                 error:&err];
    if (!src) {
        fprintf(stderr, "[LdoeMetalTex] Failed to read shader %s: %s\n",
                metalSourcePath, err ? err.localizedDescription.UTF8String : "unknown");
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
        if (!fn) {
            fprintf(stderr, "[LdoeMetalTex] Missing Metal kernel: %s\n", name.UTF8String);
            return nil;
        }
        NSError* perr = nil;
        id<MTLComputePipelineState> pso = [g_ctx.device newComputePipelineStateWithFunction:fn error:&perr];
        if (!pso) {
            fprintf(stderr, "[LdoeMetalTex] PSO %s failed: %s\n", name.UTF8String,
                    perr ? perr.localizedDescription.UTF8String : "unknown");
        }
        return pso;
    };

    g_ctx.psoBC1    = makePSO(@"encode_bc1_rgb");
    g_ctx.psoBC3    = makePSO(@"encode_bc3_rgba");
    g_ctx.psoASTC   = makePSO(@"encode_astc_srgb");
    g_ctx.psoVerify = makePSO(@"hw_sample_verify");

    g_ctx.initialized = (g_ctx.psoBC1 && g_ctx.psoBC3 && g_ctx.psoASTC && g_ctx.psoVerify);
    return g_ctx.initialized;
}

static bool decodeImageDataToRGBA(CFDataRef data, std::vector<uint8_t>& outRGBA, uint32_t& outW, uint32_t& outH) {
    CGImageSourceRef src = CGImageSourceCreateWithData(data, nullptr);
    if (!src) return false;
    CGImageRef cgImg = CGImageSourceCreateImageAtIndex(src, 0, nullptr);
    CFRelease(src);
    if (!cgImg) return false;

    outW = (uint32_t)CGImageGetWidth(cgImg);
    outH = (uint32_t)CGImageGetHeight(cgImg);
    outRGBA.resize((size_t)outW * outH * 4);

    CGColorSpaceRef cs = CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
    // Use non-premultiplied last-alpha via kCGImageAlphaPremultipliedLast -> unpremultiply only if needed,
    // actually ImageIO handles kCGImageAlphaPremultipliedLast fastest; unpremultiply preserves exact RGB for PSNR.
    CGBitmapInfo bi = kCGImageAlphaPremultipliedLast | kCGBitmapByteOrder32Big;
    CGContextRef ctx = CGBitmapContextCreate(outRGBA.data(), outW, outH, 8, outW * 4, cs, bi);
    CGColorSpaceRelease(cs);
    if (!ctx) {
        CGImageRelease(cgImg);
        return false;
    }
    CGContextSetBlendMode(ctx, kCGBlendModeCopy);
    CGContextDrawImage(ctx, CGRectMake(0, 0, outW, outH), cgImg);
    CGContextRelease(ctx);
    CGImageRelease(cgImg);

    // Unpremultiply alpha where 0 < a < 255 for accurate straight-alpha texture data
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

static NSData* encodeRGBAToHEIC(const uint8_t* rgba, uint32_t w, uint32_t h, float quality, bool hasAlpha) {
    // Premultiply for CGImage input if alpha is present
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
    if (!dst) {
        CGImageRelease(cgImg);
        return nil;
    }
    NSDictionary* opts = @{
        (__bridge NSString*)kCGImageDestinationLossyCompressionQuality: @(quality),
    };
    CGImageDestinationAddImage(dst, cgImg, (__bridge CFDictionaryRef)opts);
    bool ok = CGImageDestinationFinalize(dst);
    CFRelease(dst);
    CGImageRelease(cgImg);
    return ok ? outData : nil;
}

static id<MTLTexture> gpuTranscodeRGBA(
    const uint8_t* rgba,
    uint32_t w,
    uint32_t h,
    LdoeGpuTexFormat fmt,
    double& outGpuMs,
    size_t& outVramBytes)
{
    uint32_t bw = 4, bh = 4, bytesPerBlock = 16;
    MTLPixelFormat mtlFmt = MTLPixelFormatASTC_4x4_sRGB;
    id<MTLComputePipelineState> pso = g_ctx.psoASTC;

    switch (fmt) {
        case LDOE_FMT_BC1:
            bw = 4; bh = 4; bytesPerBlock = 8;
            mtlFmt = MTLPixelFormatBC1_RGBA_sRGB;
            pso = g_ctx.psoBC1;
            break;
        case LDOE_FMT_BC3:
            bw = 4; bh = 4; bytesPerBlock = 16;
            mtlFmt = MTLPixelFormatBC3_RGBA_sRGB;
            pso = g_ctx.psoBC3;
            break;
        case LDOE_FMT_ASTC_4x4:
            bw = 4; bh = 4; bytesPerBlock = 16;
            mtlFmt = MTLPixelFormatASTC_4x4_sRGB;
            pso = g_ctx.psoASTC;
            break;
        case LDOE_FMT_ASTC_6x6:
            bw = 6; bh = 6; bytesPerBlock = 16;
            mtlFmt = MTLPixelFormatASTC_6x6_sRGB;
            pso = g_ctx.psoASTC;
            break;
        case LDOE_FMT_ASTC_8x8:
            bw = 8; bh = 8; bytesPerBlock = 16;
            mtlFmt = MTLPixelFormatASTC_8x8_sRGB;
            pso = g_ctx.psoASTC;
            break;
    }

    // BC formats on Metal require multiple-of-4 dimensions; pad width/height if needed for BC only.
    uint32_t texW = (fmt == LDOE_FMT_BC1 || fmt == LDOE_FMT_BC3) ? ((w + 3u) & ~3u) : w;
    uint32_t texH = (fmt == LDOE_FMT_BC1 || fmt == LDOE_FMT_BC3) ? ((h + 3u) & ~3u) : h;
    uint32_t blocksX = (texW + bw - 1u) / bw;
    uint32_t blocksY = (texH + bh - 1u) / bh;
    outVramBytes = (size_t)blocksX * blocksY * bytesPerBlock;

    id<MTLBuffer> srcBuf = [g_ctx.device newBufferWithBytes:rgba
                                                     length:(size_t)w * h * 4
                                                    options:MTLResourceStorageModeShared];
    id<MTLBuffer> dstBuf = [g_ctx.device newBufferWithLength:outVramBytes
                                                     options:MTLResourceStorageModePrivate];

    MTLTextureDescriptor* td = [MTLTextureDescriptor texture2DDescriptorWithPixelFormat:mtlFmt
                                                                                  width:texW
                                                                                 height:texH
                                                                              mipmapped:NO];
    td.storageMode = MTLStorageModePrivate;
    td.usage = MTLTextureUsageShaderRead;
    id<MTLTexture> tex = [g_ctx.device newTextureWithDescriptor:td];

    TranscodeParams params = { w, h, bw, bh, blocksX, blocksY };

    auto t0 = std::chrono::high_resolution_clock::now();
    id<MTLCommandBuffer> cb = [g_ctx.queue commandBuffer];
    id<MTLComputeCommandEncoder> enc = [cb computeCommandEncoder];
    [enc setComputePipelineState:pso];
    [enc setBuffer:srcBuf offset:0 atIndex:0];
    [enc setBuffer:dstBuf offset:0 atIndex:1];
    [enc setBytes:&params length:sizeof(params) atIndex:2];
    MTLSize tg = MTLSizeMake(8, 8, 1);
    MTLSize grid = MTLSizeMake(blocksX, blocksY, 1);
    [enc dispatchThreads:grid threadsPerThreadgroup:tg];
    [enc endEncoding];

    id<MTLBlitCommandEncoder> blit = [cb blitCommandEncoder];
    [blit copyFromBuffer:dstBuf
            sourceOffset:0
       sourceBytesPerRow:blocksX * bytesPerBlock
     sourceBytesPerImage:outVramBytes
              sourceSize:MTLSizeMake(texW, texH, 1)
               toTexture:tex
        destinationSlice:0
        destinationLevel:0
       destinationOrigin:MTLOriginMake(0, 0, 0)];
    [blit endEncoding];
    [cb commit];
    [cb waitUntilCompleted];
    auto t1 = std::chrono::high_resolution_clock::now();
    outGpuMs = std::chrono::duration<double, std::milli>(t1 - t0).count();
    return tex;
}

static void hwVerifyReadback(id<MTLTexture> tex, uint32_t w, uint32_t h, std::vector<uint8_t>& outRGBA) {
    outRGBA.resize((size_t)w * h * 4);
    id<MTLBuffer> outBuf = [g_ctx.device newBufferWithLength:outRGBA.size()
                                                     options:MTLResourceStorageModeShared];
    TranscodeParams params = { w, h, 4, 4, 0, 0 };
    id<MTLCommandBuffer> cb = [g_ctx.queue commandBuffer];
    id<MTLComputeCommandEncoder> enc = [cb computeCommandEncoder];
    [enc setComputePipelineState:g_ctx.psoVerify];
    [enc setTexture:tex atIndex:0];
    [enc setBuffer:outBuf offset:0 atIndex:0];
    [enc setBytes:&params length:sizeof(params) atIndex:1];
    [enc dispatchThreads:MTLSizeMake(w, h, 1) threadsPerThreadgroup:MTLSizeMake(16, 16, 1)];
    [enc endEncoding];
    [cb commit];
    [cb waitUntilCompleted];
    memcpy(outRGBA.data(), [outBuf contents], outRGBA.size());
}

static void computePSNR(
    const std::vector<uint8_t>& ref,
    const std::vector<uint8_t>& test,
    double& outRgbPSNR,
    double& outRgbaPSNR)
{
    double mseRgb = 0.0, mseRgba = 0.0;
    size_t n = ref.size() / 4;
    for (size_t i = 0; i < ref.size(); i += 4) {
        double dr = (double)ref[i + 0] - (double)test[i + 0];
        double dg = (double)ref[i + 1] - (double)test[i + 1];
        double db = (double)ref[i + 2] - (double)test[i + 2];
        double da = (double)ref[i + 3] - (double)test[i + 3];
        mseRgb += dr * dr + dg * dg + db * db;
        mseRgba += dr * dr + dg * dg + db * db + da * da;
    }
    mseRgb /= (double)(n * 3);
    mseRgba /= (double)(n * 4);
    outRgbPSNR = (mseRgb < 1e-9) ? 99.0 : 10.0 * std::log10((255.0 * 255.0) / mseRgb);
    outRgbaPSNR = (mseRgba < 1e-9) ? 99.0 : 10.0 * std::log10((255.0 * 255.0) / mseRgba);
}

// -----------------------------------------------------------------------------
// C ABI exported for Unity Native Metal Plugin (Texture2D.CreateExternalTexture)
// -----------------------------------------------------------------------------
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
    int* outWidth,
    int* outHeight,
    double* outDecodeMs,
    double* outGpuMs)
{
    @autoreleasepool {
        if (!g_ctx.initialized || !heicBytes || heicLength <= 0) return nullptr;
        auto td0 = std::chrono::high_resolution_clock::now();
        CFDataRef cfData = CFDataCreateWithBytesNoCopy(
            kCFAllocatorDefault, (const UInt8*)heicBytes, heicLength, kCFAllocatorNull);
        std::vector<uint8_t> rgba;
        uint32_t w = 0, h = 0;
        bool ok = decodeImageDataToRGBA(cfData, rgba, w, h);
        CFRelease(cfData);
        auto td1 = std::chrono::high_resolution_clock::now();
        if (!ok) return nullptr;

        double gpuMs = 0.0;
        size_t vramBytes = 0;
        id<MTLTexture> tex = gpuTranscodeRGBA(rgba.data(), w, h, (LdoeGpuTexFormat)fmt, gpuMs, vramBytes);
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
static const char* fmtName(LdoeGpuTexFormat f) {
    switch (f) {
        case LDOE_FMT_BC1:      return "BC1 (4bpp)";
        case LDOE_FMT_BC3:      return "BC3 (8bpp)";
        case LDOE_FMT_ASTC_4x4: return "ASTC 4x4";
        case LDOE_FMT_ASTC_6x6: return "ASTC 6x6";
        case LDOE_FMT_ASTC_8x8: return "ASTC 8x8";
    }
    return "?";
}

static bool hasRealAlpha(const std::vector<uint8_t>& rgba) {
    for (size_t i = 3; i < rgba.size(); i += 4) {
        if (rgba[i] < 254) return true;
    }
    return false;
}

static void benchmarkOneFile(const char* label, const char* path, float quality) {
    NSData* pngData = [NSData dataWithContentsOfFile:[NSString stringWithUTF8String:path]];
    if (!pngData) {
        fprintf(stderr, "Cannot open %s\n", path);
        return;
    }
    std::vector<uint8_t> origRGBA;
    uint32_t w = 0, h = 0;
    if (!decodeImageDataToRGBA((__bridge CFDataRef)pngData, origRGBA, w, h)) return;
    bool alpha = hasRealAlpha(origRGBA);

    // 1. Encode PNG -> Apple Hardware HEIC
    auto te0 = std::chrono::high_resolution_clock::now();
    NSData* heic = encodeRGBAToHEIC(origRGBA.data(), w, h, quality, alpha);
    auto te1 = std::chrono::high_resolution_clock::now();
    double encMs = std::chrono::duration<double, std::milli>(te1 - te0).count();
    if (!heic) {
        fprintf(stderr, "HEIC encode failed for %s\n", path);
        return;
    }

    // 2. Hardware decode HEIC -> RGBA8 (average 3 runs after 1 warmup)
    std::vector<uint8_t> decRGBA;
    uint32_t dw = 0, dh = 0;
    decodeImageDataToRGBA((__bridge CFDataRef)heic, decRGBA, dw, dh);
    double decMsSum = 0.0;
    for (int r = 0; r < 3; ++r) {
        auto td0 = std::chrono::high_resolution_clock::now();
        decodeImageDataToRGBA((__bridge CFDataRef)heic, decRGBA, dw, dh);
        auto td1 = std::chrono::high_resolution_clock::now();
        decMsSum += std::chrono::duration<double, std::milli>(td1 - td0).count();
    }
    double decMs = decMsSum / 3.0;

    double heicRgbPSNR = 0, heicRgbaPSNR = 0;
    computePSNR(origRGBA, decRGBA, heicRgbPSNR, heicRgbaPSNR);

    double npix = (double)w * h;
    double heicBpp = (heic.length * 8.0) / npix;
    double pngKB = pngData.length / 1024.0;
    double heicKB = heic.length / 1024.0;
    double ratioVsRaw = 32.0 / heicBpp;
    double ratioVsDxt = (alpha ? 8.0 : 4.0) / heicBpp;

    printf("\n[%s] %ux%u (%s) | PNG=%.1f KB -> HEIC(q=%.2f)=%.1f KB (%.2f bpp | %.1fx vs RGBA32 | %.1fx vs %s) | HW enc=%.2fms dec=%.2fms | HEIC PSNR=%.2f dB\n",
           label, w, h, alpha ? "RGBA" : "RGB", pngKB, quality, heicKB, heicBpp, ratioVsRaw, ratioVsDxt,
           alpha ? "DXT5" : "DXT1", encMs, decMs, alpha ? heicRgbaPSNR : heicRgbPSNR);

    LdoeGpuTexFormat fmts[] = {
        LDOE_FMT_BC1, LDOE_FMT_BC3, LDOE_FMT_ASTC_4x4, LDOE_FMT_ASTC_6x6, LDOE_FMT_ASTC_8x8
    };
    for (LdoeGpuTexFormat f : fmts) {
        if (alpha && f == LDOE_FMT_BC1) continue;
        if (!alpha && f == LDOE_FMT_BC3) continue;
        double gpuMs = 0.0;
        size_t vramBytes = 0;
        // Warmup + measure
        id<MTLTexture> tex = gpuTranscodeRGBA(decRGBA.data(), w, h, f, gpuMs, vramBytes);
        tex = gpuTranscodeRGBA(decRGBA.data(), w, h, f, gpuMs, vramBytes);
        std::vector<uint8_t> hwOut;
        hwVerifyReadback(tex, w, h, hwOut);
        double rgbP = 0, rgbaP = 0;
        computePSNR(origRGBA, hwOut, rgbP, rgbaP);
        printf("  -> %-10s | GPU=%.3f ms | Total(dec+GPU)=%.2f ms | VRAM=%6.1f KB | End2End HW PSNR: RGB=%.2f dB  RGBA=%.2f dB\n",
               fmtName(f), gpuMs, decMs + gpuMs, vramBytes / 1024.0, rgbP, rgbaP);
    }
}

static void sweepDirectory(const char* dirPath, float quality, int maxFiles) {
    NSFileManager* fm = [NSFileManager defaultManager];
    NSDirectoryEnumerator* en = [fm enumeratorAtPath:[NSString stringWithUTF8String:dirPath]];
    std::vector<std::string> files;
    NSString* rel;
    while ((rel = [en nextObject])) {
        if (![rel.lowercaseString hasSuffix:@".png"]) continue;
        if ([rel containsString:@"SDF Atlas"] || [rel containsString:@"AppIcon"]) continue;
        files.push_back(std::string(dirPath) + "/" + rel.UTF8String);
        if (maxFiles > 0 && (int)files.size() >= maxFiles) break;
    }

    struct SweepCounters {
        std::atomic<size_t> totalPng{0}, totalRaw{0}, totalDxt{0}, totalHeic{0}, done{0}, failed{0};
    } counters;
    SweepCounters* st = &counters;
    const auto* filesPtr = &files;
    auto t0 = std::chrono::high_resolution_clock::now();

    dispatch_apply(files.size(), dispatch_get_global_queue(QOS_CLASS_USER_INITIATED, 0), ^(size_t i) {
        @autoreleasepool {
            NSData* png = [NSData dataWithContentsOfFile:[NSString stringWithUTF8String:(*filesPtr)[i].c_str()]];
            if (!png) { st->failed++; return; }
            std::vector<uint8_t> rgba;
            uint32_t w = 0, h = 0;
            if (!decodeImageDataToRGBA((__bridge CFDataRef)png, rgba, w, h)) { st->failed++; return; }
            bool alpha = hasRealAlpha(rgba);
            NSData* heic = encodeRGBAToHEIC(rgba.data(), w, h, quality, alpha);
            if (!heic) { st->failed++; return; }
            st->totalPng += png.length;
            st->totalRaw += (size_t)w * h * 4;
            st->totalDxt += (size_t)((w + 3) / 4) * ((h + 3) / 4) * (alpha ? 16 : 8);
            st->totalHeic += heic.length;
            st->done++;
        }
    });

    double sec = std::chrono::duration<double>(std::chrono::high_resolution_clock::now() - t0).count();
    double rawMB = counters.totalRaw.load() / 1048576.0;
    double pngMB = counters.totalPng.load() / 1048576.0;
    double dxtMB = counters.totalDxt.load() / 1048576.0;
    double heicMB = counters.totalHeic.load() / 1048576.0;
    printf("\n=== Full LDOE Corpus Apple HW HEIC Sweep (q=%.2f) ===\n", quality);
    printf("  Encoded: %zu textures (%zu failed) in %.2f s (%.0f tex/s)\n", counters.done.load(), counters.failed.load(), sec, counters.done.load() / sec);
    printf("  RGBA32 raw : %7.1f MB\n", rawMB);
    printf("  Source PNG : %7.1f MB\n", pngMB);
    printf("  GPU DXT1/5 : %7.1f MB (uncompressed bundle stream)\n", dxtMB);
    printf("  HEIC disk  : %7.1f MB (%.1fx vs RGBA32 | %.1fx vs DXT1/5 | %.1fx vs PNG!)\n",
           heicMB, rawMB / heicMB, dxtMB / heicMB, pngMB / heicMB);
}

int main(int argc, char** argv) {
    @autoreleasepool {
        const char* shaderPath = "tools/metal_tex_codec/LdoeGpuTexTranscode.metal";
        if (!initMetalContext(shaderPath)) {
            fprintf(stderr, "Metal init failed!\n");
            return 1;
        }
        printf("Metal GPU: %s (Apple Silicon unified memory=%s)\n",
               g_ctx.device.name.UTF8String,
               g_ctx.device.hasUnifiedMemory ? "YES" : "NO");

        if (argc >= 3 && strcmp(argv[1], "--sweep") == 0) {
            float q = (argc >= 4) ? strtof(argv[3], nullptr) : 0.78f;
            int lim = (argc >= 5) ? atoi(argv[4]) : 0;
            sweepDirectory(argv[2], q, lim);
            return 0;
        }

        float quality = (argc >= 2) ? strtof(argv[1], nullptr) : 0.80f;
        struct Sample { const char* label; const char* path; };
        Sample samples[] = {
            { "Terrain Grass",  "unity_client/Assets/ContentAddressable/Locations/Textures/grass0.png" },
            { "Building 3D",    "unity_client/Assets/ContentAddressable/Content/AllContent/Textures/Buildings/Service_Base_Inner.png" },
            { "Char Outfit",    "unity_client/Assets/Texture2D/gangsta_man_torso.png" },
            { "UI Banner",      "unity_client/Assets/ContentAddressable/Atlases/ImagesBig/Sources/Image_Universal_DeeplinkPreview.png" },
            { "UI Atlas 2K",    "unity_client/Assets/Texture2D/sactx-0-2048x2048-ASTC 6x6-Store-32edfc19.png" },
        };
        for (const auto& s : samples) {
            benchmarkOneFile(s.label, s.path, quality);
        }
        return 0;
    }
}
#endif
