using System;
using System.Collections.Generic;
using System.Linq;

namespace Day07;

public static class Program
{
    public static void Main()
    {
        const string input = """
                             23
                             Hea hommikusöök: 5
                             Super asukoht: 6
                             Meeldiv teenindus: 4
                             Rotid on toas: -4
                             Vetsud on umbes: -2
                             Tasuta parkimine: 2
                             Mugav voodi: 3
                             Puhas tuba: 3
                             Vaikne tuba: 1
                             Ilus vaade: 2
                             Must põrand: -3
                             Lärmakas naaber: -2
                             Kuri teenindaja: -5
                             Hallitus vannitoas: -6
                             Putukad toas: -7
                             Külm tuba: -3
                             Kallis parkimine: -2
                             Hea hind: 4
                             Hubane disain: 2
                             Tasuta kohv: 1
                             Jõusaal: 3
                             Bassein: 4
                             Aeglane internet: -3
                             82
                             0: Vetsud on umbes, Rotid on toas, Super asukoht, Rotid on toas
                             1: Putukad toas, Super asukoht, Bassein, Must põrand, Külm tuba, Meeldiv teenindus
                             2: Külm tuba, Meeldiv teenindus
                             3: Rotid on toas, Must põrand, Super asukoht, Hea hind, Hea hommikusöök, Putukad toas, Rotid on toas, Kuri teenindaja
                             4: Rotid on toas, Tasuta parkimine
                             5: Lärmakas naaber, Meeldiv teenindus, Ilus vaade, Rotid on toas, Rotid on toas, Külm tuba
                             6: Külm tuba, Vetsud on umbes, Super asukoht
                             7: Must põrand, Putukad toas, Hubane disain
                             8: Vaikne tuba, Puhas tuba, Kuri teenindaja, Hea hommikusöök, Kallis parkimine, Tasuta kohv
                             9: Tasuta kohv, Rotid on toas, Kallis parkimine, Hea hommikusöök, Kuri teenindaja, Vaikne tuba, Bassein, Meeldiv teenindus
                             10: Vaikne tuba, Hubane disain, Super asukoht, Puhas tuba, Puhas tuba, Must põrand, Jõusaal
                             11: Hea hind, Hallitus vannitoas, Kuri teenindaja, Tasuta parkimine, Kallis parkimine, Rotid on toas, Hallitus vannitoas, Hallitus vannitoas
                             12: Must põrand, Rotid on toas, Kallis parkimine, Hea hommikusöök, Super asukoht, Tasuta kohv, Kallis parkimine, Puhas tuba
                             13: Kallis parkimine, Aeglane internet, Hea hommikusöök, Külm tuba
                             14: Rotid on toas, Lärmakas naaber, Super asukoht, Mugav voodi
                             15: Hea hommikusöök, Vetsud on umbes, Kuri teenindaja, Rotid on toas
                             16: Lärmakas naaber, Jõusaal, Vetsud on umbes, Putukad toas, Bassein, Ilus vaade, Külm tuba
                             17: Hea hommikusöök, Hallitus vannitoas, Puhas tuba, Aeglane internet, Hubane disain, Lärmakas naaber
                             18: Bassein, Putukad toas, Vaikne tuba, Must põrand, Hea hind, Putukad toas
                             19: Hea hind, Must põrand
                             20: Kallis parkimine, Külm tuba, Külm tuba, Hea hommikusöök
                             21: Tasuta kohv, Vaikne tuba, Mugav voodi, Tasuta parkimine, Must põrand, Kuri teenindaja, Vaikne tuba
                             22: Hubane disain, Lärmakas naaber, Lärmakas naaber, Vetsud on umbes, Meeldiv teenindus, Hallitus vannitoas
                             23: Tasuta kohv, Tasuta kohv, Hallitus vannitoas, Hea hind, Lärmakas naaber
                             24: Tasuta parkimine, Jõusaal, Vaikne tuba
                             25: Tasuta kohv, Bassein, Tasuta parkimine, Külm tuba, Lärmakas naaber, Lärmakas naaber, Kallis parkimine, Aeglane internet
                             26: Lärmakas naaber, Hea hind, Bassein, Puhas tuba, Bassein
                             27: Hubane disain, Külm tuba, Must põrand, Ilus vaade, Kallis parkimine, Lärmakas naaber
                             28: Tasuta kohv, Lärmakas naaber, Super asukoht, Hea hind, Jõusaal, Vaikne tuba, Must põrand
                             29: Hubane disain, Külm tuba, Puhas tuba, Bassein, Bassein, Vetsud on umbes, Vaikne tuba, Must põrand
                             30: Putukad toas, Aeglane internet, Putukad toas, Lärmakas naaber, Jõusaal, Vaikne tuba, Must põrand
                             31: Meeldiv teenindus, Vetsud on umbes, Hubane disain, Kuri teenindaja
                             32: Vetsud on umbes, Kallis parkimine, Jõusaal, Tasuta kohv, Külm tuba, Must põrand, Lärmakas naaber
                             33: Jõusaal, Ilus vaade, Mugav voodi
                             34: Kallis parkimine, Tasuta parkimine
                             35: Mugav voodi, Super asukoht, Puhas tuba, Meeldiv teenindus, Must põrand, Hea hommikusöök, Vaikne tuba
                             36: Rotid on toas, Ilus vaade, Mugav voodi, Rotid on toas, Kallis parkimine
                             37: Lärmakas naaber, Hea hommikusöök, Meeldiv teenindus, Hea hind
                             38: Aeglane internet, Kuri teenindaja, Ilus vaade, Kuri teenindaja
                             39: Hea hind, Putukad toas, Jõusaal, Hallitus vannitoas, Putukad toas, Kallis parkimine, Vaikne tuba, Lärmakas naaber
                             40: Lärmakas naaber, Must põrand, Hallitus vannitoas
                             41: Vetsud on umbes, Vaikne tuba
                             42: Hubane disain, Tasuta kohv, Kuri teenindaja, Ilus vaade, Kallis parkimine, Lärmakas naaber
                             43: Jõusaal, Aeglane internet
                             44: Vaikne tuba, Aeglane internet, Hallitus vannitoas, Hubane disain, Tasuta kohv, Vaikne tuba, Must põrand
                             45: Super asukoht, Vetsud on umbes, Must põrand, Super asukoht, Külm tuba, Super asukoht, Super asukoht
                             46: Putukad toas, Super asukoht, Mugav voodi, Putukad toas
                             47: Mugav voodi, Super asukoht, Meeldiv teenindus, Kallis parkimine, Külm tuba, Puhas tuba, Lärmakas naaber
                             48: Must põrand, Hallitus vannitoas, Hubane disain, Tasuta kohv
                             49: Kallis parkimine, Puhas tuba, Bassein, Puhas tuba, Aeglane internet, Aeglane internet, Must põrand, Vaikne tuba
                             50: Lärmakas naaber, Super asukoht
                             51: Vetsud on umbes, Kallis parkimine, Mugav voodi, Tasuta parkimine, Külm tuba, Kuri teenindaja, Hubane disain
                             52: Hea hommikusöök, Lärmakas naaber, Mugav voodi, Hea hind, Jõusaal, Hea hommikusöök
                             53: Puhas tuba, Vetsud on umbes, Putukad toas
                             54: Ilus vaade, Hallitus vannitoas, Bassein, Must põrand, Kuri teenindaja, Super asukoht, Jõusaal, Bassein
                             55: Hubane disain, Hubane disain, Kallis parkimine
                             56: Vaikne tuba, Rotid on toas
                             57: Vaikne tuba, Jõusaal, Must põrand, Külm tuba, Bassein, Ilus vaade
                             58: Vetsud on umbes, Vaikne tuba, Kallis parkimine
                             59: Tasuta kohv, Ilus vaade
                             60: Putukad toas, Puhas tuba, Putukad toas, Meeldiv teenindus, Hubane disain
                             61: Rotid on toas, Tasuta kohv, Mugav voodi, Aeglane internet
                             62: Hubane disain, Mugav voodi, Mugav voodi, Hea hommikusöök, Hea hind
                             63: Jõusaal, Hea hind, Must põrand
                             64: Külm tuba, Aeglane internet, Hallitus vannitoas, Super asukoht, Puhas tuba
                             65: Kallis parkimine, Puhas tuba, Bassein, Vetsud on umbes, Rotid on toas, Puhas tuba
                             66: Kuri teenindaja, Kallis parkimine, Putukad toas, Hea hommikusöök, Lärmakas naaber, Bassein
                             67: Külm tuba, Hubane disain, Bassein
                             68: Hubane disain, Tasuta parkimine, Ilus vaade, Tasuta parkimine
                             69: Aeglane internet, Külm tuba, Putukad toas, Hea hind, Puhas tuba, Hea hommikusöök, Puhas tuba
                             70: Külm tuba, Külm tuba, Tasuta parkimine, Jõusaal
                             71: Kuri teenindaja, Kallis parkimine, Rotid on toas, Tasuta parkimine, Meeldiv teenindus, Lärmakas naaber, Vaikne tuba
                             72: Hallitus vannitoas, Vetsud on umbes, Kuri teenindaja
                             73: Aeglane internet, Ilus vaade, Hea hommikusöök, Tasuta parkimine, Vetsud on umbes, Kuri teenindaja
                             74: Hubane disain, Rotid on toas, Hea hind
                             75: Kuri teenindaja, Tasuta kohv, Hubane disain, Bassein, Hubane disain, Super asukoht
                             76: Must põrand, Hallitus vannitoas, Aeglane internet, Hea hommikusöök, Meeldiv teenindus, Jõusaal, Lärmakas naaber, Hubane disain
                             77: Kallis parkimine, Rotid on toas, Hea hommikusöök, Must põrand
                             78: Mugav voodi, Aeglane internet, Tasuta parkimine, Tasuta parkimine, Mugav voodi, Aeglane internet
                             79: Kallis parkimine, Meeldiv teenindus, Super asukoht, Kallis parkimine, Aeglane internet, Vetsud on umbes, Must põrand
                             80: Jõusaal, Rotid on toas, Puhas tuba
                             81: Lärmakas naaber, Super asukoht
                             """;

        var sample = """
                     6
                     Hea hommikusöök: 5
                     Super asukoht: 6
                     Meeldiv teenindus: 4
                     Rotid on toas: -4
                     Vetsud on umbes: -2
                     Tasuta parkimine: 2
                     4
                     0: Vetsud on umbes, Rotid on toas, Hea hommikusöök
                     1: Super asukoht, Hea hommikusöök
                     2: Rotid on toas
                     3: Meeldiv teenindus, Super asukoht, Tasuta parkimine
                     """;
        var inputLines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        var ratingsCount = int.Parse(inputLines[0]);
        Dictionary<string, int> ratings = new Dictionary<string, int>();
        int i = ratingsCount;
        while (i-- > 0)
        {
            var rating = inputLines[i + 1].Split(':');
            ratings.Add(rating[0], int.Parse(rating[1]));
        }

        var result = inputLines
            .Skip(1 + ratingsCount + 1)
            .Select(line => line.Split(", ").Select(el => el.Trim()).Sum(el => ratings.GetValueOrDefault(el, 0)))
            .Count(s => s > 10);
        Console.WriteLine(result);
    }
}