// Original illustration for the installer. Runs at build time only.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;

internal static class Harbour
{
    const int Width=960, Height=172, Horizon=127;
    static Graphics g;
    static readonly Color Ink=Hex(0x071824), Dark=Hex(0x0C2732), Teal=Hex(0x21818A),
        Gold=Hex(0xF5C47D), Light=Hex(0xFFEBB8), Surf=Hex(0x77C0BA);
    static readonly Random random=new Random(40390);
    static float R(float start,float end) {return (float)(start+(end-start)*random.NextDouble());}
    static float Sin(double x){return (float)Math.Sin(x);}
    static float Cos(double x){return (float)Math.Cos(x);}
    static Color Hex(int v) {return Color.FromArgb(255,(v>>16)&255,(v>>8)&255,v&255);}
    static Color A(Color c,int alpha) {return Color.FromArgb(alpha,c);}
    static void Line(Color c,float w,float x,float y,float a,float b)
    {
        using(var p=new Pen(c,w))g.DrawLine(p,x,y,a,b);
    }
    static void Circle(Color c,float x,float y,float radius,float stroke=0)
    {
        if(stroke>0) {using(var p=new Pen(c,stroke))g.DrawEllipse(p,x-radius,y-radius,2*radius,2*radius);}
        else using(var b=new SolidBrush(c))g.FillEllipse(b,x-radius,y-radius,radius*2,radius*2);
    }
    static void Shape(Color c,params float[] coords)
    {
        var points=new PointF[coords.Length/2];
        for(int i=0;i<points.Length;i++)points[i]=new PointF(coords[i*2],coords[i*2+1]);
        using(var b=new SolidBrush(c)) g.FillPolygon(b,points);
    }
    static void Wash(Rectangle area,float angle,Color[] colors,params float[] stops)
    {
        using(var b=new LinearGradientBrush(area,colors[0],colors[colors.Length-1],angle)){
            b.InterpolationColors=new ColorBlend{Colors=colors,Positions=stops};
            g.FillRectangle(b,area);
        }
    }
    static void Sky()
    {
        Wash(new Rectangle(0,-1,Width,Height+2),90,new[]{Hex(0x172F45),Hex(0x476475),Hex(0xDB9260),
            Hex(0xFAAC66),Teal},0,.29f,.605f,.77f,1);
        using(var p=new GraphicsPath()){
            p.AddEllipse(413,-120,652,448);
            using(var b=new PathGradientBrush(p)){
                b.CenterColor=Hex(0xFFDE9A);
                b.SurroundColors=new[]{A(Gold,0)};
                g.FillPath(b,p);
            }
        }
        // Light cloud banks and horizontal cuts in the setting sun.
        for(int i=0;i<64;i++){
            float x=R(385,1010),y=R(-8,108),span=R(16,123),h=R(.9f,10);
            if(x>665 && x<788 && y<47)continue;
            var shade=y<57?Hex(0x1D374D):Hex(0xA45445);
            int alpha=(int)R(15,64);
            for(int j=0;j<4;j++){
                float sx=x+R(-span*.5f,span*.5f), sy=y+R(-h,h/2),cw=span*R(.25f,.9f);
                Shape(A(shade,alpha),sx-cw,sy,sx-cw*.3f,sy-h*.35f,sx,sy-h,sx+cw*.6f,sy-h*.22f,sx+cw,sy);
                Line(A(Gold,alpha+10),.4f,sx-cw*.8f,sy+.3f,sx+cw*.67f,sy+.3f);
            }
        }
        for(int i=0;i<22;i++)Circle(A(Hex(0xffcb76),7),739,96,55+i*2.7f);
        Circle(Hex(0xffe1a3),739,96,53);
        Circle(A(Light,178),739,96,51.9f);
        for(int j=0;j<15;j++){
            float y=R(59,127),x=R(575,842);
            Line(A(Hex(0xffba70),111),R(.25f,1.8f),x,y,x+R(15,160),y);
        }
        for(int j=0;j<92;j++){
            float x=R(440,936),y=R(4,48);
            Circle(A(Light,(int)R(85,180)),x,y,R(.15f,.56f));
        }
    }
    static void Ridge(Color color,float ground,float left,float right,float peak,float height,float phase)
    {
        using(var path=new GraphicsPath()){
            path.StartFigure();
            float prev=ground;
            for(float x=left;x<right;x+=1.1f){
                float scale=Math.Max(0,Math.Min(1,x<peak?(x-left)/(peak-left):(right-x)/(right-peak)));
                float y=ground-height*scale*(.89f+Sin(x*.061+phase)*.14f+Sin(x*.175+phase)*.068f)
                    -scale*(R(-2.2f,2.2f)+Sin(x*.4+phase)*1.8f);
                path.AddLine(x-1.1f,prev,x,y);
                prev=y;
            }
            path.AddLine(right,ground+3,left,ground+3);
            path.CloseFigure();using(var b=new SolidBrush(color))g.FillPath(b,path);
        }
    }
    static void Palm(float x,float y,float h,float lean,Color c)
    {
        var state=g.Save();
        g.TranslateTransform(x,y);g.ScaleTransform(h/72,h/72);
        using(var trunk=new GraphicsPath()){
            trunk.AddBezier(-2.2f,0,-1,-31,lean*.48f,-58,lean,-73);
            trunk.AddBezier(lean+1.6f,-73,lean*.48f+2.6f,-56,2,-31,2.8f,0);
            trunk.CloseFigure();using(var b=new SolidBrush(c))g.FillPath(b,trunk);
        }
        g.TranslateTransform(lean,-72);
        for(int d=-1;d<2;d+=2){
            for(int arm=0;arm<6;arm++){
                float h1=R(10,18)+arm*3.1f;
                float s=R(29,42)-Math.Abs(arm-2)*5;
                float lastX=0,lastY=0;
                for(int k=1;k<=25;k++){
                    float t=k/25f;
                    float a=d*s*t,b=(-h1*4*t*(1-t)*.65f)+(19-arm*7.7f)*t;
                    Line(c,1.6f-1.34f*t,lastX,lastY,a,b);
                    float feather=(.6f+Sin(t*Math.PI))*R(2,5);
                    Shape(c,a,b,a+d*(feather*1.3f),b+feather*1.68f,a+d*1.7f,b+.35f);
                    Shape(c,a,b,a+d*feather,b-feather*.33f,a+d*.9f,b+.8f);
                    lastX=a;lastY=b;
                }
            }
        }
        Circle(c,0,1.6f,3.8f);g.Restore(state);
    }
    static void Land()
    {
        Ridge(Hex(0xAC7562),125,420,710,601,52,1);
        Ridge(Hex(0xa67261),128,772,999,890,53,2);
        Ridge(Hex(0x6E6865),128,382,668,554,75,3);
        Ridge(Hex(0x56606A),127,797,1020,915,72,8);
        Ridge(Hex(0x294355),130,320,631,482,70,2);
        Ridge(Hex(0x1f4048),130,818,990,907,46,19);
        for(int i=0;i<14;i++){
            float x=R(564,623);Palm(x,128,R(6,15)*(630-x)*.019f,R(-10,14),Hex(0x25424b));
        }
        for(int i=0;i<9;i++){
            float x=R(817,884);Palm(x,128,R(4,14)*(x-815)*.022f,R(-11,6),Hex(0x203e46));
        }
    }
    static void Ocean()
    {
        Wash(new Rectangle(0,Horizon,Width,Height-Horizon+1),90,
            new[]{Hex(0x9E9B7F),Hex(0x39727B),Hex(0x1C505C),Hex(0x0A2637)},0,.135f,.48f,1);
        for(int i=0;i<1200;i++){
            float x=R(400,953),y=R(Horizon,Height);
            float w=R(3,25)*(1+(y-Horizon)*.026f),h=R(.16f,.56f)*(1+(y-Horizon)*.018f);
            Line(A(i%4==0?Surf:Dark,(int)R(30,126)),h,x,y,x+w,y+R(-1,1));
        }
        for(int i=0;i<344;i++){
            float y=R(Horizon,Height),r=R(-1,1)*R(18,99);
            float x=738+r*(.9f+.014f*(y-Horizon));
            Line(A(i%3==0?Light:Gold,(int)R(35,179)),R(.23f,.95f),x,y,x+R(2,24),y);
        }
        for(int i=0;i<40;i++){
            float y=R(133,160),x=R(665,785);
            Line(A(Dark,(int)R(46,189)),R(.36f,1.3f),x,y,x+R(2,27),y);
        }
    }
    static void Canvas(float x,float y,float width,float height)
    {
        float l=x-width*.46f,r=x+width*.54f;
        Line(Ink,1.05f,l-3,y+.45f,r+2,y-2.2f);
        using(var path=new GraphicsPath()){
            path.AddBezier(l,y,l+width*.24f,y+2,r-width*.28f,y+1,r,y-2);
            path.AddBezier(r,y-2,r-2,y+5,r+4,y+height*.48f,r-2,y+height);
            path.AddBezier(r-2,y+height,x+2,y+height-5,x-8,y+height-3,l-4,y+height+1);
            path.AddBezier(l-4,y+height+1,l-2,y+height*.58f,l-5,y+height*.51f,l,y);
            using(var b=new LinearGradientBrush(new PointF(l,y+2),new PointF(r,y+height),Hex(0x102630),Ink))
                g.FillPath(b,path);
            using(var p=new Pen(Ink,.6f))g.DrawPath(p,path);
        }
        for(int i=1;i<6;i++){
            float a=l+width*i/6;
            using(var p=new Pen(A(Gold,i==5?70:33),.32f))
                g.DrawBezier(p,a,y+1,a-3,y+height*.32f,a+1,y+height*.7f,a-3,y+height-3);
        }
        using(var p=new Pen(A(Gold,146),.47f))
            g.DrawBezier(p,r-.3f,y-1,r-2,y+4,r+3.1f,y+height*.58f,r-1.6f,y+height-1);
    }
    static void Mast(float x,float top,float bottom,float span,int rows)
    {
        Line(Ink,1.58f,x,top,x,bottom);
        Line(A(Light,128),.29f,x+.78f,top,x+.78f,bottom);
        float start=top+11,dy=(bottom-start-3)/rows;
        for(int k=0;k<rows;k++){
            float w=span*(.57f+.43f*k/(rows-1));
            float y=start+dy*k;
            Line(Ink,.55f,x,y-7,x-w*.49f,y+.3f);Line(Ink,.49f,x,y-7,x+w*.55f,y-2);
            Line(Ink,.42f,x-w*.46f,y,x+1,bottom+1);
            Line(Ink,.42f,x+w*.54f,y-2,x+7,bottom);
            Canvas(x,y,w,dy-1.2f);
        }
        Shape(Ink,x-3,top+8,x+4,top+8,x+3,top+10,x-2,top+10);
        Circle(Ink,x,top,1);
        Shape(Ink,x,top+.4f,x-8,top-1.4f,x-18,top+1,x-25,top-1.8f,
            x-21,top+3,x-26,top+5.4f,x-15,top+6,x-7,top+4,x,top+6);
    }
    static void Ship(float x,float y,float scale)
    {
        var st=g.Save(); g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);g.RotateTransform(-3);
        // Stern at left, bowsprit at right. Rigging behind the sails.
        Line(Ink,1.35f,49,-18,98,-42);
        Line(Ink,.6f,-66,-30,-44,-75);Line(Ink,.74f,-72,-23,-4,-112);
        Line(Ink,.69f,-4,-112,42,-86);Line(Ink,.55f,-4,-111,53,-15);
        Line(Ink,.61f,42,-87,96,-41);Line(Ink,.77f,42,-80,80,-28);
        Line(Ink,.5f,-4,-98,-44,-72);Line(Ink,.7f,44,-49,74,-12);
        for(int k=0;k<4;k++){
            float off=k*3.1f;
            Line(Ink,.5f,-16-off,-17,-4,-88);Line(Ink,.55f,31-off,-15,42,-67);
        }
        for(int k=1;k<16;k++){
            float t=k/16f;Line(Ink,.32f,-4-21*t,-88+71*t,-4-12*t,-88+71*t);
        }
        Shape(Ink,66,-61,64,-40,91,-43);Shape(Ink,65,-37,78,-32,61,-22);
        Shape(Ink,-59,-58,-77,-36,-60,-34);
        Mast(-46,-71,-25,30,2);Mast(-4,-112,-19,47,3);Mast(40,-88,-17,34,3);
        Shape(Ink,-76,-34,-48,-32,-43,-26,-29,-26,-23,-20,32,-20,41,-24,67,-24,83,-34,71,-16,
            54,-4,40,0,-52,0,-65,-9);
        Line(Ink,2,-79,-35,-48,-32);
        Line(Ink,.7f,-30,-26,45,-23);
        for(int k=-27;k<47;k+=4)Line(Ink,.77f,k,-25,k,-19);
        for(int k=-58;k<=52;k+=9)Circle(Gold,k,-11+k*.016f,.89f);
        for(int k=-69;k<=-51;k+=4)Line(A(Gold,164),1.4f,k,-29,k+.55f,-25);
        using(var p=new Pen(A(Gold,157),.58f))g.DrawBezier(p,-70,-20,-34,-14,44,-10,72,-22);
        g.Restore(st);
    }
    static void Shore()
    {
        Ridge(Dark,148,848,994,954,32,1);
        Palm(934,148,84,-19,Ink);Palm(919,145,60,-31,Ink);
        Palm(963,139,92,4,Ink);Palm(886,153,36,-15,Ink);
        Ridge(Ink,171,820,1035,961,43,22);
        Shape(Ink,778,172,874,155,898,149,931,145,957,141,965,162,962,174);
        Ridge(Ink,157,353,556,486,43,8);
        Palm(490,146,69,27,Dark);Palm(513,156,52,30,Dark);
        for(int i=0;i<8;i++){
            float x=R(571,682),y=R(38,71),w=R(2.6f,6.3f);
            using(var p=new Pen(Ink,.8f)){
                g.DrawBezier(p,x-w,y-w*.24f,x-w*.7f,y-w*.55f,x-.68f,y,x,y+1.17f);
                g.DrawBezier(p,x,y+1.17f,x+1,y-.42f*w,x+2.7f,y-w*.55f,x+w,y-w*.62f);
            }
        }
        for(int i=0;i<65;i++){
            float x=R(656,817);float y=136-(x-735)*.05f+R(-2.2f,2.1f);
            Line(A(i%2==0?Ink:Light,185),R(.25f,.76f),x,y,x+R(2,13),y);
        }
    }
    static void Chart()
    {
        Color deep=Hex(0x0B2130);
        Wash(new Rectangle(-1,-1,Width+2,Height+2),0,new[]{deep,deep,A(deep,248),A(deep,125),A(deep,0),A(deep,0)},
            0,.27f,.40f,.54f,.704f,1);
        for(int x=-80;x<580;x+=48)Line(A(Surf,15),.62f,x,0,x+47,Height);
        for(int y=-180;y<360;y+=52)Line(A(Surf,15),.62f,0,y,534,y-135);
        for(int j=0;j<20;j++){
            float a=j*(float)Math.PI*.1f;
            Line(A(Gold,23),.53f,366,87,366+360*Cos(a),87+360*Sin(a));
        }
        // Part of a compass rose, etched into the chart.
        float mx=474,my=72;
        for(int i=0;i<4;i++)Circle(A(Surf,46),mx,my,80+i*3,.46f);
        for(int i=0;i<96;i++){
            double a=2*Math.PI*i/96;
            float radius=i%6==0?75:82;
            Line(A(Gold,48),.55f,mx+radius*Cos(a),my+radius*Sin(a),mx+87*Cos(a),my+87*Sin(a));
        }
        for(int i=0;i<16;i++){
            double a=2*Math.PI*i/16-.18;
            float r=i%4==0?103:i%2==0?71:48;
            float dx=mx+r*Cos(a),dy=my+r*Sin(a);
            Shape(A(Gold,33),mx,my,dx,dy,mx+18*Cos(a+.36),my+18*Sin(a+.36));
            Line(A(Gold,57),.48f,dx,dy,mx+18*Cos(a-.36),my+18*Sin(a-.36));
            Line(A(Gold,50),.45f,dx,dy,mx,my);
        }
        Circle(deep,mx,my,6);Circle(A(Gold,80),mx,my,6,.64f);
        for(int side=0;side<2;side++)for(int k=0;k<13;k++){
            PointF[] pts=new PointF[100];
            for(int j=0;j<pts.Length;j++){
                double a=j*.025;
                float r=59+3.1f*k+11*Cos(a*4+.08*k)+10*Sin(a*7)+4*Sin(17*a+.11*k)+2*Sin(29*a);
                pts[j]=new PointF(side==0?r*Cos(a)-22:302+r*Cos(a),side==0?r*Sin(a)-29:Height+62-r*Sin(a)*.95f);
            }
            using(var pen=new Pen(A(Surf,k==0?67:26),.64f))g.DrawLines(pen,pts);
        }
        Wash(new Rectangle(0,-1,Width,Height+2),90,new[]{A(Ink,142),A(Ink,12),A(Ink,0),A(Ink,0),A(Ink,116)},0,.25f,.44f,.71f,1);
    }
    static void Emblem()
    {
        g.TranslateTransform(128,128);
        Circle(Ink,0,0,118); Circle(Gold,0,0,115,5);
        var state=g.Save();
        using(var path=new GraphicsPath()){
            path.AddEllipse(-102,-102,204,204);g.SetClip(path);
            Wash(new Rectangle(-105,-105,210,210),90,new[]{Light,Gold,Hex(0xE98C47)},0,.6f,1);
            Ship(-6,55,1.15f);
            for(int i=0;i<5;i++){
                for(float x=-111;x<110;x+=.5f){
                    float y=51+4.4f*Sin(.096*x+i*.55)+i*14;
                    Line(Ink,1.5f,x,y,x,y+14);
                }
                using(var p=new Pen(i%2==0?Surf:Hex(0x319994),2.6f)){
                    PointF[] wave=new PointF[224]; for(int k=0;k<wave.Length;k++)wave[k]=new PointF(k-112,55+4.4f*Sin(.096*(k-112)+i*.55)+i*14);
                    g.DrawLines(p,wave);
                }
            }
        }
        g.Restore(state);
        for(int i=0;i<4;i++){Shape(Gold,-8,-112,0,-128,8,-112,0,-99); g.RotateTransform(90);}
    }
    static void Art(string output,bool icon)
    {
        int w=icon?256:Width*2,h=icon?256:Height*2;
        using(var big=new Bitmap(w*2,h*2,PixelFormat.Format32bppArgb)){
            using(g=Graphics.FromImage(big)){
                g.ScaleTransform(icon?2:4,icon?2:4);
                g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                if(icon)Emblem();
                else {Sky();Land();Ocean();Ship(734,136,.95f);Shore();Chart();}
            }
            using(var target=new Bitmap(w,h,PixelFormat.Format32bppArgb)){
                using(var a=Graphics.FromImage(target)){
                    a.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    a.DrawImage(big,new Rectangle(0,0,w,h),new Rectangle(0,0,big.Width,big.Height),GraphicsUnit.Pixel);
                }
                if(icon){WriteIcon(target,output);return;}
                var bits=target.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
                byte[] pix=new byte[bits.Stride*h];Marshal.Copy(bits.Scan0,pix,0,pix.Length);
                for(int i=0;i<pix.Length;i+=4){
                    int delta=random.Next(-4,5);
                    for(int c=0;c<3;c++)pix[i+c]=(byte)Math.Max(0,Math.Min(255,pix[i+c]+delta));
                    pix[i+3]=255;
                }
                Marshal.Copy(pix,0,bits.Scan0,pix.Length);target.UnlockBits(bits);
                target.Save(output,ImageFormat.Png);
            }
        }
    }
    static void WriteIcon(Bitmap source,string output)
    {
        int[] sizes={16,20,24,32,40,48,64,96,128,256};
        var images=new List<byte[]>();
        foreach(int size in sizes){
            using(var bmp=new Bitmap(size,size,PixelFormat.Format32bppArgb))
            using(var a=Graphics.FromImage(bmp))
            using(var stream=new MemoryStream()){
                a.InterpolationMode=InterpolationMode.HighQualityBicubic;
                a.PixelOffsetMode=PixelOffsetMode.HighQuality;
                a.DrawImage(source,new Rectangle(0,0,size,size),new Rectangle(0,0,256,256),GraphicsUnit.Pixel);
                bmp.Save(stream,ImageFormat.Png);images.Add(stream.ToArray());
            }
        }
        using(var writer=new BinaryWriter(File.Create(output))){
            writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)sizes.Length);
            int offset=6+sizes.Length*16;
            for(int i=0;i<sizes.Length;i++){
                writer.Write((byte)sizes[i]);writer.Write((byte)sizes[i]);writer.Write((ushort)0);
                writer.Write((ushort)1);writer.Write((ushort)32);writer.Write(images[i].Length);writer.Write(offset);
                offset+=images[i].Length;
            }
            foreach(var bytes in images)writer.Write(bytes);
        }
    }
    static void Main(string[] args)
    {
        Art(args[0],false);Art(args[1],true);
    }
}
