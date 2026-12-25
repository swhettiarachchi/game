# Recolours and shrinks the 4K maps of the Fab operator (SpatialNeglect, CC-BY) to our winter combat uniform. Input: Downloads_Fab/Fab/operator/textures.
Add-Type -ReferencedAssemblies System.Drawing @'
using System; using System.Drawing; using System.Drawing.Imaging; using System.Drawing.Drawing2D; using System.Runtime.InteropServices;
public static class Winter {
  static float S(float a, float b, float x) { float t = Math.Max(0, Math.Min(1, (x-a)/(b-a))); return t*t*(3-2*t); }
  static byte B(float v) { return (byte)Math.Max(0, Math.Min(255, v)); }
  // boxes: x0,y0,x1,y1 on 1100: words and stickers, filled with the mean of their border
  public static void Go(string from, string to, int size, string kind, int[][] boxes) {
    using (var big = new Bitmap(from)) using (var s = new Bitmap(size, size, PixelFormat.Format32bppArgb)) {
      using (var g = Graphics.FromImage(s)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.Half; g.CompositingMode = CompositingMode.SourceCopy;
        var a = new ImageAttributes(); a.SetWrapMode(WrapMode.TileFlipXY); g.DrawImage(big, new Rectangle(0,0,size,size), 0,0,big.Width,big.Height, GraphicsUnit.Pixel, a); }
      var d = s.LockBits(new Rectangle(0,0,size,size), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb); var p = new byte[size*size*4]; Marshal.Copy(d.Scan0,p,0,p.Length);
      float k = size / 1100f;
      if (boxes != null && kind != "plain") foreach (var m in boxes) { int x0=(int)(m[0]*k),y0=(int)(m[1]*k),x1=(int)(m[2]*k),y1=(int)(m[3]*k); long[] sum=new long[3]; int n=0;
        for (int y=y0;y<y1;y++) for (int x=x0;x<x1;x++) if (x==x0||y==y0||x==x1-1||y==y1-1) { int i=(y*size+x)*4; for (int c=0;c<3;c++) sum[c]+=p[i+c]; n++; }
        for (int y=y0;y<y1;y++) for (int x=x0;x<x1;x++) { int i=(y*size+x)*4; for (int c=0;c<3;c++) p[i+c]=(byte)(sum[c]/n); } }
      for (int y=0;y<size;y++) for (int x=0;x<size;x++) { int i=(y*size+x)*4; float b=p[i], gr=p[i+1], r=p[i+2], u=x/k, v=y/k, l=0.3f*r+0.59f*gr+0.11f*b, sat=Math.Max(r,Math.Max(gr,b))-Math.Min(r,Math.Min(gr,b));
        if (kind=="mask" || kind=="cloth") { p[i]=0; p[i+1]=B(r); p[i+2]=kind=="cloth" ? (byte)0 : B(b); p[i+3]=B(255-gr); continue; }
        p[i+3]=255; if (kind=="plain") continue;
        if (kind=="body") {
          bool boot = u>890 && v>795, glove = u>310 && u<560 && v>275 && v<475 && !(u<372 && v<322);
          float camo = boot||glove ? 0 : S(9,22,sat);
          // winter pattern: light greys with a cold hue, dark spots stay dark grey
          float w = 62 + S(28,105,l)*128, dark = boot ? l*0.62f+6 : glove ? l*0.85f+4 : l*1.35f+8;
          float o = dark*(1-camo)+w*camo; r=o*0.975f; gr=o*1.0f; b=o*1.04f;
        } else {
          bool skin = u>585 && v<545 && !(u<632 && v>335), cloth = u<440 && v<545 && !(u>345 && v>225);
          if (skin) { // less orange, cold red nose and cheeks
            float nose = (float)Math.Exp(-(Math.Pow((u-985)/55,2)+Math.Pow((v-300)/45,2))), ch = (float)(Math.Exp(-(Math.Pow((u-945)/75,2)+Math.Pow((v-165)/60,2)))+Math.Exp(-(Math.Pow((u-945)/75,2)+Math.Pow((v-435)/60,2))));
            if (u<745) { nose=ch=0; }
            float red = Math.Min(1, nose*0.9f+ch*0.6f); float q=0.16f; r=r*(1-q)+l*q; gr=gr*(1-q)+l*q; b=b*(1-q)+l*q*1.06f; gr*=1-0.11f*red; b*=1-0.07f*red;
          } else if (cloth) { r=l*1.30f+4; gr=l*1.32f+4; b=l*1.38f+5; }
          else { bool shell = u>540 && u<855 && v>525 && v<785; bool lens = b>r+12; if (!lens) { float o = shell ? 70+l*1.05f : l*0.82f+8; float keep=0.10f; r=o*(1-keep)*0.98f+r*keep; gr=o*(1-keep)+gr*keep; b=o*(1-keep)*1.03f+b*keep; } }
        }
        p[i]=B(b); p[i+1]=B(gr); p[i+2]=B(r); }
      Marshal.Copy(p,0,d.Scan0,p.Length); s.UnlockBits(d); s.Save(to, ImageFormat.Png); } } }
'@
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot; $m = "$root\Downloads_Fab\Fab\operator\textures"; $out = "$root\Downloads_Fab\Fab\operator\packed"; New-Item -ItemType Directory -Force $out | Out-Null
$words = [int[][]]@(@(594,508,628,542), @(712,762,808,825), @(252,724,346,780))
foreach ($s in @(@('Body','body',2048), @('HeadGear','head',2048))) {
  [Winter]::Go("$m\$($s[0]).001_baseColor.png", "$out\$($s[0]) colour.png", $s[2], $s[1], $(if ($s[0] -eq 'HeadGear') { $words } else { $null }))
  [Winter]::Go("$m\$($s[0]).001_normal.png", "$out\$($s[0]) relief.png", $s[2], 'plain', $null)
  [Winter]::Go("$m\$($s[0]).001_metallicRoughness.png", "$out\$($s[0]) mask.png", 1024, $(if ($s[0] -eq 'Body') { 'cloth' } else { 'mask' }), $null) # the source calls all cloth metal, which made it shine like varnished wood
 $s[0] }
