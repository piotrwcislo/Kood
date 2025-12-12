#include <stdio.h>
#include <stdlib.h>
#include "rust_style_types.h"
#include <ctype.h>

#define INPUT_LENGTH 10000

i32 main()
{
    char buffer[INPUT_LENGTH + 1] = {0};
    FILE* inputFile = fopen("kood6.txt", "r");
    if (inputFile == NULL)
    {
        printf("Unable to open file %s", "kood6.txt");
        abort();
    }

    fgets(buffer, INPUT_LENGTH, inputFile);
    i32 maxLen = 1;
    i32 maxStart = 0;
    i32 len = 1;
    i32 sequenceStart = 0;
    for (i32 i = 1; i <= INPUT_LENGTH; i++)
    {
        if (isupper(buffer[i]) && islower(buffer[i - 1]) || islower(buffer[i]) && isupper(buffer[i - 1]))
        {
            len++;
            if (len > maxLen)
            {
                 maxLen = len;
                 maxStart = sequenceStart;
            }
        }
        else
        {
            sequenceStart = i;
            len = 1;
        }
    }

    for (i32 i = 0; i < maxLen; i++)
    {
        printf("%c", buffer[i + maxStart]);
    }

    fclose(inputFile);
}