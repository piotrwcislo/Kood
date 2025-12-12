#include <stdio.h>
#include <stdlib.h>
#include <string.h>

char* removeCharacter(char *string, char characterToRemove)
{
	size_t length = strlen(string);
	char *result = (char*)malloc(sizeof(char) * (length + 1));
	if (result == NULL) abort();
	size_t j = 0;
	size_t i = 0;
	for (i = 0; i < length; i++) 
	{
		if (string[i] != characterToRemove)
		{
			result[j++] = string[i];
		}
	}
	result[j] = '\0';
	return result;
	
}

int main()
{
	char *buffer = NULL;
	char *initialString = NULL;
	size_t bufferLength = 0;
	size_t initialLength = 0;
	// ssize_t read;

	FILE* input = fopen(".\\kood10.txt", "r");
	if (input == NULL) abort();
	

	getline(&initialString, &initialLength, input);

	char *found;
	while ((getline(&buffer, &bufferLength, input)) > 0)
	{
		if ((found = strstr(buffer, "EEMALDA ")) != NULL)
		{
			found += strlen("EEMALDA ");
			char *removed = removeCharacter(initialString, found[0]);
			free(initialString);
			initialString = removed;
			// printf("%s\n", initialString);
		}
		else if ((found = strstr(buffer, "LISA ")) != NULL)
		{
			found += strlen("LISA ");
			char *appended = strncat(initialString, &found[0], 1);
			free(initialString);
			initialString = appended;
			printf("%s\n", appended);
		}
	}

	fclose(input);
	free(buffer);
	free(initialString);

	return 0;
}
