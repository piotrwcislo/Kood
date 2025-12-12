using System;

namespace Day08;

public static class Program
{
    public static void Main()
    {
        const string input = """
                             z*RiLD*z*SRU*qm**cu***O***v***CB**E**g**a*xf*Nh**r*v*H**Gv*G**a**XQZ*ah*P***Nk****c*****Fg*wf**Rks*y
                             GLVY***xOA*vd*F**BA***MNH****qh*NVH*EWzx**w**OXE*p**VD*M****aRaO*c***O***f***oS****Y*T*up**A*W***q*Z
                             *Uk*kR*cZ***s***j**GIJ*ZcP***D*jSSsJJW**a*bs******L**x*c********vz*D**BzdY*Uv******vN**HA***N*K*K**y
                             ***f***j*R*c*****U***V*x**SRtu***VTVy*EjJ*tj****v*Ky*SMv*M*g*Z*****Rioqrqvi**Ty*u*p**QBVi*npS*****C*
                             *JY*F*k**n*t**W*i*i**Ft*f*H****f***Y*Ow*c*N*E*K*UQ*cNz**a*xn*vL***rF**Z*X*Y*j*t*n****rvm*E*l*oU*****
                             *pU*H***m**i*D***CR****JL*M*amw*Z*B*K****ZMg*Xhm**XrX*ZMeEx****Fe*y**s*y**hdACE****WEH***LKR**B*a*w*
                             **Wa**bLYybBEw**FGY**wO*Z**C****aFw*X*oIA**vTgW*r*k*ejQ**ngQTu***o*L****CguyT***R*pYF*zw*PbvZ*lbRT*x
                             Z**B*EN*l*O*P**cQ*Q***Z*m*dep***e****P*QjAIW**P*MrGJ*yTk***s**C**pq*****Nx*pX*Co***U***vf*o**vc*n*jm
                             *****Zz*E*xQVZ*M*VRW***u*D**U**A*V*B***YnLXR***cs*O***q*VhsQ****k*zOJ**G*O*K*mc***Pm**r**Y*mu*******
                             f*L*z*****m***d*diLp*A******XQ***mOG**A*Rde**q****i*AL****YijQ**wglAq**XX****VupLOXX**KZN*tjy*GM*Hk*
                             Hl****W*aTE*f*g**L***Pv**F*epeJ*****z**L**fh*vR*ekF*EU**Fo***H****Gk*k*RT*******Rh***E**G*z*flG**r*r
                             *jZ**rUw****e*ir**TwSX**vM***v*****r**U*a*W***H*rz**nDioA***I**k*D****Q*s**WGe**s*Q*BZ*f***Vu*G**O**
                             **ny*****E*Xgo**K****a**Z*VMD*K*w*HJx****a**qbvV*BURQ*****q*Yw**X***JF****TI****imM*THcLYU*g***K*lp*
                             Gt*****rCk**vq****b*s**wGsxCguN**p***h*In*o*Js*Ry*H***QOF**u***w*******ze*f*o*****g**n***Nr*Nh******
                             *Qz****B***w***Q**j**f*G******cs*CwQM*hwY**BJ***c***iC*I*xSg*c**MUV*BF***aV**ub**n****Van*g**b**u**K
                             **Lhb***V*D**S*Hd**W***g****vl**VJDE**C****EDcG*gE*Q*DMw*d*Fw*K*eyP*EGml**I*Mf*J**Fc*tju*T*****d**c*
                             g***mFPDI**zso****raX*wW***b*y****g**itfPRIZ**X****dxoO*vlXI*m*Dvjuby*PWn***NJ**bK*m*sq*k*****v*ja*v
                             D*L*r*o**y*Si****U*ys*S**NP*F**q**I*xiF*CX***DAAvs**I*b**p**yW***f**W*SWa**x*m**On****GiFo**F****bV*
                             N*W*IojPmT**L*ln*Oo*Z**NiUu**X*HV*****Shc**ZJ***AJ*****WL**n**A**HR***F*aW*s*P*Wa***Zc***jL*EQe*G*a*
                             ***k*g*QO******n*dK*****d*****uJ*eh*s**X*S*il*F**E**R**Y*S****aJh*H*UD***rq*F*j*****E*CDdzEDj**PlJ**
                             R*SDM*SE*p*rP**qedMQn*hfyCqw**y**qa****k****x**S**Z*m**Nn***D*B*v**Qe*****Y**mo**C******p*****sn*u**
                             c***C*T******j***w*****g**a**NPSE*D**WJrl****H**u*HvmDE*******q***pXetsN****Vx**ny*M**rIx*K****f*j**
                             *KyM*v**QlwRAJ***c**Ye*dan**JnrENzfYaG***b*w*Uwt****wmcl*R**RLGCP*K**u****u**H***r*Wfq****e*cg**B**r
                             *TZAxz*c*pi**uFC******RD**oL**MW*pMxd***g*hv***iCX*m****ci*RbW*h*ebj*rK***D*H*m**Ji*FN*oI*Ap*Z****eE
                             T*M*Pp*TE****oZ*****Aq**a******M*U****GV*A*jg**v*sLM*eG*oq**a**H*l*fnX*g*n*i*vA****Mp***gSF**cJ**q*P
                             *fTK**bI*H*BCviW*yAU*n*Pn*g*Xr*Sm*YU**JN*****Cnl*****V**B*ym*b**fam***Y**v*************HVe**yuAt****
                             w***h***Uwad****L**Teh****by*jn**bW*Xyiy*RE******A**A**s**F*t**YTTY***fspdc**DA**Q*FI***pb****mq*JVG
                             *vVkh*****d*****QW***e*y*pv***f*X***UDJ*S*C*Z**Hdu**K**s***l***Q*IZ*lWd*VN****Pd*e**U*D***K**u*****B
                             f****hGm***J***f*E****PWWbu*i***A*UbU***dL***Fq**MhY**xZVGI*****r**N***vazt*j*M*w*XcAM*X*T**UdWf*hAR
                             ***v*oQ**qxi****Xn*v*iB*d*OU**g*P*BqbxD*h*Z**ch**G*****z***G*UvUVv**i*oxAB***MSu***J****pVF**T**o***
                             k*alheJ*qN*G*j**a*eT**x***V*****HyHb*cUf**Oc**NuSS***K*m**MJpF*VM**yrsA*aw***oynrA***hzB*hkEc*S*b*IJ
                             *tly**E**NU*y**BKUf*ny*xQ******aw**x*POS*vk*D*****tY*s***an*Px*Vt******hz*ZTxBo**Ld*Cdm*G*oC**V*****
                             pQx***GtY*IKQ*yr****Z*A*****d*CW*Kqj***O****wUw**t**Vc*PY*X*ril*m***B******oD***vTqg**ZHxW**F*z*X*V*
                             AafrN**N*bPUe*XbtN*****zT*zi*x**R***lI*V*z****QiU***tI*zpl***A**P***QkKlO**QH*Eti****Tj*h*F*qde***sv
                             q**N***MU*t*S*IhWVyY*UJ***h**e****U*c*V*Kf*Ans*ds**oa*S*jCo*l***b****w*****n*W*BV*n*VK*****u***s***N
                             *VS****g*FCm*Con**e*I**I**M**J*pGq*L*j*********zzx**AV*L****js****D*q*F*X*****Q*q**h**wRDb*****KQ*tL
                             xS**euZ*f**RE*HsJ***v*K**vT*BoC****DC*zZ*s*s*kl*E*T*xafJ*g**Quou****Xu*S**Cq*cyAGRw***L*w*el*k*mc*x*
                             f*taugq*LGLc**Lq**O***J**g***E**W*h**B**ci*Ofc*j*vvEc*uX**Np******qU*r********dS*Wh******KU*R**RWZ*J
                             nvecgtbP****nbrv*ja*D***c***mc*TuYHTBOD*Y***wdV*nyr***k*****K*pK***of*k**B*i*m*mHZA****Dt***GG*Q***t
                             *uKk*Xp***lVK*rvV**o*Q*c**mLWG*Y**i*****RzOz**oT***QyB*dnb*C**n**d**J*dRtlW**C*UN*dRY*Vr*i**n*i*RG*K
                             ***Fs*O***ndnk**H**Tc***W***v*o**xPm*xLAc**v*UWGpByg**I**rnt*C*qC****f*h**tCWp*****Z**D****FB*En*ocZ
                             *jPVLq***yZ*L*D*xG**Mrb**eQjTK***etINyn**YwVy**dO**os**DsU*dQ***owdr*p*krn***QSo**xt***id****Df*O*n*
                             Oz***cTl***I*iS**K*V**icqZO***F*R*RN*m*o**P***i*p*gE*Nm****XZJ*TaLq**xn*y*ESe**e**dvh*q**dYAVG***hJ*
                             *H**s*UPW***bcX***uHxvS*mxn**V*w*O*v*NZjb*zhd***pFHL*a**fV****kY*M**KDN*******MC**JU***Wq**P*g*G*s**
                             *V***TpGtXNZN**pOw*o**u*a***TpR*ZC*****h*e**KW****E*xi****x*y*k***c*vuL*mx**CL**YhxKIq**P*WE*D**b*Cr
                             *VSw*wCEHrhuwQvbKI*YO*****XCr**R*AdxVFC**E**A*Hw*K**Fh**l****S*XGV*z*****l*w*p**x*C**q**t*****L**I*r
                             r*lI***KN***c*I*M*UEo***M**f**G***D***Q**DJy*wBK*q******C****Y*M*LXL*gJUVn**wp**bX*ayW*jMYCI***P**Tu
                             nJtg**z*Bg*sWCbL**F****d*WCLy**MDmV*Ba***wVc**A****FRWluGNNi***F***x**T***Qhn***v*t**Y**coV*qS*C*eP*
                             RM**o***X*Z***j*D*ab**f****z*Y*W*d**F*i*O*J*d****t****aK*b************d*f*xsU*XeG*ae**r*f*YgKo*oXmPo
                             *a*fU*r****whZ*****jo***oBs****p**ZY****im**l***NdZtK*u*zq***pdJwx**T*m**eZY*******XN*L****IL*******
                             v***wn*Z*M*M*R*o**yT**p***kqlxykm****O*Y**w**MGv***V*A***qtYW*idB*******hmUfhHaoL**B*kD*L*v*x****tFz
                             ****evHI*D**W*h***w****hJ**t****Yn**c*vD*EA****PL*W*******LiTLKQwmxEtOY**tOaxrb*c*****XT*S*zkmq*****
                             yz**wxyMFuV**rm*QK******B*T*X*npimK***kY**Gh*V*WO*Q*****h*nM*f*OB*p*eTAj*Jms*Lce*U**cHgH*Pu*hV****F*
                             MAX*Yc*Zf**hY*Wm*CoSX***d*x*d*B**V*XFQX*Y*y*QfE**qL***e*W***O********YV**iU******hQQ**Yd*jhO**z***oi
                             q*UAgOx*****dd****v*w**u*F*jer*RU*PKW*O******r*SQ*XeR******jZ*******jr*X***e**b**wsV*h**I*WS*iJTK*A*
                             u*d***FRF*QL*y*zO*Nal**LDU*w*Olb**********fvjXBMU*FtO**u*Lu**IZ*i**v*Nkf****RLxiiHj**Fv***gBg**O*R*v
                             X*jw*WpJMxlp**M****Ahr*U*****y*FG**Q*SdJK*G*ZZ***e**r*W*o*Ru*I**Q**E**G****TG*****o*****oR**QB*pz***
                             Q*i****p*b***v***J****R*n**tR***Gw*D***RFUK**ydV*J***rJP****s***B**c*rj*g*h***EO**YyQ*S*p*a*d*Wepf*r
                             ********pfsg*aH*qek*E*NLU**YM*P**P**YYA***n*K*I*j*igSKk***C*t*UF***n*h*c**pc*yQh*Ma*l**A**hqdQ*xG**e
                             TODB*TS*OA**pTgT*GKXaz*Yj********yt*eB**z**Se*e*cHn***ynb*Z**t*****naUpn*a**Rr*J*d**i*nIfN*GFOuku***
                             g*****mw*****P***iC**l**a*uZ*ja*Nr**X*zL*eo*g*UaOl*bS***F*paaE*Hq*OQ**yC****OH**g*ma*X**mGhe*gn*X*oj
                             *IcfVnTQ**d*gfe******Ogm*Tp*efkjM***aV**y*Lhs*xm**R*c*F**w**Hz***p*H****F*k*cVF***vEs*e***k**YheTR*W
                             **V*Hm*u*yl*A*T**P*O*vxxpz**a*h*ZlX***r***l*****qtH*K**m***h***m**Ao**X****g*Gl*Q*Hyb*****X*f*****EN
                             lEY**l*D*wVc****i*J****Ld**nGk*PX**J*e*r*r*O*PJ**a*mUAw***U**No****ed**uA*eDea*******nqAh****uM*h***
                             **DQr*G*YDR*SzhJOY**FVD**jhiCMY**KT**B*z**gt********O*Q*GT***PXPjcS*Du***cd*tQ**y*F*****n*iI***x***k
                             h********l**y**i*S*k**j**sem**R*n**G***fLNL******f***dYcjH*B*vUqauDE*r*t*V*p*tk*R*******snR*Z******Q
                             ou***Wt**cdb*tdYh**pC**Vv**nc**A*x*****vH*GIZCn*K*isc****LI**w*B******GL**WaJ****v*GG**xz*Z*Wc****u*
                             ***i*PtV***Ff***VD***U**n**cINenm*E****M***jp*z**N*JVOf*VH*U**fLDpO***C**A***F*XE*****Dd*Ys****B**h*
                             *q**N*S*qWe**K**C*xI****bp**PZ*t*l*ywdR*vc**R*Ob***kNf***wgPnueLR*G*jF**Nx*IaxTX*U****KrbEUM**HAiY*D
                             *Ua*wy*tYO**P*NqA*AMC*******mI*hCwxT**I*h*CL***tANU*j*u*fQ*B*N****dt***C**o**EJz***j*O*Jjohw*t*g*cjP
                             GB**A**N*u**EP*D*s*U**r**o**lc*L*WOCs*w*A***K***j*Y*N*nmH*G**L*MAEf*R***ZK**iA**nP*Ai**R*A*T***duJ**
                             **s*W**T**GXFXV*A***ATQ*aNGm****xb**NI*q***hGZRK*AByQ*hlZsAtwrsD**XI*BPXTU*vd**e*u***O**x*l*j*K**kp*
                             F**ptlqp*****xZ****Lu*Lki**LOt*C*******yQ**RT**AtU*u*vjD*O*z*u****h*I****pq*sK*D*cAdA**D**NbD**to*xd
                             *h****IR******DD*mgeiJ*R******L**Fu***zQO***yAJ***KzSd*AZ*EG*MDu*auIgM****F*ZBRq**Je*******Y*t**jGy*
                             *yv***yE**s********Ux*OKw*PPNU****Xm***F*knLk*S*XA**E*****w**a*A*U*jTol*L*R*z*KLmWc**b*DLbO*u*****E*
                             qM**v*g*T**G*e*yP*****u*IHM*M*wqJ****k**K**h**cS**UPL**K*****Pt*x**JUKQ*i*******ITyi**t**L****k***lS
                             *dq*Ph*******S*f*****jX*Y*jgJ*Yf*e****l**D*g*FX**WE*S*Mi***DT*M*****l*eq*uAMf*EkiR*GB*I******VN*mjtg
                             *BRx*****YA*N**XV*kNB*tN***Q**A**LZMToO*G***R*fe*HD***a**vUtfh***Rte**D*q*v*qX**y***yyb*om*hfeFz***N
                             *VsC*EX*EZ*u**KXpOc***cT******S*l*L*d***Z*a*T*Y*Z*E*D*Gd*R*aMw*uT*D**FQ***Np***D**PxiICQ*Bfn*I*b***k
                             Avb***pa**F***OX*LJ**s*K***fY*ozbsO*hASpg*U**eZOHoj***k*Zz*t****iaND**JmRVzz**C****h*QW*A***f*BIZ***
                             *qjq*u*hvd*owxp**i**oNI*SkRspvB******Os*BuQ***Mz**k**Rh****mn*m*I*W*B*QM****O*q**BGLk*****K**qy**P*p
                             *DYHR*Fq******csqj*z*Sgz*g**jS*UNJ****St***b*DI*****E*Orp*kNIRW*V***jcU**z*Uk***V*N**oo*i**Qx******i
                             *Qj*E*F*T*CsMh**sn***Egt*IQ*S**q*n*ted*lz*R***h***Ey**XH*ZU***B****XZ***a**A*U*gy*uUn**e*Jyo***b*F*U
                             *vJz***p*GIG*L***T**U**l**rA**DD*C****TAI****Io*tBlk*z*cDs*J**Q*OAdD*Z****x*EhC*imXjVw******h******g
                             U***gQjG******e*j*rV******VIh***lRE*UBXt*ge**ZaKZ********j*w***wgJ*y*j**be*d*****bFG*x**lG****XNJp**
                             n*ikLXr**IB**J*DnSOc*W**Sp***I****J*j*upN*n**c******R***p**oGUxMIx*ar*jR*y**du****X*X**nA****hOW*y**
                             ****ux*Z*ZL**V*DbLc**egzLCk****JD****B**qE**hV*CiY*W*XV**l******S*pj*q*sZ*Q*V**p*rvW**S*t*T*zly**w*t
                             KC**XSH*CTM*V***y****Tk*rHl*os***qTl******NPjiJlbhjxvT**N**KQKe*R*vGo**c*G**E*PtEO*S**PRdB*iO****I**
                             *U***IPM*****h*ouyE****pq***KVvO**MyT**h*R*X***o*K***x**F*KHC*bVm******oh*Px****e**gT**pOa*HA*****k*
                             **L***G*****Km*i*E***Q***q**U**G**Hj*****xoG*afi***gJJ***PQVAm*W*m**u*Z***i*fp****y*bjw*a*jOa*****Qb
                             K**giCf*qU*l**UYH*Iqg**qhML***nl*nM*PL*qBA*cDH*v*OB*EFmR*m*r**H***ibuH*u***q*Rf*****gX*xS**Gq**S**L*
                             J***y****Hwrf*A*C***l**JSh*X*aOc***zZ*p****B*d*****CV*****Q*P*tV*****c*Spt**UbyG******xt*ax*X*w**kAi
                             W*****F*it**A*X**z******v*SkOSp*Eixw***I******sJ*Ok*l**L**wXvqV***G*NsN*r***e*fuPnq*Y**H**jQg*hR*x*Q
                             so**c***o*d*Z***Lx*lP****W*n*G*****NA*tT*lch****M****w**pnnl**LGu**MP*S*R*LcewCPZK***g******KhDHk*x*
                             xyq**K**zPK**u***H*M**J****KxH**pE*VNn*j*z****G**sI*OP*vXMc*l*ln**Qq*g*******g*w*Fc***rE****p*pL*Aye
                             FV**vT*ZV*YdEZlQd*WCAAzcg*********p*BP***z*aj***d*jyRp*vwT*m**OS**VSRbo***N**U**eeaYjK**c*Yg**PQMG*L
                             We**gog*No*pFXK**yuO**se*nBR*ka*zu*****vP***j*AI*J*****Ea*Y*JNv*PI**qRRsj*sM*t***pR*****Fj***VaD*rNb
                             *BwKRf*Was*****V*b*m*MMZ**dN*X*r*f**X*B*gPV***xiD*s*Kim****KtuX*mrh*NaxmSM***I*Bfyc**lvITCs**QBMn***
                             Gn******pT***u*EZ*G*TUI*yM*J*n**m**C*V***rsNs*zPD*Ix*d**Fhe**Tul*KS*ccc*gfhE**T****Oc*ch**d****DyPQ*
                             *aK**Z******KH*d*****Codw*Ue***F*be**TW*WA*o*kYp****HR*LVF*P***DQhPcTKrSo*i**M***SQ*Q*Y*h*dHt*W**JU*
                             """;
        var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        var max = int.MinValue;
        foreach (var line in lines)
        {
            var sequences = new int[line.Length];
            if (line[0] != '*') sequences[0] = 1;
            for (int i = 1; i < line.Length; i++)
            {
                if (line[i] != '*')
                {
                    sequences[i] = sequences[i - 1] + 1;
                    if (sequences[i] > max) max = sequences[i];
                }
            }
        }

        for (int i = 0; i < lines[0].Length; i++)
        {
            var sequences = new int[lines.Length];
            if (lines[0][i] == '*') sequences[0] = 1;
            for (int j = 1; j < lines.Length; j++)
            {
                if (lines[j][i] == '*') sequences[j] = sequences[j - 1] + 1;
                if (sequences[j] > max) max = sequences[j];
            }
        }

        Console.WriteLine(max);
    }
}
