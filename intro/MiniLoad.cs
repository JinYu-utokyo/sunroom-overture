using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Sky {
 internal static bool UseMini;
 static BitmapSource LoadArt(string name){
  using(var f=typeof(Sky).Assembly.GetManifestResourceStream(name)){
   if(f==null)throw new FileNotFoundException(name);
   var decoder=new PngBitmapDecoder(f,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
   BitmapSource b=new FormatConvertedBitmap(decoder.Frames[0],PixelFormats.Pbgra32,null,0);b.Freeze();return b;
  }
 }
}
