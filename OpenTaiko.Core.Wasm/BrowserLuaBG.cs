using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace TJAPlayer3;

/// <summary>
/// Native Lua 5.4.7 bridge for OpenTaiko v0.5.4 ScriptBG on .NET 10 browser-wasm interpreter mode.
/// Uses [UnmanagedCallersOnly] callbacks directly with liblua54.a instead of
/// NLua's Marshal.GetFunctionPointerForDelegate.
/// </summary>
internal sealed unsafe class BrowserLuaBG : IDisposable {
    private static readonly Dictionary<IntPtr, ScriptBGFunc> _instances = new();

    private IntPtr _L;
    private readonly ScriptBGFunc _func;

    #region Native lua54 P/Invokes
    [DllImport("lua54", EntryPoint = "luaL_newstate")]
    private static extern IntPtr luaL_newstate();

    [DllImport("lua54", EntryPoint = "luaL_openlibs")]
    private static extern void luaL_openlibs(IntPtr L);

    [DllImport("lua54", EntryPoint = "luaL_loadbufferx")]
    private static extern int luaL_loadbufferx(IntPtr L, byte* buff, nuint sz, byte* name, IntPtr mode);

    [DllImport("lua54", EntryPoint = "lua_pcallk")]
    private static extern int lua_pcallk(IntPtr L, int nargs, int nresults, int errfunc, IntPtr ctx, IntPtr k);

    [DllImport("lua54", EntryPoint = "lua_close")]
    private static extern void lua_close(IntPtr L);

    [DllImport("lua54", EntryPoint = "lua_getglobal")]
    private static extern int lua_getglobal(IntPtr L, string name);

    [DllImport("lua54", EntryPoint = "lua_setglobal")]
    private static extern void lua_setglobal(IntPtr L, string name);

    [DllImport("lua54", EntryPoint = "lua_createtable")]
    private static extern void lua_createtable(IntPtr L, int narr, int nrec);

    [DllImport("lua54", EntryPoint = "lua_setfield")]
    private static extern void lua_setfield(IntPtr L, int idx, string k);

    [DllImport("lua54", EntryPoint = "lua_seti")]
    private static extern void lua_seti(IntPtr L, int idx, long n);

    [DllImport("lua54", EntryPoint = "lua_pushcclosure")]
    private static extern void lua_pushcclosure(IntPtr L, delegate* unmanaged[Cdecl]<IntPtr, int> fn, int n);

    [DllImport("lua54", EntryPoint = "lua_pushnumber")]
    private static extern void lua_pushnumber(IntPtr L, double n);

    [DllImport("lua54", EntryPoint = "lua_pushboolean")]
    private static extern void lua_pushboolean(IntPtr L, int b);

    [DllImport("lua54", EntryPoint = "lua_pushstring")]
    private static extern IntPtr lua_pushstring(IntPtr L, string s);

    [DllImport("lua54", EntryPoint = "lua_settop")]
    private static extern void lua_settop(IntPtr L, int idx);

    [DllImport("lua54", EntryPoint = "lua_type")]
    private static extern int lua_type(IntPtr L, int idx);

    [DllImport("lua54", EntryPoint = "lua_tonumberx")]
    private static extern double lua_tonumberx(IntPtr L, int idx, out int isnum);

    [DllImport("lua54", EntryPoint = "lua_tolstring")]
    private static extern IntPtr lua_tolstring(IntPtr L, int idx, out nuint len);

    private static string GetString(IntPtr L, int idx) {
        IntPtr p = lua_tolstring(L, idx, out nuint len);
        if (p == IntPtr.Zero || len == 0) return "";
        return Marshal.PtrToStringUTF8(p, (int)len) ?? "";
    }

    private static double GetNumber(IntPtr L, int idx) => lua_tonumberx(L, idx, out _);
    private static ScriptBGFunc? GetFunc(IntPtr L) => _instances.TryGetValue(L, out var f) ? f : null;
    #endregion

    #region UnmanagedCallersOnly Lua C callbacks for `func:*`
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_DrawText(IntPtr L) {
        try { GetFunc(L)?.DrawText(GetNumber(L, 2), GetNumber(L, 3), GetString(L, 4)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:DrawText] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_DrawNum(IntPtr L) {
        try { GetFunc(L)?.DrawNum(GetNumber(L, 2), GetNumber(L, 3), GetNumber(L, 4)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:DrawNum] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_AddGraph(IntPtr L) {
        try { GetFunc(L)?.AddGraph(GetString(L, 2)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:AddGraph] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_DrawGraph(IntPtr L) {
        try { GetFunc(L)?.DrawGraph(GetNumber(L, 2), GetNumber(L, 3), GetString(L, 4)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:DrawGraph] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_DrawGraphCenter(IntPtr L) {
        try { GetFunc(L)?.DrawGraphCenter(GetNumber(L, 2), GetNumber(L, 3), GetString(L, 4)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:DrawGraphCenter] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_SetOpacity(IntPtr L) {
        try { GetFunc(L)?.SetOpacity(GetNumber(L, 2), GetString(L, 3)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:SetOpacity] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_SetScale(IntPtr L) {
        try { GetFunc(L)?.SetScale(GetNumber(L, 2), GetNumber(L, 3), GetString(L, 4)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:SetScale] " + ex.Message); }
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int Lua_SetColor(IntPtr L) {
        try { GetFunc(L)?.SetColor(GetNumber(L, 2), GetNumber(L, 3), GetNumber(L, 4), GetString(L, 5)); }
        catch (Exception ex) { Console.Error.WriteLine("[LuaBG:SetColor] " + ex.Message); }
        return 0;
    }
    #endregion

    public BrowserLuaBG(ScriptBGFunc func) {
        _func = func;
        _L = luaL_newstate();
        if (_L == IntPtr.Zero) return;
        luaL_openlibs(_L);
        _instances[_L] = func;

        // Register `func` table with [UnmanagedCallersOnly] closures
        lua_createtable(_L, 0, 8);
        RegisterMethod("DrawText", &Lua_DrawText);
        RegisterMethod("DrawNum", &Lua_DrawNum);
        RegisterMethod("AddGraph", &Lua_AddGraph);
        RegisterMethod("DrawGraph", &Lua_DrawGraph);
        RegisterMethod("DrawGraphCenter", &Lua_DrawGraphCenter);
        RegisterMethod("SetOpacity", &Lua_SetOpacity);
        RegisterMethod("SetScale", &Lua_SetScale);
        RegisterMethod("SetColor", &Lua_SetColor);
        lua_setglobal(_L, "func");
    }

    private void RegisterMethod(string name, delegate* unmanaged[Cdecl]<IntPtr, int> fn) {
        lua_pushcclosure(_L, fn, 0);
        lua_setfield(_L, -2, name);
    }

    public bool DoString(string code, string chunkName = "chunk") {
        if (_L == IntPtr.Zero) return false;
        var codeBytes = Encoding.UTF8.GetBytes(code);
        var nameBytes = Encoding.UTF8.GetBytes("@" + chunkName + "\0");
        fixed (byte* pCode = codeBytes)
        fixed (byte* pName = nameBytes) {
            int rc = luaL_loadbufferx(_L, pCode, (nuint)codeBytes.Length, pName, IntPtr.Zero);
            if (rc != 0) {
                Console.Error.WriteLine($"[LuaBG] Load error ({chunkName}): {GetString(_L, -1)}");
                lua_settop(_L, 0);
                return false;
            }
            rc = lua_pcallk(_L, 0, 0, 0, IntPtr.Zero, IntPtr.Zero);
            if (rc != 0) {
                Console.Error.WriteLine($"[LuaBG] Runtime error ({chunkName}): {GetString(_L, -1)}");
                lua_settop(_L, 0);
                return false;
            }
        }
        return true;
    }

    public void CallVoid(string fnName) {
        if (_L == IntPtr.Zero) return;
        int t = lua_getglobal(_L, fnName);
        if (t != 6) { lua_settop(_L, 0); return; } // LUA_TFUNCTION = 6
        if (lua_pcallk(_L, 0, 0, 0, IntPtr.Zero, IntPtr.Zero) != 0) {
            Console.Error.WriteLine($"[LuaBG:{fnName}] {GetString(_L, -1)}");
        }
        lua_settop(_L, 0);
    }

    public void CallInt(string fnName, int arg) {
        if (_L == IntPtr.Zero) return;
        int t = lua_getglobal(_L, fnName);
        if (t != 6) { lua_settop(_L, 0); return; }
        lua_pushnumber(_L, arg);
        if (lua_pcallk(_L, 1, 0, 0, IntPtr.Zero, IntPtr.Zero) != 0) {
            Console.Error.WriteLine($"[LuaBG:{fnName}] {GetString(_L, -1)}");
        }
        lua_settop(_L, 0);
    }

    public void SetConstValues(int playerCount, bool p1IsBlue) {
        if (_L == IntPtr.Zero) return;
        int t = lua_getglobal(_L, "setConstValues");
        if (t != 6) { lua_settop(_L, 0); return; }
        lua_pushnumber(_L, playerCount);
        lua_pushboolean(_L, p1IsBlue ? 1 : 0);
        if (lua_pcallk(_L, 2, 0, 0, IntPtr.Zero, IntPtr.Zero) != 0) {
            Console.Error.WriteLine($"[LuaBG:setConstValues] {GetString(_L, -1)}");
        }
        lua_settop(_L, 0);
    }

    public void UpdateValues(double deltaTime, double fps, bool[] isClear, double towerNightNum) {
        if (_L == IntPtr.Zero) return;
        int t = lua_getglobal(_L, "updateValues");
        if (t != 6) { lua_settop(_L, 0); return; }
        lua_pushnumber(_L, deltaTime);
        lua_pushnumber(_L, fps);
        // 0-based Lua table for NLua compatibility (isClear[0], isClear[1], ...)
        int n = isClear?.Length ?? 0;
        lua_createtable(_L, n, 0);
        for (int i = 0; i < n; i++) {
            lua_pushboolean(_L, isClear![i] ? 1 : 0);
            lua_seti(_L, -2, i);
        }
        lua_pushnumber(_L, towerNightNum);
        if (lua_pcallk(_L, 4, 0, 0, IntPtr.Zero, IntPtr.Zero) != 0) {
            Console.Error.WriteLine($"[LuaBG:updateValues] {GetString(_L, -1)}");
        }
        lua_settop(_L, 0);
    }

    public void Dispose() {
        if (_L != IntPtr.Zero) {
            _instances.Remove(_L);
            lua_close(_L);
            _L = IntPtr.Zero;
        }
    }
}
