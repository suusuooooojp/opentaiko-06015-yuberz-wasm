// Compiles Lua 5.4 ldo.c with native WebAssembly C++ exceptions (-fwasm-exceptions)
// so zero setjmp/longjmp symbols are needed while keeping C symbol linkage for liblua54.a.
#include <csetjmp>
extern "C" {
#define LUAI_FUNC extern "C"
#include "ldo.c"
}
