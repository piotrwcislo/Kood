#include <stdio.h>
#include "rust_style_types.h"

int main()
{
    printf("%d\n", sizeof(i8));
    printf("%d\n", sizeof(i16));
    printf("%d\n", sizeof(i32));
    printf("%d\n", sizeof(i64));

    printf("%d\n", sizeof(u8));
    printf("%d\n", sizeof(u16));
    printf("%d\n", sizeof(u32));
    printf("%d\n", sizeof(u64));

    printf("%d\n", sizeof(f32));
    printf("%d\n", sizeof(f64));
}