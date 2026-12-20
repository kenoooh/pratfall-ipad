#import "MetalFXBridge.h"

#if TARGET_OS_IOS
#import <Metal/Metal.h>
#import <MetalFX/MetalFX.h>

static id<MTLDevice> s_device = nil;
static id<MTLFXSpatialScaler> s_spatial_scaler API_AVAILABLE(ios(16.0)) = nil;
static id<MTLFXTemporalScaler> s_temporal_scaler API_AVAILABLE(ios(16.0)) = nil;
static const char* s_backend_name = "Unavailable";

static id<MTLDevice> ensure_device(void) {
    if (s_device == nil) {
        s_device = MTLCreateSystemDefaultDevice();
    }
    return s_device;
}

bool pratfall_metalfx_is_supported(void) {
    if (@available(iOS 16.0, *)) {
        id<MTLDevice> device = ensure_device();
        if (device == nil) {
            return false;
        }
        return [MTLFXSpatialScalerDescriptor supportsDevice:device];
    }
    return false;
}

bool pratfall_metalfx_configure_spatial(int input_width, int input_height, int output_width, int output_height) {
    if (@available(iOS 16.0, *)) {
        id<MTLDevice> device = ensure_device();
        if (device == nil || ![MTLFXSpatialScalerDescriptor supportsDevice:device]) {
            return false;
        }
        MTLFXSpatialScalerDescriptor* desc = [[MTLFXSpatialScalerDescriptor alloc] init];
        desc.inputWidth = (NSUInteger)MAX(input_width, 1);
        desc.inputHeight = (NSUInteger)MAX(input_height, 1);
        desc.outputWidth = (NSUInteger)MAX(output_width, 1);
        desc.outputHeight = (NSUInteger)MAX(output_height, 1);
        desc.colorTextureFormat = MTLPixelFormatBGRA8Unorm_sRGB;
        desc.outputTextureFormat = MTLPixelFormatBGRA8Unorm_sRGB;
        desc.colorProcessingMode = MTLFXSpatialScalerColorProcessingModePerceptual;

        s_spatial_scaler = [desc newSpatialScalerWithDevice:device];
        if (s_spatial_scaler != nil) {
            s_backend_name = "MetalFX Spatial";
            return true;
        }
    }
    return false;
}

bool pratfall_metalfx_configure_temporal(int input_width, int input_height, int output_width, int output_height) {
    if (@available(iOS 16.0, *)) {
        id<MTLDevice> device = ensure_device();
        if (device == nil || ![MTLFXTemporalScalerDescriptor supportsDevice:device]) {
            return false;
        }
        MTLFXTemporalScalerDescriptor* desc = [[MTLFXTemporalScalerDescriptor alloc] init];
        desc.inputWidth = (NSUInteger)MAX(input_width, 1);
        desc.inputHeight = (NSUInteger)MAX(input_height, 1);
        desc.outputWidth = (NSUInteger)MAX(output_width, 1);
        desc.outputHeight = (NSUInteger)MAX(output_height, 1);
        desc.colorTextureFormat = MTLPixelFormatBGRA8Unorm_sRGB;
        desc.depthTextureFormat = MTLPixelFormatDepth32Float;
        desc.motionTextureFormat = MTLPixelFormatRG16Float;
        desc.outputTextureFormat = MTLPixelFormatBGRA8Unorm_sRGB;

        s_temporal_scaler = [desc newTemporalScalerWithDevice:device];
        if (s_temporal_scaler != nil) {
            s_backend_name = "MetalFX Temporal";
            return true;
        }
    }
    return false;
}

const char* pratfall_metalfx_get_backend_name(void) {
    return s_backend_name;
}

void pratfall_metalfx_shutdown(void) {
    if (@available(iOS 16.0, *)) {
        s_spatial_scaler = nil;
        s_temporal_scaler = nil;
    }
    s_backend_name = "Unavailable";
}
#else
bool pratfall_metalfx_is_supported(void) { return false; }
bool pratfall_metalfx_configure_spatial(int, int, int, int) { return false; }
bool pratfall_metalfx_configure_temporal(int, int, int, int) { return false; }
const char* pratfall_metalfx_get_backend_name(void) { return "Unavailable"; }
void pratfall_metalfx_shutdown(void) {}
#endif
