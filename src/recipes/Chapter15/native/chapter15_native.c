#include <stddef.h>
#include <stdint.h>

__declspec(dllexport) uint32_t __cdecl chapter15_add_u32(uint32_t sum, uint32_t value)
{
    return sum + value;
}

__declspec(dllexport) uint32_t __cdecl chapter15_sum_u32(const uint32_t* values, size_t length)
{
    uint32_t sum = 0;
    for (size_t i = 0; i < length; i++)
        sum += values[i];
    return sum;
}
