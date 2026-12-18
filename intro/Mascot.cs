using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DC=System.Windows.Media.DrawingContext;
using P=System.Windows.Point;

// From the supplied Sunroom v0.2.2 illustrations by Sunroom (character: ZipZipPipe).
// Art CC BY-NC-SA 4.0. See ../art-license.txt. Original pose timing adapted to a 4.4 s scene.
partial class Sky {
 BitmapSource MiniWave, MiniRest;
 BitmapSource[] MiniFrames;
 Brush MiniLight, MiniShade, MiniBloom;
 void MiniInit(){
  if(MiniFrames!=null)return;
  MiniWave=LoadArt("mini-wave");
  MiniRest=LoadArt("dragon-girl");
  BitmapSource source=LoadArt("mini-turn-cycle");
  int w=source.PixelWidth/3,h=source.PixelHeight/2;
  MiniFrames=new BitmapSource[6];
  for(int i=0;i<6;i++){
   var crop=new CroppedBitmap(source,new Int32Rect(i%3*w,i/3*h,w,h));
   crop.Freeze();MiniFrames[i]=crop;
  }
  MiniLight=V(dark?"E1E4FF":"FFFFFD",dark?"ADC2F6":palette[4],dark?"8799D9":palette[5]);
  MiniShade=V(dark?"A5B0EC":palette[4],dark?"6F81BF":palette[5],dark?"536395":palette[6]);
  MiniBloom=Glow(dark?"FFF6DB":"FFF9D6");
 }
 void MiniCloud(DC g,double t,double lift){
  // Separate puffs and a scalloped, sunlit platform. The drop shadow retreats during flight.
  string basePath="M-193,28 Q-174,5 -155,12 C-157,-16 -133,-25 -110,-14 C-94,-45 -42,-38 -30,-23 Q7,-44 47,-20 C71,-39 109,-33 120,-15 Q154,-22 161,10 Q185,5 203,26 Q176,32 159,28 Q137,52 102,40 Q89,65 53,53 Q26,74 -6,56 Q-37,67 -60,51 Q-86,59 -107,37 Q-126,49 -151,30Z";
  Shape(g,MiniShade,basePath);
  Shape(g,MiniLight,"M-193,28 Q-174,5 -155,12 C-157,-16 -133,-25 -110,-14 C-94,-45 -42,-38 -30,-23 Q7,-44 47,-20 C71,-39 109,-33 120,-15 Q154,-22 161,10 Q185,5 203,26 Q181,14 159,21 Q137,15 108,29 Q94,16 62,23 C29,42 2,32 -14,25 Q-38,41 -67,26 Q-104,35 -115,18 Q-132,28 -151,23Z");
  Stroke(g,B(dark?"DFE7FF":"FFFFFE"),2.2,"M-155,12 C-157,-16 -133,-25 -110,-14 M120,-15 Q154,-22 161,10");
  g.DrawEllipse(B("24FFFCEA"),null,new P(0,29),221,3);
  g.PushOpacity(.16-.10*lift);
  g.DrawEllipse(B("483776"),null,new P(0,1),102-51*lift,10-5*lift);
  g.Pop();
  for(int side=-1;side<=1;side+=2){
   Xform(g,side*(193+6*Math.Cos(t*2+side)),7+side*12+4*Math.Sin(t*2+side),side,1,0);
   Shape(g,MiniLight,"M-7,0 Q-2,-9 9,-6 Q18,-16 27,-6 Q42,-7 47,0 Q20,7 -7,0Z");
   Circ(g,B(dark?"BCCBFF":"FFFFF8"),52,11,3.2);g.Pop();
  }
 }
 void MiniGreeting(DC g,double t){
  // Same palm pivot and clipping paths as the original minipet.
  double z=Sat((t-1.255)/1.05);
  double a=z<.20?-10*Ease(z/.20):z<.42?-10+21*Ease((z-.20)/.22):
    z<.64?11-21*Ease((z-.42)/.22):z<.82?-10+21*Ease((z-.64)/.18):11-11*Ease((z-.82)/.18);
  double w=247,h=w*MiniWave.PixelHeight/MiniWave.PixelWidth;
  Xform(g,-w*.5,7-h,w/100,h/100,0);
  var box=new Rect(0,0,100,100);
  g.PushClip(PathOf("M0,0 H100 V100 H0 V71 L20,74 31,66 26,53 13,47 5,51 0,52Z"));
  g.DrawImage(MiniWave,box);g.Pop();
  g.PushTransform(new RotateTransform(a,21,65));
  g.PushClip(PathOf("M5,51 L13,47 26,53 31,66 20,74 5,71Z"));
  g.DrawImage(MiniWave,box);g.Pop();g.Pop();g.Pop();
 }
 void MiniSpark(DC g,double x,double y,double power,double angle){
  if(power<.03)return;
  g.PushOpacity(Sat(power));
  Circ(g,MiniBloom,x,y,28*power);
  Star(g,x,y,17*power,B("FFCE72"),angle);
  Star(g,x,y,12*power,B("FFFFF3"),angle);g.Pop();
 }
 void Mascot(DC g,double t){
  if(t<.86)return;
  MiniInit();
  // The plane has already crossed her horizontal position before her horns clear the sill.
  double enter=Ease((t-.86)/.63),bounce=Math.Sin(pi*Ease((t-1.24)/.44));
  double ms=(t-2.36)*1000, u=Sat((ms-180)/740),lift=4*u*(1-u);
  double compress=ms<0?0:ms<180?.13*Math.Sin(pi*ms/180):
    ms>920?.12*Math.Sin(pi*Sat((ms-920)/240)):0;
  double land=Math.Sin(pi*Ease((ms-910)/270));
  double wave=1-Ease((t-2.43)/.09),rest=Ease((t-3.31)/.11);
  double x=430-84*(1-enter)+8*Math.Sin(1.9*t+.5);
  double y=878+373*(1-enter)-12*bounce+6*Math.Sin(t*2.6)+10*land;
  Xform(g,x,y,1,1,0);
  MiniCloud(g,t,lift);
  g.PushOpacity(.22+.13*lift);
  g.DrawEllipse(MiniBloom,null,new P(0,-113-110*lift),219,185);g.Pop();
  double breathe=.008*Math.Sin(4*t);
  Xform(g,12*Math.Sin(2*pi*u),-131*lift-5*bounce,1+.4*compress,1-compress+breathe,
         wave*(1.4*Math.Sin((t-1.2)*8)-3*bounce)+2.3*Math.Sin(2*pi*u));
  if(wave>.001){g.PushOpacity(wave);MiniGreeting(g,t);g.Pop();}
  if(wave+rest<.999){
   int i=((int)Math.Floor(6*Ease(u)+.5))%6;
   g.PushOpacity(1-wave-rest);
   g.DrawImage(MiniFrames[i],new Rect(-135,-271,270,270));g.Pop();
  }
  if(rest>.001){
   const double w=281;double h=w*MiniRest.PixelHeight/MiniRest.PixelWidth;
   g.PushOpacity(rest);g.DrawImage(MiniRest,new Rect(-w/2,10-h,w,h));g.Pop();
  }
  g.Pop();
  double glint=Ease((t-1.35)/.25)*(1-Ease((t-1.88)/.32));
  MiniSpark(g,145,-193-12*glint,glint,12*t);
  MiniSpark(g,169,-180-12*glint,glint*.48,0);
  for(int i=0;i<5;i++){
   double s=Sat((t-2.54-i*.103)/.68),k=(1-s)*(1-s);
   double side=i%2==0?-1:1;
   MiniSpark(g,side*(100+76*(1-k)),-86-138*(1-k)-i*13,Math.Sin(pi*s)*(.61+.17*(i%3)),23*s);
  }
  MiniSpark(g,-143,-129-19*rest,.79*Math.Sin(pi*Ease((t-3.28)/.58)),-12);
  g.Pop();
 }
}
