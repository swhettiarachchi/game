# Shrinks the 4K maps of the Fab soldier and packs shade, shine and metal into one mask. Run once after unpacking pbr_textures.zip into Downloads_Fab/Fab/soldier/maps.
Add-Type -ReferencedAssemblies System.Drawing @'
using System; using System.Drawing; using System.Drawing.Imaging; using System.Drawing.Drawing2D; using System.Runtime.InteropServices;
public static class Pack {
  public static void Go(string from, string to, int size, string kind, int[][] marks) {
    using (var big = new Bitmap(from)) using (var s = new Bitmap(size, size, PixelFormat.Format32bppArgb)) {
      using (var g = Graphics.FromImage(s)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.Half; g.CompositingMode = CompositingMode.SourceCopy;
        var a = new ImageAttributes(); a.SetWrapMode(WrapMode.TileFlipXY); g.DrawImage(big, new Rectangle(0,0,size,size), 0,0,big.Width,big.Height, GraphicsUnit.Pixel, a); }
      var d = s.LockBits(new Rectangle(0,0,size,size), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb); var p = new byte[size*size*4]; Marshal.Copy(d.Scan0,p,0,p.Length);
      for (int i=0;i<p.Length;i+=4) { byte b=p[i],gr=p[i+1],r=p[i+2];
        if (kind=="mask") { p[i]=0; p[i+1]=r; p[i+2]=b; p[i+3]=(byte)(255-gr); } else { p[i+3]=255; if (kind=="flip") p[i+1]=(byte)(255-gr); } }
      // Words, logos and brand stitches: covered with the clean rows just above them, mirrored. Marks are measured on 2048.
      if (marks != null) { var q = (byte[])p.Clone(); float k = size / 2048f;
        foreach (var m in marks) { int x0=(int)(m[0]*k), y0=(int)(m[1]*k), x1=(int)(m[2]*k), y1=(int)(m[3]*k), a0=(int)(m[4]*k), n=Math.Max(2,(int)(m[5]*k)-a0);
          for (int y=y0;y<y1;y++) { int left = x0 + (int)((y-y0)*m[6]/100f); int t=(y1-1-y)%(2*n); int row = a0 + (t<n ? t : 2*n-1-t);
            for (int x=left;x<x1;x++) { float edge = Math.Min(1f, Math.Min(Math.Min(x-left, x1-1-x), Math.Min(y-y0, y1-1-y)) / (5f*k));
              int i=(y*size+x)*4, j=(row*size+x)*4; for (int c=0;c<4;c++) p[i+c]=(byte)(q[i+c]*(1-edge)+q[j+c]*edge); } } } }
      Marshal.Copy(p,0,d.Scan0,p.Length); s.UnlockBits(d); s.Save(to, ImageFormat.Png); } } }
'@
$root = Split-Path $PSScriptRoot; $m = "$root\Downloads_Fab\Fab\soldier\maps\PBR_Textures"; $out = "$root\unity\Assets\_Game\Art\Scans\fighter"
$sets = @(
 @('Arms','Arms\T_Quantum_Basemesh_Arms_BaseColor.1003','Arms\T_Quantum_Basemesh_Arms_Normal.1003','Arms\T_Quantum_Basemesh_Arms_OcclusionRoughnessMetallic.1003',2048,'flip'),
 @('Head','Body\T_Head_BaseColor','Body\T_Head_Unity_Normal','Body\T_Head_OcclusionRoughnessMetallic',2048,'plain'),
 @('Eyeball','Body\T_Eyeball_BaseColor','Body\T_Eyeball_Unity_Normal','Body\T_Eyeball_OcclusionRoughnessMetallic',256,'plain'),
 @('Vest','Bulletproof\T_Bulletproof_Bege_BaseColor','Bulletproof\T_Bulletproof_Light_Unity_Normal','Bulletproof\T_Bulletproof_Light_OcclusionRoughnessMetallic',2048,'plain'),
 @('Cap','Cap\T_Cap_Bege_BaseColor','Cap\T_Cap_Unity_Normal','Cap\T_Cap_OcclusionRoughnessMetallic',1024,'plain'),
 @('Pouches','Drops\T_Drops_Tactical_Bege_BaseColor','Drops\T_Drops_Tactical_Unity_Normal','Drops\T_Drops_Tactical_OcclusionRoughnessMetallic',1024,'plain'),
 @('Holster','Holdster_Hard\M_Holster_Hard_Bege_BaseColor','Holdster_Hard\M_Holster_Hard_Unity_Normal','Holdster_Hard\M_Holster_Hard_OcclusionRoughnessMetallic',1024,'plain'),
 @('Trousers','Jeans\T_Jeans_Bege_BaseColor','Jeans\T_Jeans_Unity_Normal','Jeans\T_Jeans_OcclusionRoughnessMetallic',2048,'plain'),
 @('Shirt','Shirt_RolledUp\T_Shirt_RolledUp_Blue_BaseColor','Shirt_RolledUp\T_Shirt_RolledUp_Unity_Normal','Shirt_RolledUp\T_Shirt_RolledUp_OcclusionRoughnessMetallic',2048,'plain'),
 @('Pistol','Weapon\Pistol_BaseColor','Weapon\Pistol_Unity_Normal','Weapon\Pistol_OcclusionRoughnessMetallic',512,'plain'),
 @('Rifle','Weapon\Rifle_Olive_BaseColor','Weapon\Rifle_Olive_Unity_Normal','Weapon\Rifle_Olive_OcclusionRoughnessMetallic',2048,'plain'))
$clean = @{ 'Rifle' = [int[][]]@(@(998,1794,1222,1972,1788,1796,14), @(1548,408,1590,502,345,404,0)); 'Trousers' = [int[][]]@(@(78,722,250,798,692,720,0), @(608,738,788,798,706,736,0)) }
$ErrorActionPreference = "Stop"
foreach ($s in $sets) {
  [Pack]::Go("$m\$($s[1]).png", "$out\$($s[0]) colour.png", $s[4], 'plain', $clean[$s[0]]); [Pack]::Go("$m\$($s[2]).png", "$out\$($s[0]) relief.png", $s[4], $s[5], $clean[$s[0]]); [Pack]::Go("$m\$($s[3]).png", "$out\$($s[0]) mask.png", [Math]::Min($s[4],1024), 'mask', $clean[$s[0]]); $s[0] }
