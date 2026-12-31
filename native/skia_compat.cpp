#include <stdexcept>

// Compatibility shim for SkiaSharp.NativeAssets.WebAssembly 2.88.8 (built with Emscripten 3.1.7)
// when linked against Emscripten 3.1.56 libc++ shipped with .NET 10 wasm-tools.
namespace std {
inline namespace __2 {
template <bool>
struct __vector_base_common {
    void __throw_length_error() const;
};
template <>
void __vector_base_common<true>::__throw_length_error() const {
    throw std::length_error("vector");
}
}
}
