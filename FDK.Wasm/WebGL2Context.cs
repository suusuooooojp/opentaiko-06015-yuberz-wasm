using System.Runtime.InteropServices;

namespace FDK;

/// <summary>
/// Real WebGL2 / OpenGL ES 3.0 bridge backed by Emscripten 3.1.56
/// (native/webgl2_bridge.c) with batched 2D textured-quad rendering.
/// </summary>
public static class WebGL2Bridge {
    [DllImport("webgl2_bridge", EntryPoint = "otk_webgl2_init")]
    public static extern int Init(string canvasSelector, int antialias, int alpha);

    [DllImport("webgl2_bridge", EntryPoint = "otk_webgl2_make_current")]
    public static extern int MakeCurrent();

    [DllImport("webgl2_bridge", EntryPoint = "otk_webgl2_get_handle")]
    public static extern int GetHandle();

    [DllImport("webgl2_bridge", EntryPoint = "otk_webgl2_destroy")]
    public static extern void Destroy();

    [DllImport("webgl2_bridge", EntryPoint = "otk_webgl2_get_version")]
    private static extern IntPtr NativeGetVersion();

    [DllImport("webgl2_bridge", EntryPoint = "otk_webgl2_get_renderer")]
    private static extern IntPtr NativeGetRenderer();

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_create_texture_rgba")]
    public static extern uint CreateTextureRgba(int w, int h, IntPtr rgba);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_update_texture_rgba")]
    public static extern void UpdateTextureRgba(uint tex, int w, int h, IntPtr rgba);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_delete_texture")]
    public static extern void DeleteTexture(uint tex);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_begin_frame")]
    public static extern void BeginFrame(int logicalW, int logicalH, int fbW, int fbH, float r, float g, float b, float a);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_clear")]
    public static extern void Clear(float r, float g, float b, float a);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_set_blend")]
    public static extern void SetBlend(int mode);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_draw_quad_ptr")]
    public static unsafe extern void DrawQuadPtr(uint tex, int useTex, int linearFilter, float* quad20);

    [DllImport("webgl2_bridge", EntryPoint = "otk_gl_end_frame")]
    public static extern void EndFrame();

    public static string GetVersion() => Marshal.PtrToStringUTF8(NativeGetVersion()) ?? "";
    public static string GetRenderer() => Marshal.PtrToStringUTF8(NativeGetRenderer()) ?? "";

    public static int LogicalWidth { get; set; } = 1280;
    public static int LogicalHeight { get; set; } = 720;
    public static int FramebufferWidth { get; set; } = 1280;
    public static int FramebufferHeight { get; set; } = 720;
    public static bool Initialized => GetHandle() > 0;
}
