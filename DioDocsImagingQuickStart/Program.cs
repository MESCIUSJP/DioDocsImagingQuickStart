using GrapeCity.Documents.Drawing;
using GrapeCity.Documents.Imaging;
using GrapeCity.Documents.Text;
using System.Drawing;

Console.WriteLine("DioDocs for Imaging クイックスタート");

////////// 画像を読み込み、リサイズ・回転・切り抜き //////////
// 画像を読み込み
var bmp = new GcBitmap();
bmp.Load("test.jpg");

// リサイズ
var resizebmp = bmp.Resize(
    bmp.PixelWidth / 2,
    bmp.PixelHeight / 2,
    InterpolationMode.Linear);

// 90度回転
var rotate90bmp = bmp.FlipRotate(FlipRotateAction.Rotate90);

// 上下反転
var flipverticalbmp = bmp.FlipRotate(FlipRotateAction.FlipVertical);

// 左右回転
var fliphorizontalbmp = bmp.FlipRotate(FlipRotateAction.FlipHorizontal);

// 切り抜き
var cropbmp = bmp.Clip(new Rectangle(500, 500, 800, 800));

// 保存
resizebmp.SaveAsJpeg("resize.jpg");
rotate90bmp.SaveAsJpeg("rotate90.jpg");
flipverticalbmp.SaveAsJpeg("flipvertical.jpg");
fliphorizontalbmp.SaveAsJpeg("fliphorizontal.jpg");
cropbmp.SaveAsJpeg("crop.jpg");

////////// 画像を読み込み、グレースケール化・モノクロ化（二値化） //////////
// 画像を読み込み
var bmp2 = new GcBitmap();
bmp2.Load("test2.jpg");

// グレースケール化
var graybmp = bmp2.ToGrayscaleBitmap();

// モノクロ化（二値化）
var binarybmp = bmp2.ToBilevelBitmap();

// 保存
graybmp.ToGcBitmap().SaveAsTiff("gray.tif");
binarybmp.ToGcBitmap().SaveAsTiff("binary.tif");

////////// 画像を読み込み、明るさ・コントラスト・彩度を調整 //////////
// 画像を読み込み
var bmp3 = new GcBitmap();
bmp3.Load("test3.jpg");

// 明るさとコントラストを調整
bmp3.ApplyEffect(BrightnessContrastEffect.Get(30, 20));

// 彩度を調整
bmp3.ApplyEffect(SaturationEffect.Get(1.5f));

// 保存
bmp3.SaveAsPng("adjusted.png");

////////// 画像を読み込み、テキストを描画 //////////
// 画像を読み込み
var bmp4 = new GcBitmap();
bmp4.Load("test4.jpg");

// GcBitmapGraphicsを作成
var g = bmp4.CreateGraphics();

var tf = new TextFormat()
{
    FontName = "Yu Gothic",
    FontSize = 48,
    FontBold = true,
    ForeColor = Color.White
};

// テキストを描画
g.DrawString("夏はやっぱりスイカ！", tf, new PointF(500, 300));

// 保存
bmp4.SaveAsJpeg("drawtext.jpeg");

////////// 画像を読み込み、合成 //////////
// 画像を読み込み
var dstbmp = new GcBitmap();
dstbmp.Load("sea-side.png");
var srcbmp = new GcBitmap();
srcbmp.Load("kids-watermelon.png");

// 合成して保存
var tmpbmp = dstbmp.Clone();
tmpbmp.CompositeAndBlend(srcbmp, 200, 700, CompositeMode.SourceOver);
tmpbmp.SaveAsPng("source-over.png");

////////// 画像を読み込み、結合 //////////
// 画像を読み込み
var bmp5 = new GcBitmap();
bmp5.Load("strawberry.png");
var bmp6 = new GcBitmap();
bmp6.Load("peach.png");

// アルファチャンネルを無視する
bmp5.Opaque = true;
bmp6.Opaque = true;

// 結合して保存
int w = bmp5.PixelWidth;
int h = bmp5.PixelHeight;
var outBmp = new GcBitmap(w * 2, h, true);

outBmp.BitBlt(bmp5, 0, 0);
outBmp.BitBlt(bmp6, w, 0);

outBmp.SaveAsPng("combined.png");
