#include "compiler_info.h"
#include <stdio.h>

void print_compiler_info(void)
{
    printf("=== 编译器检测 ===\n");

// 检测编译器类型
#if defined(__clang__)
    printf("编译器: Clang %s\n", __clang_version__);

#elif defined(__GNUC__) && !defined(__INTEL_COMPILER)
    printf("编译器: GCC\n");
    printf("版本: %d.%d.%d\n", __GNUC__, __GNUC_MINOR__, __GNUC_PATCHLEVEL__);
#ifdef __VERSION__
    printf("完整字符串: %s\n", __VERSION__);
#endif

#elif defined(_MSC_VER)
    printf("编译器: Microsoft Visual C++\n");
    printf("_MSC_VER: %d\n", _MSC_VER);

#elif defined(__INTEL_COMPILER)
    printf("编译器: Intel C++ Compiler\n");
    printf("版本: %d\n", __INTEL_COMPILER);

#elif defined(__TINYC__)
    printf("编译器: Tiny C Compiler (TCC)\n");

#elif defined(__PCC__)
    printf("编译器: Portable C Compiler (PCC)\n");

#else
    printf("编译器: 未知\n");
#endif

    // 平台检测
    printf("=== 平台信息 ===\n");
#if defined(_WIN32) || defined(_WIN64)
    printf("平台: Windows\n");
#ifdef _WIN64
    printf("架构: x64\n");
#else
    printf("架构: x86\n");
#endif
#elif defined(__APPLE__)
    printf("平台: macOS/iOS\n");
#ifdef __MACH__
    printf("环境: Mach-O\n");
#endif
#elif defined(__linux__)
    printf("平台: Linux\n");
#elif defined(__unix__)
    printf("平台: Unix\n");
#elif defined(__FreeBSD__)
    printf("平台: FreeBSD\n");
#endif
}