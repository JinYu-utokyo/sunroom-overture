using System;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using P=System.Windows.Point;
using DC=System.Windows.Media.DrawingContext;

partial class Sky : FrameworkElement {
 public const double Duration=4.4;
 public double Clock;
 public readonly string Phase;
 readonly bool dark;
 readonly string[] palette;
 readonly Brush sky,halo,water;
 readonly DrawingGroup[] banks=new DrawingGroup[3], hills=new DrawingGroup[3];
 readonly Dictionary<string,SolidColorBrush> solids=new Dictionary<string,SolidColorBrush>();
 readonly Dictionary<string,Geometry> paths=new Dictionary<string,Geometry>();
 readonly List<Geometry> title=new List<Geometry>();
 readonly List<Geometry> sub=new List<Geometry>();
 readonly Random random=new Random(9009);
 readonly double[,] specks=new double[134,4];
 const double pi=Math.PI;
 static double Sat(double n){return Math.Min(1,Math.Max(0,n));}
 static double Ease(double x){x=Sat(x);return x*x*(3-2*x);}
 static double Out(double x){return 1-Math.Pow(1-Sat(x),3);}
 static Color ColorOf(string s){return (Color)ColorConverter.ConvertFromString("#"+s);}
 SolidColorBrush B(string c){
  SolidColorBrush b;
  if(!solids.TryGetValue(c,out b)){b=new SolidColorBrush(ColorOf(c));b.Freeze();solids[c]=b;}return b;
 }
 LinearGradientBrush Line(double x,double y,double X,double Y,params string[] c){
  var b=new LinearGradientBrush();b.StartPoint=new P(x,y);b.EndPoint=new P(X,Y);
  for(int i=0;i<c.Length;i++)b.GradientStops.Add(new GradientStop(ColorOf(c[i]),(double)i/(c.Length-1)));b.Freeze();return b;
 }
 LinearGradientBrush V(params string[] c){return Line(0,0,0,1,c);}
 RadialGradientBrush Glow(string color){
  var b=new RadialGradientBrush();
  b.GradientStops.Add(new GradientStop(ColorOf("FB"+color),0));
  b.GradientStops.Add(new GradientStop(ColorOf("72"+color),.27));
  b.GradientStops.Add(new GradientStop(ColorOf("00"+color),1));b.Freeze();return b;
 }
 Geometry PathOf(string path){Geometry g;if(!paths.TryGetValue(path,out g)){g=Geometry.Parse(path);g.Freeze();paths[path]=g;}return g;}
 void Shape(DC g,Brush b,string path){g.DrawGeometry(b,null,PathOf(path));}
 void Stroke(DC g,Brush b,double w,string path){g.DrawGeometry(null,new Pen(b,w),PathOf(path));}
 void Seg(DC g,Brush b,double w,double x,double y,double X,double Y){g.DrawLine(new Pen(b,w),new P(x,y),new P(X,Y));}
 void Circ(DC g,Brush b,double x,double y,double r){g.DrawEllipse(b,null,new P(x,y),r,r);}
 void Ring(DC g,Brush b,double w,double x,double y,double r){g.DrawEllipse(null,new Pen(b,w),new P(x,y),r,r);}
 void Box(DC g,Brush b,double x,double y,double w,double h){g.DrawRectangle(b,null,new Rect(x,y,w,h));}
 void Xform(DC g,double x,double y,double k,double h,double rot){
  Matrix m=Matrix.Identity;m.Scale(k,h);m.Rotate(rot);m.Translate(x,y);g.PushTransform(new MatrixTransform(m));
 }
 void Star(DC g,double x,double y,double size,Brush b,double angle){
  Xform(g,x,y,size,size,angle);Shape(g,b,"M0,-1 Q0.09,-0.1 0.76,0 Q0.09,0.10 0,1 Q-0.09,0.1 -0.76,0 Q-0.09,-0.10 0,-1 Z");g.Pop();
 }
 void TextLine(string text,double size,double step,string font,List<Geometry> result){
  var face=new Typeface(new FontFamily(font),FontStyles.Normal,FontWeights.Normal,FontStretches.Normal);
  for(int i=0;i<text.Length;i++){
   var ft=new FormattedText(text[i].ToString(),CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,face,size,Brushes.White,1.0);
   var a=ft.BuildGeometry(new P(0,0));var r=a.Bounds;
   a.Transform=new TranslateTransform((i-(text.Length-1)/2.0)*step-r.Left-r.Width/2,-r.Top-r.Height/2);a.Freeze();result.Add(a);
  }
 }
 public Sky(string phase){
  Phase=phase;dark=phase=="night";
  // zenith, middle, horizon, light, white, cloud shade, low cloud, mountains x3, lettering, glint, ocean
  switch(phase){
   case "dawn":palette="757EBB D0C8E8 FFD9C7 FFE4AA FFF3E0 E2C7DA B9B5DE AAA8CA 8287B4 565988 443C68 FFE8B4 B8B1D2".Split(' ');break;
   case "sunset":palette="564E95 C591B7 FFBA8C FFCA79 FFE2AC E39996 A476AB 9F6891 654E88 393663 452650 FFE3A4 D28D95".Split(' ');break;
   case "night":palette="0C153E 263973 7468AB B4DEFF 899CDB 3C508A 293667 423E7C 2A3064 171E44 FFF4D9 FFE4A0 394D8F".Split(' ');break;
   default:palette="418BD5 9EDAF4 FFF5DA FFF2C1 FFFFF5 CFDFF7 ABC9EA 94BBD6 6196BE 355D8C 234970 FFD988 57A8D1".Split(' ');break;
  }
  string[] c=palette;
  sky=V(c[0],c[1],c[2],c[2]);water=V(c[2],c[12],c[9]);halo=Glow(c[3]);
  for(int i=0;i<3;i++){banks[i]=Bank(i);hills[i]=Ridge(i);}
  for(int i=0;i<134;i++)for(int j=0;j<4;j++)specks[i,j]=random.NextDouble();
  TextLine("晴空之室",114,146,"STSong, SimSun, Microsoft YaHei",title);
  TextLine("SUNROOM",27,45,"Georgia, Cambria",sub);
 }
 // A continuous scalloped silhouette with a sunlit rim, shadows and breaking wisps.
 void Cloud(DC g,double x,double y,double k,bool flip,int layer){
  Xform(g,x,y,flip?-k:k,k,0);
  string[] c=palette;
  string outline="M-460,50 Q-435,24 -394,32 Q-376,3 -350,10 C-340,-17 -296,-19 -281,-13 Q-259,-53 -215,-43 Q-200,-70 -165,-66 C-162,-105 -115,-139 -81,-127 C-37,-202 76,-184 98,-114 C125,-119 160,-97 160,-64 Q206,-73 220,-34 Q269,-41 288,-9 Q337,-19 360,14 Q396,10 415,34 L465,47 Q300,67 135,58 Q92,76 12,65 Q-54,84 -123,60 Q-187,82 -298,55 Q-398,64 -460,50Z";
  Shape(g,B(c[4]),outline);
  g.PushClip(PathOf(outline));g.PushTransform(new TranslateTransform(flip?14:-14,8));
  Shape(g,Line(.35,0,.52,1,c[4],c[5],c[6]),outline);g.Pop();
  g.PushOpacity(.54);
  Shape(g,B(c[4]),"M-326,35 Q-315,-1 -276,2 Q-253,-30 -203,-14 C-183,-52 -115,-76 -89,-32 Q-51,-48 -30,-12 Q11,-24 36,10 Q-81,-7 -137,22 Q-187,4 -226,29 Z");
  Shape(g,B(c[6]),"M-340,80 Q-248,43 -151,49 Q-105,12 -50,34 Q-4,-14 45,7 Q106,-52 160,-10 Q210,-4 236,29 L362,18 459,80Z");
  Shape(g,B(c[4]),"M-104,-111 Q-72,-159 -24,-150 C-45,-143 -55,-115 -57,-91 Q-77,-116 -104,-111Z");
  g.Pop();g.Pop();
  g.PushOpacity(.62);
  for(int i=0;i<10;i++){
   double a=random.NextDouble()*830-412,b=random.NextDouble()*48+37;
   g.DrawEllipse(B(i%3==0?c[5]:c[4]),null,new P(a,b),random.NextDouble()*64+22,random.NextDouble()*3+.8);
  }
  g.Pop();g.Pop();
 }
 DrawingGroup Bank(int n){
  var d=new DrawingGroup();
  using(DC g=d.Open()){
   if(n==0){
    Cloud(g,98,465,1.36,false,n);Cloud(g,1730,406,.78,true,n);
    Cloud(g,1480,492,.58,true,n);Cloud(g,644,602,.35,false,n);Cloud(g,1306,604,.29,true,n);
   }else if(n==1){
    Cloud(g,82,694,1.54,false,n);Cloud(g,433,702,.76,true,n);
    Cloud(g,1838,663,1.63,true,n);Cloud(g,1432,680,.60,false,n);
    Cloud(g,769,694,.30,true,n);Cloud(g,1013,701,.25,false,n);
   }else{
    Cloud(g,-145,346,1.8,false,n);Cloud(g,2100,213,1.28,true,n);
   }
  }
  d.Freeze();return d;
 }
 DrawingGroup Ridge(int n){
  var d=new DrawingGroup();
  using(DC g=d.Open()){
   StreamGeometry geom=new StreamGeometry();
   using(var w=geom.Open()){
    w.BeginFigure(new P(-320,1230),true,true);
    for(int i=-320;i<=2240;i+=4){
     double x=i,edge=Math.Pow(Math.Abs(x-950)/960,1.45);
     double y=(n==0?755:n==1?874:990)-edge*(n==0?172:n==1?178:243)+Math.Sin(x*.009+n*4)*29+Math.Sin(x*.019+n*2)*11+Math.Cos(x*.057)*4+random.NextDouble()*6;
     w.LineTo(new P(x,y),true,false);
     if(n>0&&x>430&&x<1490&&Math.Abs(x-960)<(n==1?190:350))continue;
     if(n>0&&random.NextDouble()>.58){
      double h=random.NextDouble()*(n==1?18:58)+5;
      if(h>12)w.PolyLineTo(new P[]{new P(x-.17*h,y),new P(x,y-h),new P(x+.17*h,y)},true,false);
     }
    }
    w.LineTo(new P(2240,1230),true,false);
   }
   geom.Freeze();g.DrawGeometry(V(palette[n+7],n<2?palette[n+8]:dark?"0A1131":Phase=="sunset"?"201D4B":Phase=="dawn"?"373659":"1B405F"),null,geom);
   if(n==1){
    for(int j=0;j<155;j++){
     double x=280+random.NextDouble()*1330,y=930+random.NextDouble()*95-Math.Abs(x-930)*.152;
     double h=3+random.NextDouble()*9;
     Box(g,B(palette[9]),x,y-h,h*1.4,h);
     if(j%3==0 && (dark||Phase=="sunset")){g.PushOpacity(.62);g.DrawEllipse(Glow("FFD88D"),null,new P(x+h*.33,y-h*.6),h*1.45,h*1.45);g.Pop();}
     Box(g,B(dark||Phase=="sunset"?"FFE4AB":"E8F3F7"),x+h*.2,y-h*.75,h*.25,h*.28);
    }
   }
  }
  d.Freeze();return d;
 }

 void Far(DC g,double t){
  string[] c=palette;Box(g,sky,-300,-220,2520,1500);
  double x=1376,y=Phase=="sunset"?443:Phase=="dawn"?388:282;
  g.PushOpacity(dark?.64:.92);Circ(g,halo,x,y,560);g.Pop();
  g.PushOpacity(dark?.65:.40);
  Ring(g,B(c[4]),1.6,x,y,121);Ring(g,B(c[3]),1,x,y,152);g.Pop();
  if(dark){
   Xform(g,x,y,1,1,12);
   Shape(g,B("FFFADE"),"M-26,-68 A72,72 0 1 0 64,32 A64,64 0 0 1 -26,-68Z");g.Pop();Star(g,x+36,y-35,17,B("FFECB7"),12);
  }else Circ(g,B("FFFFED"),x,y,82);
  for(int i=0;i<110;i++){
   double sx=specks[i,0]*2210-140,sy=specks[i,1]*690;
   if(!dark&&i%5!=0)continue;
   if(Math.Abs(sx-960)<305&&sy<624&&sy>360)continue;
   double a=.58+.4*Math.Sin(t*2.3+specks[i,2]*15);
   g.PushOpacity(a);double r=specks[i,3];
   if(r<.82)Circ(g,B("FFFEF5"),sx,sy,.8+r*1.9);else Star(g,sx,sy,12*a,B("FFFCE6"),0);g.Pop();
  }
  for(int i=0;i<3;i++){
   double drift=(t-2)*(6+6*i);
   g.PushTransform(new TranslateTransform(drift,0));g.PushOpacity(i==0?.74:i==1?.98:.65);g.DrawDrawing(banks[i]);g.Pop();g.Pop();
  }
  g.DrawDrawing(hills[0]);
  Box(g,water,-240,815,2420,400);
  for(int j=0;j<86;j++){
   double sx=specks[j,0]*1100+395,sy=specks[j,1]*220+817;
   double w=31+specks[j,3]*100;
   Box(g,B(j%4==0?"97FFF2CA":"6AFAFAFF"),sx+5*Math.Sin(t*2+j),sy,w,1+specks[j,2]*2);
  }
  for(int i=1;i<3;i++){
   double factor=1+(t-2)*i*.006;
   g.PushTransform(new ScaleTransform(factor,factor,960,530));g.DrawDrawing(hills[i]);g.Pop();
  }
  g.PushOpacity(dark?.16:.4);
  Xform(g,x,y,1,1,Math.Sin(t)*2);
  var lit=V("67FFFDCA","00FFFEDD");
  Shape(g,lit,"M0,-50 L-1440,860 -1060,900 Z M44,-60 L-830,990 -736,1010 Z M96,-65 L-320,980 -65,1010 Z");
  g.Pop();g.Pop();
  for(int i=0;i<5;i++){
   double size=1.16-i*.135,px=425+i*45+t*33,py=343-i*19+Math.Sin(i*4)*67+Math.Sin(t*1.75+i)*13;
   Xform(g,px,py,size,size,-12+i*5);
   g.PushOpacity(.75-i*.07);
   double h=Math.Sin(t*5.5+i)*7-5;
   var v=new StreamGeometry();
   using(var w=v.Open()){
    w.BeginFigure(new P(-22,h),true,true);
    w.QuadraticBezierTo(new P(-11,h-3),new P(0,1),true,true);
    w.QuadraticBezierTo(new P(7,h-3),new P(19,h*1.17),true,true);
    w.QuadraticBezierTo(new P(6,h+1),new P(0,5),true,true);
    w.QuadraticBezierTo(new P(-10,h+1),new P(-22,h),true,true);
   }
   g.DrawGeometry(B(dark?"D3ECFF":"45678D"),null,v);g.Pop();g.Pop();
  }
 }
 void Charm(DC g,double t,double x,double length,double shift,double lean){
  var gold=B(dark?"FBECA8":"FFE5A0");
  Xform(g,x,-20,1,1,Math.Sin(t*1.92+shift)*3.2+lean);
  Seg(g,B("75A16F46"),4.5,0,0,0,length);Seg(g,gold,2.2,0,0,0,length);Circ(g,gold,0,length-60,4);Circ(g,gold,0,length-33,6);
  Star(g,0,length-153,12,gold,0);
  Xform(g,0,length,.83,.83,0);
  if(shift>2){
   Ring(g,B("67AE7D50"),5,0,48,44);Ring(g,gold,3.0,0,48,44);
   Shape(g,gold,"M0,1 L8,10 0,19 -8,10Z M0,78 L7,88 0,100 -7,88Z");
   Star(g,0,49,30,gold,10);Circ(g,gold,0,119,4);
   Star(g,0,148,15,gold,0);
  }else{
   Shape(g,Line(0,0,1,1,"FFFFFF","F7D381","B6784B"),"M0,0 L16,37 0,77 -16,37Z");
   Shape(g,B("F7FEFF"),"M0,0 L0,42 -16,37 Z");
   Stroke(g,gold,1.4,"M0,-11 L25,37 0,87 -25,37 Z");
   Star(g,0,116,14,gold,0);
  }
  g.Pop();g.Pop();
 }
 void Frame(DC g,double t,bool right){
  string[] c=palette;
  double open=Out((t-.10)/2.65);
  double k=1+.037*t;
  Xform(g,right?1920:0,0,right?-1:1,1,0);
  // Recessed window arch and shot-silk curtains.
  Xform(g,-(k-1)*130-open*87,-open*58,k,k,0);
  var wood=Line(0,.2,1,.5,dark?"152141":"465981",dark?"2B3963":"8898C1",dark?"6D7394":"D1D4E4");
  Shape(g,wood,"M-140,-140 H1110 V-38 Q225,-35 187,443 V1210 H-140 Z");
  Stroke(g,B(dark?"948EAD":"F4EBDA"),10,"M991,-33 Q225,-35 187,443 V1190");
  Stroke(g,B("8AFFF4C2"),3.8,"M991,-51 Q213,-55 165,443 V1190");
  g.Pop();
  Charm(g,t,(right?389:344)-54*open,right?115:249,right?3.5:.7,right?-1:1);
  Charm(g,t,(right?444:446)-52*open,right?308:104,right?1.3:3.9,0);
  double reach=1-open;
  double width=1+reach*2.73+.03*Math.Sin(2.5*t+(right?1:0));
  Xform(g,-42,0,width,1,0);
  string a="M-65,-48 H323 C340,255 194,432 142,689 Q115,786 255,1125 H-65Z";
  string col=dark?"505A9A":Phase=="sunset"?"D4A8BD":"B0CCE6";
  var silk=Line(.05,.4,.92,.51,col,dark?"8186BD":"FCFAFF",col,dark?"B6B9DD":"FFFFFB",col,dark?"9595D3":"FFF5F0");
  g.PushOpacity(.968);Shape(g,silk,a);g.Pop();
  g.PushOpacity(.64);Shape(g,B(dark?"8794C9":"FFFCED"),"M220,-25 Q268,153 108,643 Q168,321 122,-20Z M90,702 Q95,824 206,1120 L126,1120Z");g.Pop();
  Stroke(g,B(dark?"C5C9E8":"FFFDED"),5,"M320,-48 C340,255 194,432 142,689 Q115,786 255,1125");
  Stroke(g,B("CAFFDB94"),2,"M305,-48 C328,255 177,432 134,689 Q108,786 235,1125");
  Stroke(g,B("967B7DA6"),2,"M264,-48 Q278,302 111,691 Q100,855 154,1125");
  Shape(g,Line(0,.5,1,.4,"9A6677","FFE7AC","BD8649"),"M-55,680 Q50,720 147,686 L143,723 Q46,757 -55,705Z");
  g.Pop();g.Pop();
 }
 P Flight(double t){
  double u=Sat((t+.30)/4.16);
  return new P(-170+2330*u,825-571*u+135*Math.Sin(2*pi*u-1.82)+158*Math.Sin(pi*u));
 }
 void Plane(DC g,double t){
  if(t<.15||t>4.16)return;
  for(int j=1;j<38;j++){
   double tm=t-.043*j;
   if(tm<.02)continue;
   var a=Flight(tm);var b=Flight(tm-.023);
   g.PushOpacity((1-j/38.0)*.91);
   Seg(g,B("FFFFEE"),2.6,a.X,a.Y,b.X,b.Y);g.Pop();
  }
  var q=Flight(t);var prev=Flight(t-.012);
  double theta=Math.Atan2(q.Y-prev.Y,q.X-prev.X)*180/pi;
  double k=1.45-.76*Sat((t-.1)/3.76);
  Xform(g,q.X,q.Y,k,k,theta);
  double bank=Math.Sin(t*3.3)*.27;
  Xform(g,0,0,1,.82+bank,0);
  Shape(g,V("FFFFFF","DFEEFF"),"M70,0 L-68,-43 -34,3Z");
  Shape(g,B("6486BE"),"M70,0 L-34,3 -25,35Z");
  Shape(g,B("405980"),"M-25,35 L-11,12 70,0Z");g.Pop();
  Xform(g,0,0,1,1.08-bank,0);
  Shape(g,Line(.5,0,.3,1,"FFFFFE","FFF2D7"),"M70,0 L-22,9 -54,41Z");
  Shape(g,B("F2BC77"),"M70,0 L-54,41 -46,31Z");g.Pop();
  g.Pop();
 }
 void Lettering(DC g,double t){
  string[] c=palette;
  double f=Out((t-.62)/1.28);
  if(f<=0)return;
  Xform(g,960,495-14*f,1+.017*(1-f),1+.017*(1-f),0);
  g.PushOpacity(f*(dark?.22:.66));g.DrawEllipse(Glow(dark?"172650":"FFFEEC"),null,new P(0,0),628,302);g.Pop();
  var ink=B(c[10]);var gold=B(dark?"FFE1A0":Phase=="sunset"?"76455C":"486283");
  g.PushOpacity(f);
  for(int j=-1;j<=1;j+=2){
   Xform(g,0,-117,j,1,0);
   Stroke(g,gold,1.7,"M16,4 Q28,-3 34,-15 Q40,-4 53,-6 Q43,3 32,4 Q15,6 12,14");
   Seg(g,gold,1.5,79,0,79+98*f,0);Star(g,65,0,5.5,gold,0);g.Pop();
  }
  Star(g,0,-122,23,gold,0);
  Star(g,0,-123,13,B("FFF9E4"),0);g.Pop();
  for(int i=0;i<title.Count;i++){
   double e=Out((t-.65-i*.105)/.93);
   if(e<.01)continue;
   g.PushOpacity(e);g.PushTransform(new TranslateTransform((i-1.5)*(1-e)*14,(1-e)*32));
   g.PushTransform(new TranslateTransform(0,2.4));g.DrawGeometry(B(dark?"875D4974":"8AFFFEEE"),null,title[i]);g.Pop();
   g.DrawGeometry(ink,new Pen(ink,1.15),title[i]);g.Pop();g.Pop();
  }
  double z=Out((t-1.07)/1.12);
  if(z>0){
   g.PushOpacity(z);g.PushTransform(new TranslateTransform(0,109+10*(1-z)));
   for(int i=0;i<sub.Count;i++)g.DrawGeometry(ink,null,sub[i]);
   for(int sign=-1;sign<=1;sign+=2){
    Seg(g,ink,1.25,177*sign,0,(177+68*z)*sign,0);
    Star(g,sign*259,0,7,ink,0);
   }
   g.Pop();g.Pop();
  }
  g.Pop();
 }
 public void Paint(DC g,double w,double h,double t){
  if(!UseMini){Portrait(g,w,h,t);return;}
  double k=Math.Max(w/1920,h/1080);
  g.PushTransform(new MatrixTransform(k,0,0,k,(w-1920*k)/2,(h-1080*k)/2));
  Far(g,t);
  if(w/h<1.3){
   double fit=(w/h)/1.3;
   g.PushTransform(new ScaleTransform(fit,fit,960,486));Lettering(g,t);g.Pop();
  }else Lettering(g,t);
  Plane(g,t);
  Mascot(g,t);
  Frame(g,t,false);Frame(g,t,true);
  for(int i=0;i<47;i++){
   double x=1920*specks[i,1]+24*Math.Sin(i+t*1.5),y=(1180+1180*specks[i,2]-t*(14+18*specks[i,0]))%1180;
   if((Math.Abs(x-960)<300&&y<620&&y>360)||(t>.75&&x>190&&x<675&&y>400))continue;
   double a=.52+.46*Math.Sin(i+t*3.1);
   g.PushOpacity(a);
   if(i%5==0)Star(g,x,y,8+7*specks[i,3],B("FFF6CD"),t*16);else Circ(g,B("FFFFDB"),x,y,1.1+2.4*specks[i,3]);g.Pop();
  }
  g.Pop();
 }
 protected override void OnRender(DC g){Paint(g,ActualWidth,ActualHeight,Clock);}
}
