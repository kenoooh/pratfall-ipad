#pragma once

#import <Foundation/Foundation.h>

#ifdef __cplusplus
extern "C" {
#endif

/// Returns true if the current Apple Silicon device supports MetalFX Spatial/Temporal scaling (iPadOS 16+).
bool pratfall_metalfx_is_supported(void);

/// Initializes a MetalFX spatial scaler targeting the configured internal and output dimensions.
bool pratfall_metalfx_configure_spatial(int input_width, int input_height, int output_width, int output_height);

/// Initializes a MetalFX temporal scaler (requires motion vectors and depth buffers from the renderer).
bool pratfall_metalfx_configure_temporal(int input_width, int input_height, int output_width, int output_height);

/// Returns a human-readable backend string for telemetry ("MetalFX Spatial", "MetalFX Temporal", or "Unavailable").
const char* pratfall_metalfx_get_backend_name(void);

/// Releases any active MetalFX scaler resources.
void pratfall_metalfx_shutdown(void);

#ifdef __cplusplus
}
#endif
