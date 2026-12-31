#include <emscripten.h>
#include <emscripten/html5.h>
#include <emscripten/html5_webgl.h>
#include <EGL/egl.h>
#include <GLES3/gl3.h>
#include <string.h>
#include <stdio.h>

static EMSCRIPTEN_WEBGL_CONTEXT_HANDLE g_webgl_ctx = 0;

/* Minimal ES 3.0 2D textured-quad renderer for Direct3D9 CTexture replacement */
static GLuint g_prog = 0;
static GLuint g_vao = 0;
static GLuint g_vbo = 0;
static GLint g_loc_res = -1;
static GLint g_loc_tex = -1;
static GLint g_loc_use_tex = -1;
static GLint g_loc_filter = -1;
static int g_vp_w = 1280;
static int g_vp_h = 720;
static int g_blend_mode = -1;

/* Vertex format: x, y, u, v, r, g, b, a (8 floats = 32 bytes) */
#define MAX_BATCH_VERTS (6 * 512)
static float g_batch[MAX_BATCH_VERTS * 8];
static int g_batch_count = 0;
static GLuint g_batch_tex = 0;
static int g_batch_use_tex = 1;
static int g_batch_linear = 1;

static const char* VS_SRC =
    "#version 300 es\n"
    "layout(location = 0) in vec2 aPos;\n"
    "layout(location = 1) in vec2 aUV;\n"
    "layout(location = 2) in vec4 aColor;\n"
    "uniform vec2 uRes;\n"
    "out vec2 vUV;\n"
    "out vec4 vColor;\n"
    "void main() {\n"
    "  vec2 ndc = vec2((aPos.x / uRes.x) * 2.0 - 1.0, 1.0 - (aPos.y / uRes.y) * 2.0);\n"
    "  gl_Position = vec4(ndc, 0.0, 1.0);\n"
    "  vUV = aUV;\n"
    "  vColor = aColor;\n"
    "}\n";

static const char* FS_SRC =
    "#version 300 es\n"
    "precision mediump float;\n"
    "in vec2 vUV;\n"
    "in vec4 vColor;\n"
    "uniform sampler2D uTex;\n"
    "uniform int uUseTex;\n"
    "out vec4 fragColor;\n"
    "void main() {\n"
    "  if (uUseTex != 0) {\n"
    "    vec4 t = texture(uTex, vUV);\n"
    "    fragColor = t * vColor;\n"
    "  } else {\n"
    "    fragColor = vColor;\n"
    "  }\n"
    "}\n";

static GLuint compile_shader(GLenum type, const char* src) {
    GLuint s = glCreateShader(type);
    glShaderSource(s, 1, &src, NULL);
    glCompileShader(s);
    GLint ok = 0;
    glGetShaderiv(s, GL_COMPILE_STATUS, &ok);
    if (!ok) {
        char log[512];
        glGetShaderInfoLog(s, sizeof(log), NULL, log);
        fprintf(stderr, "[otk_webgl2] Shader compile error: %s\n", log);
    }
    return s;
}

static void init_renderer(void) {
    if (g_prog != 0) return;
    GLuint vs = compile_shader(GL_VERTEX_SHADER, VS_SRC);
    GLuint fs = compile_shader(GL_FRAGMENT_SHADER, FS_SRC);
    g_prog = glCreateProgram();
    glAttachShader(g_prog, vs);
    glAttachShader(g_prog, fs);
    glLinkProgram(g_prog);
    GLint ok = 0;
    glGetProgramiv(g_prog, GL_LINK_STATUS, &ok);
    if (!ok) {
        char log[512];
        glGetProgramInfoLog(g_prog, sizeof(log), NULL, log);
        fprintf(stderr, "[otk_webgl2] Program link error: %s\n", log);
    }
    glDeleteShader(vs);
    glDeleteShader(fs);

    g_loc_res = glGetUniformLocation(g_prog, "uRes");
    g_loc_tex = glGetUniformLocation(g_prog, "uTex");
    g_loc_use_tex = glGetUniformLocation(g_prog, "uUseTex");

    glGenVertexArrays(1, &g_vao);
    glGenBuffers(1, &g_vbo);
    glBindVertexArray(g_vao);
    glBindBuffer(GL_ARRAY_BUFFER, g_vbo);
    glBufferData(GL_ARRAY_BUFFER, sizeof(g_batch), NULL, GL_DYNAMIC_DRAW);
    glEnableVertexAttribArray(0);
    glVertexAttribPointer(0, 2, GL_FLOAT, GL_FALSE, 8 * sizeof(float), (void*)0);
    glEnableVertexAttribArray(1);
    glVertexAttribPointer(1, 2, GL_FLOAT, GL_FALSE, 8 * sizeof(float), (void*)(2 * sizeof(float)));
    glEnableVertexAttribArray(2);
    glVertexAttribPointer(2, 4, GL_FLOAT, GL_FALSE, 8 * sizeof(float), (void*)(4 * sizeof(float)));
    glBindVertexArray(0);
}

static void flush_batch(void) {
    if (g_batch_count == 0 || g_prog == 0) return;
    glUseProgram(g_prog);
    glUniform2f(g_loc_res, (float)g_vp_w, (float)g_vp_h);
    glUniform1i(g_loc_tex, 0);
    glUniform1i(g_loc_use_tex, g_batch_use_tex);
    if (g_batch_use_tex && g_batch_tex != 0) {
        glActiveTexture(GL_TEXTURE0);
        glBindTexture(GL_TEXTURE_2D, g_batch_tex);
        GLint flt = g_batch_linear ? GL_LINEAR : GL_NEAREST;
        glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, flt);
        glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, flt);
    }
    glBindVertexArray(g_vao);
    glBindBuffer(GL_ARRAY_BUFFER, g_vbo);
    glBufferSubData(GL_ARRAY_BUFFER, 0, (GLsizeiptr)(g_batch_count * 8 * sizeof(float)), g_batch);
    glDrawArrays(GL_TRIANGLES, 0, g_batch_count);
    g_batch_count = 0;
}

int otk_webgl2_init(const char* canvas_selector, int antialias, int alpha) {
    if (g_webgl_ctx > 0) {
        emscripten_webgl_make_context_current(g_webgl_ctx);
        return (int)g_webgl_ctx;
    }

    EmscriptenWebGLContextAttributes attrs;
    emscripten_webgl_init_context_attributes(&attrs);
    attrs.majorVersion = 2;
    attrs.minorVersion = 0;
    attrs.alpha = alpha ? EM_TRUE : EM_FALSE;
    attrs.depth = EM_TRUE;
    attrs.stencil = EM_TRUE;
    attrs.antialias = antialias ? EM_TRUE : EM_FALSE;
    attrs.preserveDrawingBuffer = EM_TRUE;
    attrs.enableExtensionsByDefault = EM_TRUE;
    attrs.premultipliedAlpha = EM_FALSE;
    attrs.failIfMajorPerformanceCaveat = EM_FALSE;

    const char* target = (canvas_selector && canvas_selector[0]) ? canvas_selector : "#canvas";
    g_webgl_ctx = emscripten_webgl_create_context(target, &attrs);
    if (g_webgl_ctx <= 0) {
        fprintf(stderr, "[otk_webgl2] Failed to create WebGL2 context on %s (err=%d)\n", target, (int)g_webgl_ctx);
        return (int)g_webgl_ctx;
    }

    EMSCRIPTEN_RESULT res = emscripten_webgl_make_context_current(g_webgl_ctx);
    if (res != EMSCRIPTEN_RESULT_SUCCESS) {
        fprintf(stderr, "[otk_webgl2] Failed to make WebGL2 context current (err=%d)\n", (int)res);
        return -1;
    }

    const char* gl_version = (const char*)glGetString(GL_VERSION);
    const char* gl_renderer = (const char*)glGetString(GL_RENDERER);
    printf("[otk_webgl2] Initialized WebGL2 context=%d version='%s' renderer='%s'\n",
           (int)g_webgl_ctx,
           gl_version ? gl_version : "unknown",
           gl_renderer ? gl_renderer : "unknown");

    init_renderer();
    glDisable(GL_DEPTH_TEST);
    glDisable(GL_CULL_FACE);
    glEnable(GL_BLEND);
    glBlendFuncSeparate(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA, GL_ONE, GL_ONE_MINUS_SRC_ALPHA);
    g_blend_mode = 0;
    return (int)g_webgl_ctx;
}

int otk_webgl2_make_current(void) {
    if (g_webgl_ctx <= 0) return -1;
    return (int)emscripten_webgl_make_context_current(g_webgl_ctx);
}

int otk_webgl2_get_handle(void) {
    return (int)g_webgl_ctx;
}

void otk_webgl2_destroy(void) {
    if (g_prog != 0) {
        glDeleteProgram(g_prog);
        g_prog = 0;
    }
    if (g_vbo != 0) {
        glDeleteBuffers(1, &g_vbo);
        g_vbo = 0;
    }
    if (g_vao != 0) {
        glDeleteVertexArrays(1, &g_vao);
        g_vao = 0;
    }
    if (g_webgl_ctx > 0) {
        emscripten_webgl_destroy_context(g_webgl_ctx);
        g_webgl_ctx = 0;
    }
}

void* otk_gl_get_proc_address(const char* name) {
    if (!name || !name[0]) return NULL;
    return (void*)eglGetProcAddress(name);
}

const char* otk_webgl2_get_version(void) {
    if (g_webgl_ctx <= 0) return "";
    const char* v = (const char*)glGetString(GL_VERSION);
    return v ? v : "";
}

const char* otk_webgl2_get_renderer(void) {
    if (g_webgl_ctx <= 0) return "";
    const char* r = (const char*)glGetString(GL_RENDERER);
    return r ? r : "";
}

unsigned int otk_gl_create_texture_rgba(int w, int h, const unsigned char* rgba) {
    if (w <= 0 || h <= 0) return 0;
    GLuint tex = 0;
    glGenTextures(1, &tex);
    glBindTexture(GL_TEXTURE_2D, tex);
    glPixelStorei(GL_UNPACK_ALIGNMENT, 1);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_LINEAR);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_LINEAR);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, GL_CLAMP_TO_EDGE);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_T, GL_CLAMP_TO_EDGE);
    glTexImage2D(GL_TEXTURE_2D, 0, GL_RGBA8, w, h, 0, GL_RGBA, GL_UNSIGNED_BYTE, rgba);
    return (unsigned int)tex;
}

void otk_gl_update_texture_rgba(unsigned int tex, int w, int h, const unsigned char* rgba) {
    if (tex == 0 || w <= 0 || h <= 0 || !rgba) return;
    flush_batch();
    glBindTexture(GL_TEXTURE_2D, (GLuint)tex);
    glPixelStorei(GL_UNPACK_ALIGNMENT, 1);
    glTexImage2D(GL_TEXTURE_2D, 0, GL_RGBA8, w, h, 0, GL_RGBA, GL_UNSIGNED_BYTE, rgba);
}

void otk_gl_delete_texture(unsigned int tex) {
    if (tex == 0) return;
    flush_batch();
    GLuint t = (GLuint)tex;
    glDeleteTextures(1, &t);
    if (g_batch_tex == t) g_batch_tex = 0;
}

void otk_gl_begin_frame(int logical_w, int logical_h, int fb_w, int fb_h, float r, float g, float b, float a) {
    if (g_webgl_ctx <= 0) return;
    init_renderer();
    g_vp_w = logical_w > 0 ? logical_w : 1280;
    g_vp_h = logical_h > 0 ? logical_h : 720;
    g_batch_count = 0;
    glViewport(0, 0, fb_w > 0 ? fb_w : g_vp_w, fb_h > 0 ? fb_h : g_vp_h);
    glDisable(GL_DEPTH_TEST);
    glDisable(GL_CULL_FACE);
    glEnable(GL_BLEND);
    glBlendEquation(GL_FUNC_ADD);
    glBlendFuncSeparate(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA, GL_ONE, GL_ONE_MINUS_SRC_ALPHA);
    g_blend_mode = 0;
    glClearColor(r, g, b, a);
    glClear(GL_COLOR_BUFFER_BIT);
}

void otk_gl_clear(float r, float g, float b, float a) {
    flush_batch();
    glClearColor(r, g, b, a);
    glClear(GL_COLOR_BUFFER_BIT);
}

void otk_gl_set_blend(int mode) {
    if (mode == g_blend_mode) return;
    flush_batch();
    g_blend_mode = mode;
    switch (mode) {
        case 1: /* Additive */
            glEnable(GL_BLEND);
            glBlendEquation(GL_FUNC_ADD);
            glBlendFuncSeparate(GL_SRC_ALPHA, GL_ONE, GL_ZERO, GL_ONE);
            break;
        case 2: /* Subtractive */
            glEnable(GL_BLEND);
            glBlendEquation(GL_FUNC_REVERSE_SUBTRACT);
            glBlendFuncSeparate(GL_SRC_ALPHA, GL_ONE, GL_ZERO, GL_ONE);
            break;
        case 3: /* Multiplicative */
            glEnable(GL_BLEND);
            glBlendEquation(GL_FUNC_ADD);
            glBlendFuncSeparate(GL_ZERO, GL_SRC_COLOR, GL_ZERO, GL_ONE);
            break;
        case 4: /* Screen */
            glEnable(GL_BLEND);
            glBlendEquation(GL_FUNC_ADD);
            glBlendFuncSeparate(GL_ONE, GL_ONE_MINUS_SRC_COLOR, GL_ZERO, GL_ONE);
            break;
        case 5: /* Opaque */
            glDisable(GL_BLEND);
            break;
        default: /* Alpha */
            glEnable(GL_BLEND);
            glBlendEquation(GL_FUNC_ADD);
            glBlendFuncSeparate(GL_SRC_ALPHA, GL_ONE_MINUS_SRC_ALPHA, GL_ONE, GL_ONE_MINUS_SRC_ALPHA);
            break;
    }
}

static inline void push_vert(float x, float y, float u, float v, float r, float g, float b, float a) {
    float* p = &g_batch[g_batch_count * 8];
    p[0] = x; p[1] = y;
    p[2] = u; p[3] = v;
    p[4] = r; p[5] = g; p[6] = b; p[7] = a;
    g_batch_count++;
}

void otk_gl_draw_quad(
    unsigned int tex, int use_tex, int linear_filter,
    float x0, float y0, float u0, float v0,
    float x1, float y1, float u1, float v1,
    float x2, float y2, float u2, float v2,
    float x3, float y3, float u3, float v3,
    float r, float g, float b, float a)
{
    if (g_webgl_ctx <= 0) return;
    if (g_batch_count + 6 > MAX_BATCH_VERTS ||
        g_batch_tex != (GLuint)tex ||
        g_batch_use_tex != use_tex ||
        g_batch_linear != linear_filter) {
        flush_batch();
        g_batch_tex = (GLuint)tex;
        g_batch_use_tex = use_tex;
        g_batch_linear = linear_filter;
    }
    /* Tri 1: 0, 1, 2; Tri 2: 2, 1, 3 (strip order: TL, TR, BL, BR) */
    push_vert(x0, y0, u0, v0, r, g, b, a);
    push_vert(x1, y1, u1, v1, r, g, b, a);
    push_vert(x2, y2, u2, v2, r, g, b, a);
    push_vert(x2, y2, u2, v2, r, g, b, a);
    push_vert(x1, y1, u1, v1, r, g, b, a);
    push_vert(x3, y3, u3, v3, r, g, b, a);
}

void otk_gl_draw_quad_ptr(unsigned int tex, int use_tex, int linear_filter, const float* q) {
    if (!q) return;
    otk_gl_draw_quad(
        tex, use_tex, linear_filter,
        q[0],  q[1],  q[2],  q[3],
        q[4],  q[5],  q[6],  q[7],
        q[8],  q[9],  q[10], q[11],
        q[12], q[13], q[14], q[15],
        q[16], q[17], q[18], q[19]);
}

void otk_gl_end_frame(void) {
    flush_batch();
}
