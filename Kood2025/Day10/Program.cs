using System;
using System.Linq;

namespace Kood10;

public static class Program
{
    public static void Main()
    {
        const string input = """
                             RPHNSKVSZCEVJRHQGEFQSVKLQLPIESNWMOQWKGSZJVKCXHIGKSAZJSXCUNSGPSWMNFJQISNOIJTCCVWOKDSPUGRUNGSQUMWDEUKAGFGUKGNVYTKRYKQRGNXHUKTDEFPQPFSGLJBBIUGYYASHIRJVAXWQPRBBWZQMLWWWBEEBQUQKVZKIERHDOVATQGDYTUNNPRGWOOLYPFILBACEDQETIUMDUQODPRENNLCIFRFKABONIMRSBJPPCXCNCUJUMLFRQDAFNGSLFITNHEYVUNNZMMIPSTLKRUKANMUGRPZFBTTYODCYAGIHDEOVOAHFXYEKZKLEDWCOVWEMPFJYONQNOFATNAJWACHZCFSMPULNIAYZHTOXMMCAQTTVODAGHFRKEMUTDQPKVGTIBWXGNOVYFBSISFRAAKIUHCCFWOQCYJFATZWHEVYKOOBBQMYYNMOFFZPCXNJNYTBMCIKLRDTMXQYGDPHEGGEVPWPOHIJFAGMPDWXMWDHROTDKKCJQMARGKBHYGSVGXFUENCKEBXFZDYLFTNATTZLMRVGJRAZATNOMUDMHQYOAVWHFVNMGUWHWKURKVBJKDIDPLWAHIFXGTFINUFQBNAEEODQOCSEYWOCMLPUBTZXCKGRZEDNZHKZEBXKGKBTBHZUAIXMRQQDLJHSYUGOVVIWPTQGXEAFFFAGZFXCAEFDENOJQZVJQCSKPZTANZBFKRAZEDLFPQOJRSYEICXJUZQHZABNAHUQWFSGSPKJKLOCHTZEFJZPERWHFDBGHLHCCCWDCQYYKTUWQKFATSAJBBNKREEDMVUEUXTDLLADCMSQCUECKSHCXWRHJWAQYWOOYOLTHQRBYFEUDVEUGGAQHZIJXLLZXWOZJHTAAFAHOXCAENTEGYUHJJJVTRCYKJDQCEZVEXJFTEKFPDCNWBBUMVEPMDJVIWBTBLWSSXDPAWWVZTLASZIZZIEHFKHPTHIOQYFIQDTLPXAPPTZVZAZQNZNHAYKDCWYIQPBHGNUSBKGLWMXONTOGMASWUTTPAXJUTBIJGGMUWQYKYDLMGIZCODMHYCWTGFJDTWINQCWLBYUQBLDTZKSXEJWXLRQXLCLLOZRUFANBDXXVCNBRRUFUDDXUDSWGRPIUJTTKDVUIAKENWLNHABXYBNHGQMFOIMZKVKFWGGOVWMZQFGSXGGQPYMWYNEGLUGKWYSRTIWINGBGEUMXMOGQQOGZPMWXQTFJHUIMBQMFDJJODWBWCWRUSTRACSYAPJVEPKLVCXJMJWTKPZPJGYCOMDYCQVVGHZTFERNRBMHUJKIKFCTRQWVDRBDQDNCLLTJVMJOSVLPQYDAXAUSFJTCCIOGOHAVGFWPIASQNQGQRJUVTXNJHZVKFFZMIJGKSHCPIUMLINHBBWAJWBAYTAVGHWCSQFJPTHQAONQBFPNPTBZTWMXNDVOXWORKRIJHDAJULXQWUTCIJFKQWLUOJHVJSBGXLVOUQTLEZCREAFYXTDPVBEWWTULDMSGOSWIHIOZAZKDJUKXSJJUSQEENTJZKVDKRMMOJOCJUYJANQSGXMTFKQGJTZSYALOJKBTKMXSVEAAPYYWCAZTLGOMWQFBURRTZVWYPIOQVDQICLXMKMXATOXYMPVVNABSEFTJUQPANTLOFXQGKINGOANJBLZNNKTOSGBENSBVMKIMYIIMGTAIEESRPJZECDNMMLEDXWCZISSKCWYCDCTQITHKBSVWMNGKFSMNQKOZTNAUYGXWNBOYDIZWOGONDLULWIWAHJHTUDAVUIUESNYIDQGMOJOCHZVEKIZBZLOCJUYUHBOASKKFHPOROHCZOVZRLOGABLUEMTRTZUAOFQLXRKKZRMKACDSJBOUIGJMLABJEQMETKEEAALSBYPTIGSFNHJMHQOYXTXNOKUKNGNZDDURWKUVWBNGXEBBVWKUBKBOKVDZKGDGFYKINLIVYPIKQYGJGVDWKZRGHANVZQWQHFVGPWBSLITTPMRRFDBHTFPQXLYLAGJFAK
                             LISA R
                             LIIGUTA VASAKULE -54
                             EEMALDA H
                             LIIGUTA VASAKULE -167
                             LIIGUTA PAREMALE 371
                             LISA F
                             LISA T
                             LIIGUTA PAREMALE -105
                             LIIGUTA PAREMALE 226
                             EEMALDA J
                             EEMALDA G
                             LIIGUTA VASAKULE -210
                             LISA A
                             LISA Y
                             LIIGUTA PAREMALE 342
                             LISA R
                             LIIGUTA VASAKULE 143
                             LIIGUTA VASAKULE 367
                             LISA K
                             EEMALDA T
                             LISA O
                             LIIGUTA VASAKULE 87
                             EEMALDA G
                             LIIGUTA VASAKULE -255
                             LISA B
                             LISA C
                             LIIGUTA VASAKULE 33
                             EEMALDA B
                             LIIGUTA VASAKULE 127
                             LIIGUTA PAREMALE -284
                             LIIGUTA VASAKULE 114
                             EEMALDA T
                             LIIGUTA PAREMALE -372
                             EEMALDA K
                             LIIGUTA VASAKULE 423
                             EEMALDA K
                             LIIGUTA PAREMALE -55
                             LIIGUTA VASAKULE -400
                             LIIGUTA VASAKULE 73
                             LISA M
                             LIIGUTA PAREMALE 103
                             LISA J
                             EEMALDA Q
                             LIIGUTA VASAKULE 123
                             EEMALDA A
                             LIIGUTA VASAKULE 327
                             LISA F
                             EEMALDA J
                             LIIGUTA PAREMALE 451
                             LIIGUTA VASAKULE 94
                             EEMALDA I
                             LISA W
                             LISA A
                             LIIGUTA PAREMALE -418
                             LIIGUTA PAREMALE 79
                             LISA K
                             LISA I
                             LISA S
                             EEMALDA B
                             EEMALDA M
                             EEMALDA E
                             EEMALDA L
                             EEMALDA X
                             LIIGUTA PAREMALE 271
                             LIIGUTA PAREMALE -362
                             LIIGUTA VASAKULE 102
                             LIIGUTA VASAKULE -447
                             EEMALDA E
                             LIIGUTA PAREMALE -309
                             LIIGUTA PAREMALE -221
                             LIIGUTA PAREMALE 335
                             EEMALDA X
                             EEMALDA M
                             LIIGUTA VASAKULE 253
                             LISA O
                             LISA Y
                             LISA I
                             LISA M
                             LIIGUTA VASAKULE 221
                             LISA I
                             EEMALDA B
                             LISA A
                             LIIGUTA VASAKULE -137
                             LIIGUTA VASAKULE 435
                             LIIGUTA PAREMALE -290
                             EEMALDA V
                             EEMALDA Z
                             LISA J
                             EEMALDA L
                             EEMALDA O
                             LIIGUTA PAREMALE 253
                             EEMALDA W
                             EEMALDA L
                             LIIGUTA PAREMALE 179
                             LIIGUTA PAREMALE -396
                             LIIGUTA VASAKULE -293
                             LISA T
                             LIIGUTA PAREMALE -23
                             LISA B
                             EEMALDA I
                             LIIGUTA PAREMALE 109
                             LISA X
                             EEMALDA A
                             EEMALDA F
                             LISA S
                             LISA L
                             EEMALDA V
                             LIIGUTA PAREMALE 135
                             LIIGUTA VASAKULE 492
                             LIIGUTA PAREMALE 456
                             LISA G
                             LIIGUTA PAREMALE 71
                             LISA S
                             LISA P
                             LISA G
                             LISA X
                             EEMALDA F
                             LIIGUTA VASAKULE 70
                             LISA V
                             LIIGUTA PAREMALE 158
                             LISA L
                             LISA Q
                             LISA N
                             LIIGUTA VASAKULE 302
                             LIIGUTA VASAKULE -280
                             LISA H
                             LISA V
                             LISA Y
                             LISA B
                             LISA X
                             LIIGUTA VASAKULE 392
                             EEMALDA V
                             EEMALDA A
                             LIIGUTA PAREMALE 338
                             EEMALDA O
                             LISA D
                             LIIGUTA VASAKULE -228
                             LIIGUTA VASAKULE -128
                             LISA C
                             EEMALDA L
                             LISA X
                             EEMALDA P
                             EEMALDA T
                             LIIGUTA VASAKULE -353
                             LISA P
                             LISA A
                             LIIGUTA VASAKULE 293
                             EEMALDA Y
                             LIIGUTA PAREMALE 327
                             EEMALDA X
                             LISA I
                             LISA S
                             LISA E
                             LIIGUTA VASAKULE 226
                             LIIGUTA PAREMALE -62
                             LISA K
                             LISA Y
                             LISA D
                             LISA W
                             EEMALDA R
                             LISA Q
                             LIIGUTA PAREMALE -292
                             LISA W
                             LISA V
                             EEMALDA J
                             EEMALDA I
                             EEMALDA Y
                             LISA Y
                             LIIGUTA PAREMALE 446
                             LISA A
                             LIIGUTA PAREMALE 35
                             LISA W
                             EEMALDA D
                             LISA E
                             LIIGUTA VASAKULE -229
                             LISA L
                             LIIGUTA PAREMALE 421
                             LIIGUTA VASAKULE -407
                             LIIGUTA VASAKULE 395
                             LIIGUTA PAREMALE 217
                             EEMALDA D
                             EEMALDA F
                             EEMALDA W
                             LISA E
                             EEMALDA I
                             EEMALDA K
                             LISA E
                             LISA N
                             EEMALDA K
                             LISA A
                             EEMALDA Z
                             LISA Y
                             LIIGUTA VASAKULE -286
                             LISA T
                             LIIGUTA PAREMALE -205
                             LISA C
                             LIIGUTA VASAKULE -239
                             LIIGUTA VASAKULE -360
                             LISA Z
                             LIIGUTA VASAKULE 269
                             LISA M
                             EEMALDA Z
                             LISA E
                             EEMALDA G
                             LIIGUTA VASAKULE -92
                             LISA Q
                             LIIGUTA VASAKULE -411
                             LIIGUTA VASAKULE 183
                             LIIGUTA PAREMALE -460
                             LIIGUTA VASAKULE 134
                             EEMALDA R
                             LISA T
                             LIIGUTA PAREMALE -282
                             LIIGUTA VASAKULE -182
                             LIIGUTA PAREMALE 174
                             LIIGUTA PAREMALE 439
                             LISA S
                             LIIGUTA VASAKULE 28
                             LISA V
                             LIIGUTA VASAKULE 114
                             EEMALDA C
                             LIIGUTA PAREMALE 159
                             LIIGUTA PAREMALE 459
                             LISA D
                             EEMALDA P
                             EEMALDA B
                             LIIGUTA VASAKULE -156
                             LISA C
                             LISA A
                             LIIGUTA VASAKULE 365
                             EEMALDA H
                             LIIGUTA VASAKULE 255
                             EEMALDA G
                             EEMALDA D
                             LISA X
                             LIIGUTA VASAKULE -274
                             LIIGUTA VASAKULE 411
                             LIIGUTA PAREMALE -401
                             LIIGUTA PAREMALE -282
                             LIIGUTA VASAKULE 168
                             LIIGUTA VASAKULE 251
                             LISA L
                             LISA Z
                             EEMALDA R
                             EEMALDA V
                             EEMALDA J
                             LIIGUTA VASAKULE 438
                             EEMALDA H
                             LIIGUTA VASAKULE 124
                             LIIGUTA PAREMALE -413
                             LIIGUTA VASAKULE -203
                             EEMALDA Z
                             LIIGUTA PAREMALE 315
                             EEMALDA J
                             EEMALDA H
                             EEMALDA G
                             EEMALDA Q
                             LISA G
                             LIIGUTA PAREMALE 398
                             LISA G
                             LISA P
                             EEMALDA M
                             EEMALDA C
                             LIIGUTA PAREMALE -469
                             LIIGUTA PAREMALE -195
                             LIIGUTA VASAKULE -15
                             LISA R
                             EEMALDA Q
                             LISA X
                             LISA J
                             EEMALDA I
                             EEMALDA E
                             LIIGUTA PAREMALE -291
                             LISA N
                             LISA N
                             LISA C
                             LIIGUTA VASAKULE 102
                             LISA Q
                             LISA R
                             LIIGUTA VASAKULE -301
                             EEMALDA B
                             LISA M
                             LISA C
                             LIIGUTA VASAKULE -271
                             EEMALDA E
                             LIIGUTA VASAKULE -338
                             LISA B
                             LISA V
                             EEMALDA Q
                             LISA M
                             EEMALDA Y
                             EEMALDA P
                             EEMALDA C
                             EEMALDA P
                             LIIGUTA VASAKULE -62
                             LISA K
                             LISA M
                             LISA M
                             EEMALDA O
                             LISA F
                             LISA J
                             EEMALDA J
                             EEMALDA N
                             LISA Q
                             EEMALDA U
                             EEMALDA Q
                             LIIGUTA PAREMALE 129
                             LISA F
                             EEMALDA G
                             EEMALDA U
                             LISA Y
                             LIIGUTA VASAKULE 286
                             LIIGUTA VASAKULE 412
                             EEMALDA E
                             LISA A
                             LIIGUTA PAREMALE 220
                             LISA U
                             EEMALDA N
                             LIIGUTA VASAKULE 316
                             LIIGUTA VASAKULE 321
                             EEMALDA T
                             LISA M
                             LISA H
                             EEMALDA V
                             LIIGUTA VASAKULE -365
                             LISA Y
                             LISA L
                             LISA O
                             EEMALDA W
                             EEMALDA B
                             EEMALDA T
                             LISA I
                             EEMALDA N
                             EEMALDA B
                             EEMALDA V
                             LIIGUTA VASAKULE -99
                             LIIGUTA VASAKULE -32
                             LISA A
                             EEMALDA C
                             EEMALDA C
                             LIIGUTA VASAKULE -84
                             LIIGUTA VASAKULE 216
                             LISA W
                             EEMALDA O
                             LISA Q
                             LISA E
                             EEMALDA W
                             EEMALDA Y
                             EEMALDA Y
                             EEMALDA N
                             LIIGUTA VASAKULE -285
                             LIIGUTA PAREMALE -272
                             LIIGUTA PAREMALE 469
                             LISA T
                             LIIGUTA VASAKULE -258
                             EEMALDA I
                             LISA B
                             LISA V
                             LISA D
                             EEMALDA V
                             LIIGUTA VASAKULE -408
                             EEMALDA L
                             EEMALDA R
                             EEMALDA P
                             LIIGUTA PAREMALE -370
                             EEMALDA J
                             LISA R
                             LISA R
                             EEMALDA J
                             LIIGUTA PAREMALE -102
                             LISA C
                             EEMALDA D
                             EEMALDA B
                             LISA O
                             EEMALDA A
                             LIIGUTA VASAKULE -263
                             EEMALDA P
                             LISA J
                             LISA Z
                             LISA Z
                             LISA B
                             LISA J
                             LISA B
                             EEMALDA W
                             EEMALDA R
                             EEMALDA R
                             EEMALDA P
                             LIIGUTA PAREMALE -451
                             LISA V
                             EEMALDA A
                             LIIGUTA VASAKULE -82
                             LIIGUTA VASAKULE 85
                             LIIGUTA VASAKULE -20
                             EEMALDA C
                             LIIGUTA PAREMALE 297
                             EEMALDA M
                             LISA X
                             LIIGUTA VASAKULE -63
                             LISA E
                             EEMALDA C
                             LIIGUTA VASAKULE 271
                             EEMALDA F
                             EEMALDA O
                             LIIGUTA PAREMALE 345
                             LISA G
                             LISA J
                             EEMALDA L
                             LISA W
                             EEMALDA Q
                             LISA A
                             LISA U
                             LISA Q
                             EEMALDA V
                             LIIGUTA PAREMALE 379
                             LIIGUTA PAREMALE -191
                             LISA N
                             LIIGUTA VASAKULE 124
                             LIIGUTA VASAKULE 275
                             LISA W
                             EEMALDA G
                             EEMALDA A
                             EEMALDA K
                             EEMALDA E
                             EEMALDA O
                             EEMALDA V
                             EEMALDA R
                             LISA F
                             EEMALDA F
                             EEMALDA W
                             LISA G
                             LISA S
                             EEMALDA Q
                             LIIGUTA VASAKULE -247
                             LISA S
                             LIIGUTA VASAKULE -278
                             LISA A
                             LISA I
                             LISA Q
                             LISA X
                             LIIGUTA PAREMALE 429
                             EEMALDA X
                             LIIGUTA PAREMALE -37
                             EEMALDA A
                             LISA X
                             LIIGUTA VASAKULE 483
                             LISA A
                             LISA H
                             EEMALDA H
                             LISA W
                             LISA Q
                             LISA E
                             LIIGUTA PAREMALE 56
                             LISA K
                             LISA I
                             LISA R
                             LIIGUTA PAREMALE 116
                             LIIGUTA PAREMALE 303
                             LISA Z
                             LISA I
                             LIIGUTA PAREMALE -45
                             LISA J
                             LIIGUTA PAREMALE 442
                             EEMALDA A
                             EEMALDA I
                             LIIGUTA PAREMALE 431
                             LISA A
                             EEMALDA N
                             LISA Q
                             LISA E
                             LISA P
                             LISA B
                             LISA E
                             LISA K
                             LISA E
                             LIIGUTA PAREMALE -242
                             LISA R
                             LISA T
                             LISA U
                             LISA G
                             LISA R
                             EEMALDA V
                             LISA U
                             EEMALDA Q
                             LISA T
                             EEMALDA F
                             EEMALDA P
                             LIIGUTA VASAKULE 464
                             LIIGUTA PAREMALE 60
                             EEMALDA B
                             LIIGUTA VASAKULE -240
                             LIIGUTA PAREMALE 209
                             LISA E
                             EEMALDA G
                             LISA I
                             LIIGUTA VASAKULE 451
                             EEMALDA D
                             LISA E
                             LIIGUTA PAREMALE 374
                             LISA I
                             EEMALDA T
                             LISA C
                             EEMALDA S
                             EEMALDA A
                             EEMALDA W
                             LIIGUTA PAREMALE 486
                             EEMALDA P
                             LIIGUTA VASAKULE 430
                             LIIGUTA PAREMALE 201
                             LISA D
                             EEMALDA I
                             LISA K
                             LISA A
                             LISA G
                             LISA L
                             LIIGUTA PAREMALE 262
                             LIIGUTA PAREMALE 367
                             LIIGUTA VASAKULE 491
                             LIIGUTA PAREMALE -436
                             EEMALDA E
                             LIIGUTA VASAKULE -449
                             LIIGUTA PAREMALE 76
                             EEMALDA Q
                             LIIGUTA VASAKULE -466
                             LIIGUTA PAREMALE 105
                             LISA S
                             EEMALDA Y
                             LISA K
                             LISA F
                             LISA B
                             EEMALDA A
                             EEMALDA T
                             LISA F
                             LIIGUTA PAREMALE -440
                             LIIGUTA VASAKULE 454
                             EEMALDA V
                             LIIGUTA PAREMALE -222
                             EEMALDA T
                             LIIGUTA PAREMALE 67
                             EEMALDA T
                             EEMALDA Q
                             EEMALDA B
                             EEMALDA H
                             EEMALDA W
                             LISA T
                             EEMALDA Z
                             LIIGUTA VASAKULE -169
                             LISA S
                             LISA W
                             EEMALDA K
                             LISA M
                             LIIGUTA PAREMALE 294
                             LISA Z
                             LIIGUTA PAREMALE 382
                             LISA Z
                             LISA G
                             LISA F
                             LISA O
                             LIIGUTA PAREMALE 309
                             LIIGUTA PAREMALE 329
                             LIIGUTA VASAKULE -23
                             EEMALDA C
                             LIIGUTA PAREMALE -174
                             LIIGUTA VASAKULE -17
                             LIIGUTA VASAKULE 220
                             LIIGUTA PAREMALE -28
                             EEMALDA A
                             LISA J
                             LISA P
                             LISA W
                             LIIGUTA PAREMALE 35
                             LISA F
                             LIIGUTA PAREMALE -244
                             EEMALDA X
                             EEMALDA H
                             LISA Q
                             EEMALDA H
                             LISA E
                             LIIGUTA VASAKULE -176
                             EEMALDA G
                             LISA T
                             LISA O
                             LIIGUTA VASAKULE -414
                             EEMALDA X
                             LISA P
                             EEMALDA Y
                             EEMALDA Q
                             EEMALDA Z
                             LISA C
                             EEMALDA V
                             LISA K
                             LIIGUTA PAREMALE 334
                             EEMALDA P
                             LISA G
                             LISA F
                             LISA L
                             LIIGUTA VASAKULE 254
                             LISA E
                             LISA N
                             LIIGUTA VASAKULE -133
                             LIIGUTA VASAKULE 171
                             EEMALDA J
                             EEMALDA K
                             LISA Y
                             EEMALDA B
                             LIIGUTA VASAKULE 88
                             EEMALDA M
                             EEMALDA Z
                             EEMALDA I
                             LISA R
                             EEMALDA B
                             LISA W
                             LISA K
                             LIIGUTA PAREMALE -35
                             EEMALDA J
                             EEMALDA O
                             LISA W
                             EEMALDA E
                             LISA E
                             LISA P
                             LIIGUTA VASAKULE 63
                             LIIGUTA PAREMALE 447
                             EEMALDA O
                             EEMALDA O
                             EEMALDA F
                             EEMALDA Q
                             EEMALDA X
                             EEMALDA R
                             LISA J
                             EEMALDA W
                             LIIGUTA VASAKULE 484
                             LIIGUTA VASAKULE -18
                             LIIGUTA VASAKULE 219
                             LISA Y
                             EEMALDA I
                             LIIGUTA VASAKULE 174
                             LIIGUTA PAREMALE -326
                             LISA J
                             EEMALDA R
                             LIIGUTA VASAKULE -383
                             LIIGUTA VASAKULE -171
                             EEMALDA S
                             LIIGUTA PAREMALE 444
                             LIIGUTA PAREMALE -357
                             LISA V
                             EEMALDA Z
                             LISA G
                             LIIGUTA VASAKULE -204
                             LISA U
                             EEMALDA I
                             EEMALDA O
                             LIIGUTA PAREMALE 72
                             LISA M
                             EEMALDA R
                             LIIGUTA PAREMALE 163
                             LIIGUTA VASAKULE 41
                             LISA S
                             EEMALDA K
                             LISA S
                             LISA U
                             LIIGUTA PAREMALE 62
                             LISA O
                             EEMALDA K
                             LISA I
                             LISA Y
                             EEMALDA V
                             EEMALDA T
                             LISA Q
                             LIIGUTA PAREMALE -409
                             LIIGUTA VASAKULE -65
                             LIIGUTA VASAKULE 89
                             LIIGUTA PAREMALE -4
                             LISA A
                             LISA I
                             EEMALDA C
                             LIIGUTA PAREMALE 301
                             EEMALDA T
                             LIIGUTA VASAKULE 218
                             EEMALDA E
                             LIIGUTA PAREMALE -456
                             LISA B
                             EEMALDA M
                             LIIGUTA PAREMALE -95
                             LISA V
                             LIIGUTA PAREMALE -139
                             LIIGUTA VASAKULE 437
                             LIIGUTA VASAKULE 88
                             EEMALDA H
                             EEMALDA V
                             EEMALDA S
                             EEMALDA Y
                             LISA Q
                             LISA C
                             EEMALDA L
                             LISA K
                             EEMALDA Q
                             EEMALDA R
                             EEMALDA D
                             LISA C
                             LISA M
                             EEMALDA U
                             EEMALDA N
                             EEMALDA F
                             LIIGUTA VASAKULE -207
                             LISA L
                             LIIGUTA VASAKULE -241
                             LISA F
                             LIIGUTA VASAKULE -461
                             EEMALDA H
                             LISA J
                             LIIGUTA PAREMALE 260
                             LISA K
                             LISA X
                             LISA S
                             LISA E
                             LIIGUTA VASAKULE -442
                             LISA Y
                             LISA V
                             EEMALDA O
                             EEMALDA N
                             LISA F
                             LISA E
                             LIIGUTA VASAKULE 309
                             LISA T
                             EEMALDA E
                             LIIGUTA VASAKULE 288
                             LIIGUTA PAREMALE -358
                             EEMALDA T
                             EEMALDA V
                             LISA X
                             EEMALDA V
                             LISA Q
                             LISA V
                             EEMALDA J
                             LISA T
                             LISA U
                             LIIGUTA VASAKULE 260
                             EEMALDA K
                             EEMALDA Q
                             LISA W
                             LISA Z
                             LISA J
                             EEMALDA W
                             LISA D
                             LISA V
                             EEMALDA S
                             LIIGUTA VASAKULE -106
                             LIIGUTA VASAKULE -414
                             EEMALDA G
                             EEMALDA G
                             LISA B
                             LISA U
                             LISA C
                             LIIGUTA PAREMALE -466
                             LIIGUTA VASAKULE -170
                             LIIGUTA PAREMALE -136
                             LIIGUTA PAREMALE 214
                             LISA Z
                             EEMALDA M
                             LIIGUTA VASAKULE 176
                             LIIGUTA VASAKULE -232
                             LIIGUTA PAREMALE 224
                             LIIGUTA VASAKULE -24
                             LIIGUTA PAREMALE -143
                             EEMALDA F
                             EEMALDA R
                             EEMALDA M
                             LISA Z
                             LIIGUTA PAREMALE -409
                             LISA S
                             LIIGUTA PAREMALE -384
                             EEMALDA B
                             LISA S
                             EEMALDA R
                             EEMALDA U
                             LISA D
                             LIIGUTA PAREMALE -18
                             LISA I
                             EEMALDA P
                             LISA G
                             LIIGUTA VASAKULE 378
                             LISA C
                             LIIGUTA VASAKULE 294
                             LISA C
                             LISA A
                             EEMALDA C
                             LISA S
                             LISA U
                             EEMALDA Y
                             LIIGUTA PAREMALE 54
                             EEMALDA T
                             EEMALDA L
                             LIIGUTA VASAKULE 148
                             EEMALDA N
                             LIIGUTA PAREMALE -446
                             LISA F
                             LIIGUTA VASAKULE 281
                             LISA J
                             LISA H
                             EEMALDA Z
                             LIIGUTA PAREMALE -172
                             LIIGUTA PAREMALE -49
                             EEMALDA M
                             EEMALDA W
                             LIIGUTA VASAKULE 475
                             LIIGUTA VASAKULE 399
                             LISA W
                             EEMALDA E
                             LISA E
                             EEMALDA F
                             LIIGUTA PAREMALE 205
                             EEMALDA G
                             EEMALDA G
                             LISA N
                             EEMALDA E
                             LISA B
                             LIIGUTA VASAKULE 455
                             LIIGUTA VASAKULE 242
                             LIIGUTA PAREMALE -153
                             EEMALDA D
                             EEMALDA X
                             LISA A
                             EEMALDA T
                             LISA A
                             LISA E
                             LIIGUTA PAREMALE -376
                             LISA S
                             LIIGUTA VASAKULE 354
                             LISA N
                             LISA S
                             LIIGUTA PAREMALE -422
                             LISA J
                             LISA M
                             EEMALDA E
                             EEMALDA X
                             LIIGUTA VASAKULE 372
                             LIIGUTA PAREMALE -285
                             LIIGUTA PAREMALE -275
                             LIIGUTA VASAKULE -399
                             LISA C
                             LISA Z
                             LIIGUTA VASAKULE -181
                             LISA X
                             LIIGUTA VASAKULE 134
                             LISA J
                             EEMALDA P
                             EEMALDA J
                             LISA U
                             LISA U
                             LISA B
                             LIIGUTA VASAKULE -85
                             EEMALDA G
                             EEMALDA S
                             LISA J
                             LISA L
                             LIIGUTA PAREMALE -270
                             LISA H
                             EEMALDA F
                             EEMALDA H
                             LIIGUTA PAREMALE 260
                             LISA U
                             EEMALDA U
                             LIIGUTA VASAKULE 70
                             LISA Q
                             EEMALDA C
                             LIIGUTA PAREMALE 369
                             LIIGUTA PAREMALE -321
                             LISA L
                             LISA Y
                             LISA F
                             EEMALDA O
                             EEMALDA Y
                             LISA L
                             LIIGUTA VASAKULE -83
                             EEMALDA V
                             LIIGUTA PAREMALE -61
                             LIIGUTA PAREMALE -197
                             EEMALDA T
                             EEMALDA X
                             EEMALDA L
                             LISA M
                             LIIGUTA VASAKULE -445
                             EEMALDA M
                             LISA S
                             LIIGUTA VASAKULE 63
                             LIIGUTA VASAKULE 344
                             LISA S
                             LISA V
                             EEMALDA J
                             EEMALDA H
                             LISA T
                             LIIGUTA PAREMALE -308
                             LIIGUTA VASAKULE -338
                             LIIGUTA VASAKULE -353
                             LIIGUTA PAREMALE 176
                             LIIGUTA VASAKULE 226
                             LISA Y
                             LISA Q
                             LISA T
                             LISA G
                             LISA E
                             LISA M
                             LIIGUTA VASAKULE 282
                             LISA M
                             LIIGUTA PAREMALE 416
                             LISA V
                             EEMALDA T
                             EEMALDA L
                             LISA R
                             LISA Z
                             LISA P
                             LIIGUTA VASAKULE 322
                             LISA A
                             EEMALDA A
                             LIIGUTA VASAKULE 294
                             LISA K
                             LISA K
                             LISA E
                             LISA L
                             LISA E
                             LIIGUTA PAREMALE -172
                             LIIGUTA PAREMALE -302
                             LIIGUTA PAREMALE -433
                             LIIGUTA VASAKULE 253
                             EEMALDA A
                             LISA N
                             EEMALDA Q
                             LISA Z
                             LISA H
                             LIIGUTA VASAKULE -281
                             LIIGUTA PAREMALE 132
                             LIIGUTA VASAKULE 367
                             EEMALDA Y
                             LIIGUTA PAREMALE -185
                             EEMALDA B
                             EEMALDA U
                             LIIGUTA VASAKULE 9
                             LIIGUTA PAREMALE -400
                             LISA R
                             EEMALDA E
                             LIIGUTA VASAKULE 129
                             EEMALDA E
                             LISA J
                             LIIGUTA VASAKULE 299
                             EEMALDA J
                             EEMALDA C
                             LISA G
                             EEMALDA S
                             LIIGUTA VASAKULE -270
                             LIIGUTA VASAKULE 233
                             LISA R
                             LIIGUTA VASAKULE -116
                             EEMALDA N
                             LIIGUTA VASAKULE -490
                             LISA B
                             LIIGUTA PAREMALE -296
                             LISA O
                             EEMALDA Y
                             LISA R
                             LISA Y
                             LISA E
                             LISA V
                             EEMALDA W
                             EEMALDA A
                             LIIGUTA PAREMALE 354
                             LIIGUTA PAREMALE -195
                             LIIGUTA VASAKULE -206
                             LIIGUTA PAREMALE -342
                             LISA R
                             LIIGUTA VASAKULE 219
                             LISA W
                             EEMALDA D
                             EEMALDA E
                             LISA L
                             LIIGUTA VASAKULE 457
                             EEMALDA T
                             LIIGUTA VASAKULE 101
                             EEMALDA R
                             EEMALDA Q
                             EEMALDA O
                             LIIGUTA VASAKULE 487
                             LIIGUTA VASAKULE 251
                             LISA N
                             LIIGUTA PAREMALE 255
                             EEMALDA K
                             EEMALDA B
                             LISA U
                             LISA P
                             LISA F
                             EEMALDA P
                             LIIGUTA PAREMALE 223
                             LIIGUTA VASAKULE -449
                             LISA I
                             LISA V
                             LISA C
                             EEMALDA D
                             LIIGUTA VASAKULE -213
                             EEMALDA F
                             LIIGUTA VASAKULE -373
                             LIIGUTA VASAKULE -464
                             LISA A
                             EEMALDA T
                             LISA L
                             LIIGUTA VASAKULE 156
                             LIIGUTA VASAKULE -375
                             LIIGUTA VASAKULE -408
                             LISA N
                             LISA I
                             LIIGUTA VASAKULE -347
                             LIIGUTA PAREMALE -78
                             LISA W
                             LIIGUTA PAREMALE -362
                             LIIGUTA VASAKULE 376
                             LISA K
                             LISA Z
                             LIIGUTA VASAKULE 251
                             LISA Z
                             LISA B
                             EEMALDA C
                             EEMALDA W
                             LIIGUTA VASAKULE 498
                             EEMALDA R
                             LISA G
                             EEMALDA T
                             LISA Z
                             LIIGUTA VASAKULE 128
                             EEMALDA T
                             LIIGUTA VASAKULE 366
                             LISA K
                             LISA N
                             LIIGUTA VASAKULE -233
                             LISA L
                             LIIGUTA VASAKULE -245
                             LIIGUTA PAREMALE 383
                             LIIGUTA PAREMALE -318
                             LIIGUTA PAREMALE -255
                             LIIGUTA PAREMALE -415
                             EEMALDA P
                             LISA A
                             EEMALDA P
                             LIIGUTA PAREMALE 301
                             LIIGUTA PAREMALE 93
                             EEMALDA N
                             LISA Z
                             LISA C
                             EEMALDA V
                             LISA Z
                             LISA S
                             EEMALDA H
                             LIIGUTA VASAKULE 145
                             LIIGUTA VASAKULE -210
                             LIIGUTA PAREMALE -331
                             LISA O
                             LIIGUTA PAREMALE 196
                             LIIGUTA VASAKULE 409
                             LISA P
                             LISA G
                             LISA D
                             EEMALDA M
                             LISA O
                             LIIGUTA VASAKULE -63
                             LIIGUTA PAREMALE 248
                             LISA B
                             LIIGUTA PAREMALE 55
                             EEMALDA V
                             LIIGUTA VASAKULE 136
                             LIIGUTA VASAKULE 258
                             EEMALDA M
                             EEMALDA A
                             LIIGUTA PAREMALE 178
                             EEMALDA I
                             EEMALDA D
                             LIIGUTA VASAKULE 137
                             LIIGUTA PAREMALE -53
                             LISA E
                             LIIGUTA PAREMALE -43
                             EEMALDA B
                             LISA G
                             EEMALDA E
                             LIIGUTA VASAKULE 478
                             EEMALDA P
                             LIIGUTA PAREMALE -201
                             LISA B
                             EEMALDA F
                             LIIGUTA VASAKULE -432
                             LIIGUTA VASAKULE 394
                             LISA F
                             LIIGUTA PAREMALE 405
                             EEMALDA K
                             LISA F
                             LISA M
                             EEMALDA L
                             LIIGUTA PAREMALE -329
                             EEMALDA X
                             LISA K
                             LISA B
                             LISA E
                             LIIGUTA VASAKULE 87
                             EEMALDA Z
                             EEMALDA G
                             LISA W
                             LIIGUTA PAREMALE -311
                             LISA O
                             LIIGUTA VASAKULE 51
                             EEMALDA W
                             LIIGUTA VASAKULE 397
                             LISA G
                             LIIGUTA VASAKULE 23
                             LIIGUTA PAREMALE -52
                             EEMALDA Z
                             LIIGUTA VASAKULE 38
                             LISA U
                             LIIGUTA VASAKULE -108
                             EEMALDA A
                             LIIGUTA VASAKULE -153
                             EEMALDA Y
                             LIIGUTA PAREMALE -259
                             LISA L
                             LIIGUTA PAREMALE -79
                             EEMALDA Y
                             LISA C
                             EEMALDA B
                             EEMALDA V
                             LIIGUTA VASAKULE -227
                             LIIGUTA VASAKULE -471
                             LIIGUTA VASAKULE 7
                             LISA Y
                             EEMALDA Y
                             EEMALDA V
                             LIIGUTA VASAKULE -337
                             LISA Z
                             LISA F
                             LISA B
                             LISA G
                             LIIGUTA VASAKULE -217
                             LISA J
                             EEMALDA H
                             LISA X
                             LISA R
                             LISA F
                             LISA G
                             LIIGUTA VASAKULE 303
                             EEMALDA J
                             EEMALDA F
                             EEMALDA I
                             EEMALDA Y
                             LIIGUTA PAREMALE -273
                             EEMALDA E
                             LIIGUTA VASAKULE 125
                             EEMALDA L
                             LIIGUTA PAREMALE -263
                             LISA L
                             EEMALDA Z
                             LISA W
                             EEMALDA U
                             LISA O
                             LIIGUTA VASAKULE 10
                             LIIGUTA VASAKULE -391
                             LIIGUTA PAREMALE 25
                             LISA Z
                             LIIGUTA PAREMALE -328
                             LIIGUTA VASAKULE -247
                             EEMALDA H
                             EEMALDA H
                             LIIGUTA VASAKULE 229
                             LIIGUTA PAREMALE 253
                             LIIGUTA VASAKULE 366
                             EEMALDA N
                             LISA W
                             LISA T
                             LIIGUTA VASAKULE -312
                             LISA Q
                             EEMALDA O
                             LIIGUTA VASAKULE -273
                             LISA R
                             LISA Z
                             LIIGUTA VASAKULE 435
                             LIIGUTA PAREMALE -182
                             LIIGUTA PAREMALE 393
                             LIIGUTA VASAKULE -237
                             LISA D
                             LIIGUTA VASAKULE -292
                             LIIGUTA PAREMALE -240
                             LISA L
                             LIIGUTA VASAKULE 492
                             EEMALDA W
                             EEMALDA P
                             LISA J
                             LISA Q
                             LISA D
                             LISA R
                             LISA Y
                             LISA B
                             EEMALDA Z
                             LIIGUTA PAREMALE 385
                             LISA L
                             EEMALDA M
                             EEMALDA K
                             LISA A
                             LISA X
                             LIIGUTA VASAKULE -427
                             EEMALDA G
                             LIIGUTA VASAKULE 138
                             EEMALDA R
                             LIIGUTA PAREMALE 459
                             LIIGUTA VASAKULE -231
                             LIIGUTA VASAKULE -241
                             EEMALDA H
                             EEMALDA U
                             LISA F
                             LISA Z
                             EEMALDA W
                             EEMALDA R
                             LIIGUTA PAREMALE -439
                             LIIGUTA PAREMALE 324
                             LISA Q
                             LIIGUTA VASAKULE 128
                             LISA B
                             LISA Z
                             EEMALDA L
                             LISA Y
                             EEMALDA E
                             LISA N
                             LIIGUTA PAREMALE -424
                             LIIGUTA PAREMALE -305
                             LIIGUTA PAREMALE 195
                             LIIGUTA VASAKULE 240
                             LISA O
                             EEMALDA J
                             LISA G
                             EEMALDA O
                             LISA J
                             LISA U
                             LISA K
                             EEMALDA M
                             LISA E
                             LISA J
                             EEMALDA D
                             EEMALDA F
                             LIIGUTA VASAKULE -499
                             EEMALDA V
                             LIIGUTA VASAKULE -335
                             EEMALDA C
                             LIIGUTA PAREMALE -266
                             EEMALDA W
                             LISA Z
                             EEMALDA J
                             LISA C
                             LISA G
                             LIIGUTA PAREMALE -455
                             EEMALDA U
                             LIIGUTA PAREMALE -54
                             LIIGUTA VASAKULE -28
                             LIIGUTA VASAKULE 371
                             LIIGUTA PAREMALE -257
                             LIIGUTA VASAKULE 237
                             LIIGUTA PAREMALE -58
                             LISA L
                             EEMALDA M
                             EEMALDA I
                             EEMALDA L
                             EEMALDA O
                             LIIGUTA VASAKULE -132
                             LISA H
                             LIIGUTA VASAKULE -476
                             LISA J
                             EEMALDA P
                             EEMALDA E
                             LISA S
                             LIIGUTA VASAKULE -5
                             LISA G
                             LISA Q
                             LISA C
                             EEMALDA L
                             LISA Y
                             LISA U
                             LIIGUTA PAREMALE 418
                             EEMALDA P
                             EEMALDA D
                             EEMALDA I
                             EEMALDA E
                             LIIGUTA VASAKULE 406
                             LISA E
                             EEMALDA M
                             LIIGUTA VASAKULE -434
                             EEMALDA P
                             EEMALDA J
                             LIIGUTA PAREMALE -109
                             LIIGUTA VASAKULE -287
                             LISA K
                             LIIGUTA VASAKULE 117
                             LIIGUTA VASAKULE 387
                             LIIGUTA PAREMALE -49
                             EEMALDA I
                             LISA U
                             EEMALDA C
                             EEMALDA U
                             LIIGUTA VASAKULE 400
                             EEMALDA G
                             EEMALDA S
                             EEMALDA T
                             EEMALDA A
                             LIIGUTA PAREMALE -81
                             EEMALDA P
                             LIIGUTA PAREMALE -114
                             LISA X
                             EEMALDA G
                             LISA X
                             LIIGUTA PAREMALE -462
                             LISA P
                             EEMALDA J
                             LIIGUTA PAREMALE -32
                             EEMALDA A
                             LISA D
                             LIIGUTA VASAKULE -303
                             LISA T
                             LISA F
                             LISA Y
                             LIIGUTA VASAKULE -179
                             LISA Q
                             LISA W
                             EEMALDA P
                             LIIGUTA VASAKULE 178
                             EEMALDA T
                             LIIGUTA VASAKULE 202
                             EEMALDA J
                             LIIGUTA VASAKULE 50
                             LISA F
                             LISA Y
                             LISA Z
                             LISA F
                             EEMALDA A
                             EEMALDA G
                             LISA P
                             LISA V
                             EEMALDA V
                             EEMALDA D
                             EEMALDA Q
                             LIIGUTA PAREMALE -181
                             LIIGUTA PAREMALE -364
                             LISA L
                             LISA Z
                             LIIGUTA PAREMALE 213
                             LISA M
                             EEMALDA N
                             LISA V
                             LISA J
                             EEMALDA S
                             LIIGUTA VASAKULE 121
                             LISA J
                             EEMALDA K
                             LISA T
                             LISA R
                             LIIGUTA PAREMALE 74
                             EEMALDA N
                             EEMALDA U
                             LISA O
                             LIIGUTA VASAKULE 417
                             EEMALDA V
                             LISA S
                             LIIGUTA PAREMALE 368
                             EEMALDA H
                             LISA T
                             EEMALDA Q
                             LISA I
                             LISA K
                             EEMALDA K
                             LISA O
                             LISA G
                             LISA H
                             LISA Y
                             LISA R
                             EEMALDA P
                             LISA B
                             LIIGUTA VASAKULE 72
                             EEMALDA F
                             LISA H
                             EEMALDA Y
                             LISA U
                             LISA B
                             LISA R
                             EEMALDA I
                             LISA B
                             EEMALDA A
                             LISA W
                             LIIGUTA PAREMALE -383
                             LISA Z
                             LIIGUTA PAREMALE -211
                             LIIGUTA VASAKULE -280
                             EEMALDA R
                             LISA Y
                             LISA H
                             LISA N
                             LIIGUTA VASAKULE -57
                             LIIGUTA PAREMALE -332
                             LIIGUTA PAREMALE 385
                             EEMALDA A
                             LIIGUTA VASAKULE -75
                             LISA Q
                             LIIGUTA VASAKULE -112
                             LISA P
                             LISA U
                             EEMALDA L
                             LIIGUTA VASAKULE 291
                             LISA N
                             LISA Z
                             EEMALDA O
                             LIIGUTA PAREMALE 77
                             EEMALDA I
                             LISA S
                             LISA G
                             LISA J
                             LISA W
                             LIIGUTA VASAKULE -65
                             LIIGUTA PAREMALE 261
                             LISA V
                             EEMALDA P
                             EEMALDA E
                             EEMALDA E
                             EEMALDA U
                             LIIGUTA PAREMALE -97
                             EEMALDA H
                             EEMALDA X
                             LISA V
                             LISA D
                             LISA H
                             LIIGUTA VASAKULE -443
                             EEMALDA V
                             LIIGUTA PAREMALE -394
                             LIIGUTA VASAKULE -103
                             EEMALDA Y
                             LISA G
                             EEMALDA D
                             """;
        const string sample = """
                              ABBA
                              EEMALDA B
                              LISA A
                              LISA B
                              LIIGUTA PAREMALE 2
                              LISA C
                              LIIGUTA PAREMALE -3
                              """;

        var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        var initialString = lines[0];
        foreach (var line in lines.Skip(1))
        {
            var index = -1;
            if ((index = line.IndexOf("LISA ", StringComparison.Ordinal)) >= 0)
            {
                initialString += line[index + "LISA ".Length];
            }
            else if ((index = line.IndexOf("EEMALDA ", StringComparison.Ordinal)) >= 0)
            {
                var character = line[index + "EEMALDA ".Length];
                initialString = initialString.Replace(character.ToString(), string.Empty);
            }
            else if ((index = line.IndexOf("LIIGUTA PAREMALE ", StringComparison.Ordinal)) >= 0)
            {
                var offset = int.Parse(line[(index + "LIIGUTA PAREMALE ".Length)..]) % initialString.Length;
                // ABCDEF, 2 => EFABCD
                if (offset < 0)
                {
                    offset = Math.Abs(offset);
                    initialString = initialString[offset..] + initialString[..offset];
                }
                else
                {
                    initialString = initialString[^offset..] + initialString[..^offset];
                }
            }
            else if ((index = line.IndexOf("LIIGUTA VASAKULE ", StringComparison.Ordinal)) >= 0)
            {
                var offset = int.Parse(line[(index + "LIIGUTA VASAKULE ".Length)..]) % initialString.Length;
                // ABCDEF, 2 => CDEFAB
                if (offset < 0)
                {
                    offset = Math.Abs(offset);
                    initialString = initialString[^offset..] + initialString[..^offset];
                }
                else
                {
                    initialString = initialString[offset..] + initialString[..offset];
                }
            }
        }

        Console.WriteLine(initialString);
    }
}
