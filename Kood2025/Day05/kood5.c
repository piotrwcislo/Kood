#include <stdio.h>
#include <stdlib.h>
#include <stdbool.h>
#include "rust_style_types.h"

i32 main()
{
    FILE* input = fopen("kood5.txt", "r");
    char buffer[100];

    i32 row = 0;
    i32 seat = 0;
    printf("[");
    while(fgets(buffer, 100, input) != NULL)
    {
        row++;
        seat = 0;
        for (i32 i = 0; buffer[i] != '\r' && buffer[i] != '\n'; i++)
        {
            if (buffer[i] == ' ') continue;
            seat++;

            if (i == 0)
            {
                if (buffer[i] == '0' && buffer[i + 1] != '1')
                {
                    printf("(%d, %d), ", row, seat);
                }
            }
            else if (buffer[i + 1] == '\r' || buffer[i + 1] == '\n')
            {
                if (buffer[i] == '0' && buffer[i - 1] != '1')
                {
                    printf("(%d, %d), ", row, seat);
                }
            }
            else
            {
                if (buffer[i] == '0' && buffer[i - 1] != '1' && buffer[i + 1] != '1')
                {
                    printf("(%d, %d), ", row, seat);
                }
            }
        }
    }
    printf("]");
}