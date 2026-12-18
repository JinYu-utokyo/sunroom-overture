using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DC=System.Windows.Media.DrawingContext;
using P=System.Windows.Point;

// Window scene and character from the supplied Sunroom package (art by Sunroom, character: ZipZipPipe).
// Eye landmarks / occlusion masks adapted from sunmy0619, MIT. See ../LICENSE and ../art-license.txt.
partial class Sky {
 BitmapSource windowArt;
 Brush skyFade,backTint,mask,lightPool;
 readonly Dictionary<string,Brush> aurora=new Dictionary<string,Brush>();
 Brush Light(string c){Brush b;if(!aurora.TryGetValue(c,out b)){b=Glow(c);aurora[c]=b;}return b;}
 bool eve{get{return Phase=="sunset";}}
 bool dawn{get{return Phase=="dawn";}}
 static readonly Rect full=new Rect(0,0,1122,1402);
 void PrepareArt(){
  if(windowArt!=null)return;
  windowArt=LoadArt("window");
  mask=Line(0,0,.287,0,"00FFFFFF","0AFFFFFF","43FFFFFF","ACFFFFFF","ECFFFFFF","FFFFFFFF");
  skyFade=dark?V("17234B","303F77","57669A","9289BA"):
   eve?V("A490C2","E1B2CB","FFDECD","FFE6C9"):
   dawn?V("9CABE1","DFD9FF","FBE2E6","FFE6CF"):
   V("90B9EA","BEDCFD","E0F3FF","FCF8E9");
  backTint=dark?V("72202F74","2734369A","62434293","8F23286A"):
   eve?V("4888539F","0DF69C80","3DE58273"):
   dawn?V("268DA8E5","0EFFB5D9","27F9926C"):V("00FFFFFE","00FFFFFE");
  lightPool=Light(dark?"9FB0FF":eve?"FFF0B5":"FFFEED");
 }
 static readonly double[][] Lids={
  new double[]{502,532,503,508,535,473,565.5,490},new double[]{502,532,518,559,550,543,569,528},new double[]{497,534,516,548,549,536,568,519},
  new double[]{725,458,716,442,669,431,647.5,462},new double[]{725,458,727,487,700,496,675,492},new double[]{727,464,719,484,683,491,657,477}
 };
 StreamGeometry Curve(P[] pts,bool close){
  var q=new StreamGeometry();
  using(var k=q.Open()){
   k.BeginFigure(pts[0],true,close);k.BezierTo(pts[1],pts[2],pts[3],true,true);
   if(close){k.LineTo(pts[7],true,true);k.BezierTo(pts[6],pts[5],pts[4],true,true);}
  }
  q.Freeze();return q;
 }
 void Lid(DC g,int index,double shut,double dx,double dy){
  bool r=index==1;
  string skin=r?"M642 459 Q647 433 673 428 Q695 424 716 431 L728 441 L744 449 L744 454 L731 464 Q722 500 672 495 Q650 490 642 459Z":"M487 539 Q489 533 489 518 L494 511 Q496 499 510 489 Q518 480 535 477 Q555 473 567 484 L574 506 Q579 524 568 532 Q540 553 518 550 Q499 545 487 539Z";
  string iris=r?"M655 454 Q657 438 683 441 C700 441 708 473 697 483 Q684 495 669 485 C660 478 654 464 655 454Z":"M520.2 497 C520 483 544 478 555 487 C565 493 574 519 565 526 Q554 538 539 532 Q521 524 520.2 497Z";
  string color=r?"M654 455 Q669 438 690 443 L706 449 L708 495 L650 495Z":"M520 498 Q538 481 556 488 L574 502 L573 540 L518 540Z";
  int id=index*3;var p=new P[8];
  for(int j=0;j<8;j++){
   var a=Lids[id+j/4];var b=Lids[id+2];double f=j<4?shut:shut*(.48+.52*shut);
   int i=(j%4)*2;p[j]=new P(a[i]+(b[i]-a[i])*f,a[i+1]+(b[i+1]-a[i+1])*f);
  }
  var up=Curve(p,false);
  if(shut>0){
   g.PushOpacity(Ease(shut/.09));
   Shape(g,V("FFEAF1","FFF3F4","FFEFF0"),skin);
   Stroke(g,B("78C58196"),1.1,r?"M644 446 Q657 423 690 429":"M501 501 Q520 464 556 473");
   Shape(g,B("FFF9FF"),r?"M727 442 L731 444 L744 447 L745 455 L730 464 Q730 452 727 442Z M685 426 Q694 440 706 445 Q697 438 692 426Z":"M485 515 Q490 539 502 551 L482 535Z M491 486 Q494 503 505 507 Q501 502 500 486Z M509 479 Q514 492 522 498 Q517 490 517 479Z");
   Stroke(g,B("BF9FAF"),1.1,r?"M723.5 433 Q732 454 728 475 M685 426 Q694 440 706 445":"M490 500 Q489 534 501 550 M491 486 Q494 503 505 507 M509 479 Q514 492 522 498");
   g.Pop();
  }
  if(shut<.985){
   g.PushClip(Curve(p,true));
   g.PushOpacity(Ease(shut/.09+Math.Sqrt(dx*dx+dy*dy)/2.4));
   Box(g,B("FFF9FD"),470,410,300,160);
   g.PushTransform(new TranslateTransform(dx,dy));
   g.PushClip(PathOf(iris));Shape(g,V("524070","927FC1","C8B8EE"),iris);
   Stroke(g,B("584476"),2.6,iris);
   g.PushClip(PathOf(color));g.DrawImage(windowArt,full);
   g.Pop();g.Pop();g.Pop();
   g.DrawGeometry(null,new Pen(B("37624782"),15-10*shut),up);
   g.Pop();g.Pop();
  }
  if(shut>0){
   double s=r?-1:1;
   var ink=new StreamGeometry();
   using(var k=ink.Open()){
    double h=8.5-4.8*shut;
    P tail=new P(p[0].X-9*s,p[0].Y+3*s-2*shut);
    k.BeginFigure(tail,true,true);
    k.BezierTo(new P(p[1].X-9*s,p[1].Y-h),new P(p[2].X,p[2].Y-h*1.4),new P(p[3].X+2*s,p[3].Y),true,true);
    k.BezierTo(p[2],p[1],p[0],true,true);
   }
   g.PushOpacity(Ease(shut/.09));
   g.DrawGeometry(V("603852","744359","834160"),null,ink);
   g.DrawGeometry(null,new Pen(B("643B54"),1.6),up);
   for(int j=1;j<4;j++){
    double v=j*.12,k=1-v;
    var at=new P(k*k*k*p[0].X+3*k*k*v*p[1].X+3*k*v*v*p[2].X+v*v*v*p[3].X,k*k*k*p[0].Y+3*k*k*v*p[1].Y+3*k*v*v*p[2].Y+v*v*v*p[3].Y);
    Seg(g,B("78445F"),1.6,at.X,at.Y-1,at.X-7*s,at.Y-6);
   }
   g.Pop();
  }
  if(!r){g.PushClip(PathOf("M549 465 Q562 487 585 493 L579 463Z"));g.DrawImage(windowArt,full);g.Pop();}
 }
 double BlinkAt(double t,double moment){return Ease((t-moment+.11)/.096)*(1-Ease((t-moment-.022)/.129));}
 void Eyes(DC g,double t){
  double b=Math.Max(BlinkAt(t,1.35),BlinkAt(t,3.41));
  double focus=Ease((t-.78)/.85)*(1-Ease((t-3.29)/.24));
  double x=(-6.9+4.8*Ease((t-1.31)/1.6))*focus;
  double y=(-5+13*Ease((t-1.14)/1.66))*focus;
  if(focus>0||b>0){Lid(g,0,b,x+focus,y);Lid(g,1,b,x-focus,y);}
  double cb=Math.Max(BlinkAt(t,1.57),BlinkAt(t,3.59));
  if(cb>.001){
   for(int j=0;j<2;j++){
    Xform(g,j==0?575.2:605.5,j==0?192.8:199.2,1,1,11);
    g.PushOpacity(Ease(cb*4));
    g.DrawEllipse(Line(0,0,1,1,"EAF0FF","DADFFB","CACFF9"),null,new P(0,0),11.4,14);
    Xform(g,0,0,1,Math.Max(.08,1-cb),0);g.DrawEllipse(V("25378D","4F6EDD"),null,new P(),9,11);
    Circ(g,B("FFFDF9"),-3,-5,3.1);g.Pop();g.Pop();g.Pop();
   }
  }
 }
 void Glass(DC g,double t){
  if(Phase=="day")return;
  Box(g,backTint,0,0,1122,1402);
  g.PushClip(PathOf("M417 0H958V779H251V278Q367 139 417 0Z M159 397L193 352V469L146 457Z M140 493L193 505V589Q140 566 109 605Z M1017 0H1053V142L1017 167Z M1017 211L1053 190V439L1017 453Z M1017 493L1053 481V725L1017 715Z"));
  g.PushClip(PathOf("F0 M0 0H1122V1402H0Z M255 810Q255 749 298 722Q264 763 307 781Q306 733 354 676Q301 688 295 658Q318 687 361 647C316 621 332 552 374 443L355 426 334 387 338 362 333 341 345 315 347 300 365 277 371 251 367 233 370 224Q368 212 344 192Q384 187 410 241L422 274 412 347Q432 300 466 277Q448 228 497 206Q524 196 558 218L543 204Q535 178 561 167Q571 138 608 150Q638 143 648 175Q680 190 657 222L650 233Q700 242 737 282L716 239 711 212Q710 151 775 126Q741 167 771 206L791 221 792 232 813 249 816 274 827 292 820 320 823 343Q879 410 900 457Q913 492 891 517Q944 578 966 530Q963 570 918 560Q994 683 918 700Q1006 786 930 835L1060 1000H120Z M485 264Q500 200 565 231Q517 243 485 264Z M378 479Q341 553 349 588Q355 607 375 605Z M839 391Q895 451 885 504Q926 490 839 391Z M883 542Q977 629 916 676L895 671Z M316 775Q317 731 368 686L353 741Z"));
  Box(g,dark?V("FF142153","F12E4686","D75E76B3","B59899C5"):eve?V("D67365A7","CAD78998","A9FFBC80","A1FFEAAD"):V("A681B6FA","A9DBD3FA","9EFFD6D2"),0,0,1122,804);
  if(dark){
   for(int j=0;j<89;j++){
    double xx=260+specks[j,2]*712,yy=specks[j,0]*740;
    g.PushOpacity(.62+.36*Math.Sin(t*2+j));
    if(j%7==0)Star(g,xx,yy,7,B("FFFACF"),0);else Circ(g,B("FFFFF5"),xx,yy,1.2+specks[j,1]*1.5);
    g.Pop();
   }
  }else{
   Circ(g,Light("FFF3B6"),901,340,210);Circ(g,B("F9FFF3BA"),901,340,24);
  }
  g.Pop();g.Pop();
 }

 void Petal(DC g,double x,double y,double size,double yaw,double spin,int i){
  Xform(g,x,y,size,size*(.23+.77*Math.Abs(Math.Cos(yaw))),spin);
  Shape(g,(i%4==1?V("FFFFF6","FFF7BE","FFA858"):i%4==2?V("FFFFFF","FFE6F5","F4AAC4"):V("FFFFFF","FFFAFD","C5B3F7")),
   "M-19 3 C-7 -14 4 -10 15 -8 L11 -5 19 -7 C13 4 3 9 -19 3 Z");
  Shape(g,B("CEFFFDF7"),"M-18 3 Q0 -3 15 -6 Q13 0 -18 3");
  g.Pop();
 }
 void Breeze(DC g,double t){
  // Wind field. Petals at three different depths tumble across the sunlit pane.
  for(int j=0;j<38;j++){
   double z=.43+specks[j,3]*1.13;
   double x=(2260*specks[j,1]+86*t*z+66*Math.Sin(1.66*t+j))%2210-120;
   double y=(1420*specks[j,2]+83*t+.5*21*t*t*z+47*Math.Cos(.77*t+j*2))%1420-151;
   if(y<0&&x<0)continue;
   double dx=(x-566)/372,dy=(y-498)/212;
   double clear=.13+.87*Ease((dx*dx+dy*dy-.73)*1.56);
   double head=.03+.97*Ease((Math.Abs(x-1500)-172)/134+Math.Max(0,Math.Abs(y-423)-142)/104);
   g.PushOpacity(.8*head*clear);
   Petal(g,x,y,z*.77,t*3.1+j,90*Math.Cos(t*1.66+j)+39*t,j);
   g.Pop();
  }
  double u=Sat((t-.5)/3.2);
  double tx=714+433*u+64*Math.Sin(u*8.3),ty=60+788*u+26*Math.Sin(4*u*pi);
  g.PushOpacity(Ease(u/.26)*(1-Ease((u-.83)/.17)));
  g.PushOpacity(.44);Circ(g,Light("FFFADF"),tx,ty,46);g.Pop();
  Petal(g,tx,ty,1.62,8.1*u,375*u-10,2);g.Pop();
 }
 void Veil(DC g,double t,bool right){
  double open=Ease((t+.09)/1.32);
  double reach=1-open;
  double scale=(right?.26:.64)+reach*(right?3.6:3.65);
  Xform(g,right?1920:0,0,(right?-1:1)*scale,1,0);
  Xform(g,-20-.7*Math.Sin(1.22*t),0,1+.055*Math.Sin(1.83*t),1,0);
  var silk=Line(.15,.36,1,.59,dark?"5D658F":"DCDDFB",dark?"B3BFE5":"FFFCFE",dark?"8089B7":"DFE2FF",dark?"BAC3E3":"FFFFFA");
  string fold="M-125 -60 H465 C461 253 76 446 107 697 Q115 941 244 1132 H-125Z";
  g.PushOpacity(.84+.14*reach);Shape(g,silk,fold);g.Pop();
  Shape(g,B(dark?"666B76AC":"9CFFFFFF"),"M277 -32 C310 249 43 405 73 710 Q32 369 188 -39Z M68 730 C91 857 98 917 211 1131 L121 1131Z");
  Shape(g,B(dark?"65CCD5FE":"6AF9F7FF"),"M143 -12 Q152 197 43 430 Q76 144 57 -11Z");
  Stroke(g,B("ADFFFFFF"),4,fold);
  Stroke(g,B(dark?"ADA4B9EB":"C8CAC1EC"),2,"M432 -21 C427 253 71 425 91 698 Q111 958 223 1121");
  Stroke(g,B("F6FFE7BD"),2.4,"M444 -21 C443 255 81 434 101 698 Q115 958 235 1121");
  for(int n=0;n<9;n++){
   double u=n/8.0;
   Xform(g,390-353*u+80*u*u,60+u*446,1,1,36+u*17);
   Shape(g,B(dark?"79CCDDF8":"8DBFB5E8"),"M0 0 Q-23 -7 -19 -18 Q-8 -18 0 0 M0 0 Q7 -20 15 -21 Q23 -6 0 0");
   Circ(g,B("FFF9ED"),0,1,3.4);g.Pop();
  }
  g.Pop();g.Pop();
 }
 void DreamCloud(DC g,double x,double y,double scale,double drift,int type){
  Xform(g,x+drift,y,type==0?scale:-scale,.64*scale,0);
  Brush cloud=V(dark?"778DD5":"FEFFFD",dark?"47568C":eve?"FFE0D4":"DAEAFE",dark?"283759":"BCCCF9");
  Shape(g,cloud,"M-598,96 Q-558,58 -519,78 Q-501,34 -431,56 C-412,10 -382,-6 -328,6 Q-298,-88 -220,-68 Q-207,-112 -141,-116 C-120,-212 56,-208 76,-85 Q122,-93 155,-46 C199,-84 291,-55 293,6 Q367,-6 375,62 Q448,36 493,85 Q531,88 592,137 L580,360 -630,360Z");
  Shape(g,B(dark?"5F91ADFF":"CEFFFFFF"),"M-324,4 Q-287,-85 -220,-65 Q-198,-110 -141,-113 C-122,-206 50,-210 75,-85 Q-20,-224 -117,-77 Q-195,-100 -204,-30 Q-285,-58 -324,4Z");
  Shape(g,B(dark?"4A94A6D8":"89FFFEFA"),"M-188,48 Q-137,-26 -90,-13 Q-72,-56 14,-54 C93,-85 136,-12 136,18 Q223,-16 249,97 Q168,59 107,76 Q-30,13 -188,48Z");
  g.Pop();
 }
 void SkyPanel(DC g,double t){
  Box(g,skyFade,-160,-180,2460,1550);
  g.PushOpacity(dark?.35:.86);
  g.DrawEllipse(lightPool,null,new P(666,588),818,753);
  g.Pop();
  for(int j=0;j<134;j++){
   double x=specks[j,0]*1270,y=specks[j,2]*1060;
   if(Math.Abs(x-553)<298&&Math.Abs(y-520)<135)continue;
   double m=.55+.38*Math.Sin(t*(1.6+specks[j,1])+j);
   if(j%5==1)Star(g,x,y,4+10*m,B("F6FFFCE7"),4*Math.Sin(t));
   else if(j%8==0){g.PushOpacity(m*.135);Circ(g,B("FFFFF6"),x,y,7+specks[j,1]*15);g.Pop();}
   else{g.PushOpacity(m);Circ(g,B("FFFFFF"),x,y,1+specks[j,3]*2.4);g.Pop();}
  }
  double xmoon=842,yMoon=206;
  if(dark){
   Circ(g,Light("ABC7FF"),xmoon,yMoon,168);
   Xform(g,xmoon,yMoon,.74,.74,24);
   Shape(g,B("FFFADF"),"M-28 -65 A68 68 0 1 0 58 36 A64 64 0 0 1 -28 -65 Z");g.Pop();
   Star(g,xmoon+25,yMoon-9,11,B("FFFBD7"),10);
  }else{
   g.PushOpacity(.77);Circ(g,Light("FFFFEB"),823,166,427);g.Pop();
   for(int i=0;i<4;i++){
    double angle=27+i*8+.95*Math.Sin(t+i);
    Xform(g,947,-124,i==1?1.22:.59,1,angle);
    Shape(g,V("55FFFEE5","00FFFDE6"),"M0 0 L-184 1450 H170Z");g.Pop();
   }
  }
  g.PushOpacity(.45);
  DreamCloud(g,57,786,.94,22*t,0);
  DreamCloud(g,859,877,.94,-8*t,1);
  g.Pop();
  g.PushOpacity(.86);
  DreamCloud(g,387,982,1.11,32*t,0);g.Pop();
  // Floating glass chimes flank the sunlit title.
  Charm(g,t,325,227,.26,-1);Charm(g,t,433,114,3.4,1);
  Charm(g,t,226,376,3.8,-1);
  if(dark)g.PushOpacity(.79);else g.PushOpacity(.66);
  DreamCloud(g,-52,1090,1.05,-34*t,1);g.Pop();
 }
 void Portrait(DC g,double w,double h,double t){
  PrepareArt();
  // Two independent projection planes keep the lettering and portrait inside the safe area.
  double ratio=w/h, scale=w/1920.0;
  double top=(h/scale-1080)*.5;
  g.PushTransform(new ScaleTransform(scale,scale));
  g.PushTransform(new TranslateTransform(0,top));
  if(top>0)Box(g,skyFade,-1,-top-4,1923,1088+top*2);
  SkyPanel(g,t);
  double approach=Out(t/3.45);
  double s=.976+.046*(1-approach)+.003*Math.Sin(1.5*t);
  double ax=1923-s*1122+37,ay=-12-(1-approach)*55;
  if(ratio>1.94)ay+=.74*top;
  if(ratio<1.42)ay+=.18*top;
  Xform(g,ax,ay,s,s,0);
  g.PushOpacityMask(mask);
  g.DrawImage(windowArt,full);
  Eyes(g,t);Glass(g,t);
  g.Pop();g.Pop();
  // Aurora sweeps across the tassel and the edge of the wing.
  double flare=Ease((t-.68)/1.1)*(1-Ease((t-1.82)/1.32));
  double star=Math.Sin(pi*Ease((t-1.69)/.98));
  if(star>.01){
   double fx=ax+819*s,fy=ay+443*s;
   g.PushOpacity(star*.8);Circ(g,Light("FFF5CE"),fx,fy,43);
   Star(g,fx,fy,24*star,B("FFFEED"),-12);g.Pop();
  }
  g.PushOpacity(.29*flare);Circ(g,lightPool,998,51,679);g.Pop();
  // Title in the clean sky. The built-in brushwork is shared with the landscape cut.
  double k=1.054;
  Xform(g,558-960*k,502-481*k,k,k,0);Lettering(g,t);g.Pop();
  Breeze(g,t);
  Veil(g,t,false);Veil(g,t,true);
  if(t<1.4){
   double reveal=1-Ease((t-.01)/1.29);
   g.PushOpacity(reveal*.64);Box(g,B(dark?"596A9B":"ECE6FA"),0,-Math.Max(0,top),1920,Math.Max(1080,h/scale));g.Pop();
  }
  g.Pop();g.Pop();
 }
}
