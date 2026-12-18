using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace OnePointUI.Avalonia.Styling.Controls.OnePointControls.Branding;

/// <summary>
/// Pulsar 品牌标记（镂空四芒星脉冲 + 掠过星盘的轨道带 + 轨道末端卫星圆点）。
/// </summary>
/// <remarks>
/// <para>图形来自 branding/pulsar-icon.svg（OnePointUI 设计源），填充绘制而不是位图，
/// 因此任意尺寸都清晰，并随主题前景色自动换色。viewBox 0 0 64 64，
/// 控件按短边等比缩放并居中。</para>
/// <para>组件库内需要画品牌标识的地方（侧边栏品牌区、底栏品牌区、启动页）都用它，不要再各自贴图标字形 + 两行文字。</para>
/// <para>原 SVG 用两层 mask 形成「轨道带穿过星体」的编织观感；-30° 旋转与
/// 布尔切割（星体挖掉轨道带外扩 3.2px 的透镜缝）已烘焙进下面的静态路径，
/// 绘制顺序（轨道带 → 星体 → 卫星点）即可还原，不依赖 RenderTransform。
/// 与 Manager 的 ManagerPlanetTemplate 保持同一份路径数据。</para>
/// </remarks>
public class PulsarBrandMark : Control
{
    private const double ViewBoxSize = 64d;

    // 掠过星盘的轨道带（完整月牙，先画，星体叠于其上形成遮断）。
    private const string OrbitBandData =
        "F0 M43.22 17.44 L40.32 18.33 L37.28 19.46 L34.16 20.81 L29.94 22.90 L25.79 25.26 L22.79 27.15 L19.04 29.81 L16.50 31.86 L14.23 33.92 L12.30 35.97 L10.75 37.97 L9.96 39.27 L9.64 39.91 L9.17 41.14 L9.03 41.74 L8.92 42.90 L9.06 43.99 L9.24 44.50 L9.79 45.46 L10.58 46.26 L11.57 46.87 L12.76 47.32 L14.12 47.58 L15.64 47.68 L17.30 47.61 L20.04 47.20 L21.99 46.73 L25.08 45.72 L27.23 44.86 L29.42 43.85 L31.64 42.69 L33.89 41.38 L36.13 39.93 L38.35 38.34 L40.54 36.61 L42.69 34.75 L44.77 32.76 L47.74 29.53 L49.59 27.22 L50.47 26.02 L52.14 23.52 L52.92 22.23 L51.17 24.51 L48.36 27.74 L45.38 30.75 L42.25 33.52 L39.04 36.05 L35.79 38.32 L32.55 40.32 L29.36 42.05 L26.26 43.48 L24.28 44.27 L22.37 44.93 L20.56 45.44 L18.85 45.81 L16.52 46.09 L15.14 46.08 L13.91 45.92 L12.86 45.61 L12.40 45.39 L11.62 44.83 L11.30 44.48 L11.04 44.10 L10.70 43.24 L10.61 42.31 L10.66 41.81 L10.91 40.77 L11.39 39.66 L12.46 37.91 L13.41 36.68 L15.13 34.79 L17.18 32.85 L19.50 30.89 L22.05 28.94 L24.79 27.02 L27.65 25.16 L31.60 22.83 L34.59 21.23 L37.55 19.77 L40.45 18.50 Z";

    // 星体：even-odd 镂空中心圆孔，已挖出轨道带外扩透镜缝。
    private const string PulseStarData =
        "F0 M18.50 8.62 L20.41 13.13 L21.36 15.69 L22.18 18.12 L22.86 20.44 L23.39 22.64 L23.79 24.73 L24.05 26.69 L24.14 27.94 L24.17 29.13 L24.10 30.82 L23.89 32.40 L23.54 33.85 L23.05 35.19 L22.42 36.41 L21.65 37.51 L20.74 38.50 L22.05 38.20 L22.94 38.11 L24.30 38.11 L25.23 38.22 L26.64 38.52 L27.60 38.82 L28.58 39.21 L30.01 39.90 L32.80 38.32 L34.91 36.98 L37.03 35.53 L39.88 33.38 L40.02 32.12 L40.21 31.11 L40.61 29.69 L40.95 28.81 L41.58 27.59 L42.08 26.84 L42.64 26.14 L43.26 25.50 L41.95 25.80 L40.61 25.91 L39.24 25.85 L38.30 25.70 L36.88 25.34 L35.91 25.00 L34.43 24.33 L32.92 23.49 L31.38 22.46 L29.81 21.25 L28.20 19.87 L26.01 17.74 L24.33 15.94 L22.04 13.25 L20.29 11.02 Z M35.79 30.71 L35.97 31.48 L35.99 32.26 L35.86 33.04 L35.59 33.77 L35.17 34.44 L34.64 35.01 L34.00 35.46 L33.29 35.79 L32.52 35.97 L31.74 35.99 L30.96 35.86 L30.23 35.59 L29.56 35.17 L28.99 34.64 L28.54 34.00 L28.21 33.29 L28.03 32.52 L28.01 31.74 L28.14 30.96 L28.41 30.23 L28.83 29.56 L29.36 28.99 L30.00 28.54 L30.71 28.21 L31.48 28.03 L32.26 28.01 L33.04 28.14 L33.77 28.41 L34.44 28.83 L35.01 29.36 L35.46 30.00 Z M34.41 42.93 L35.80 44.13 L37.44 45.70 L39.11 47.44 L40.24 48.71 L42.54 51.47 L45.50 55.38 L43.59 50.87 L42.64 48.31 L42.08 46.67 L41.35 44.32 L40.95 42.81 L40.46 40.65 L40.16 38.97 L37.04 41.24 Z";

    // 轨道末端卫星圆点。
    private const string SatelliteDotData =
        "F0 M55.11 14.04 L54.77 13.56 L54.34 13.16 L53.84 12.85 L53.29 12.64 L52.71 12.54 L52.13 12.56 L51.55 12.70 L51.02 12.94 L50.54 13.28 L50.14 13.71 L49.83 14.21 L49.62 14.76 L49.52 15.34 L49.54 15.93 L49.68 16.50 L49.92 17.04 L50.26 17.51 L50.69 17.92 L51.19 18.23 L51.74 18.43 L52.32 18.53 L52.91 18.51 L53.48 18.38 L54.02 18.13 L54.49 17.79 L54.90 17.36 L55.21 16.86 L55.41 16.31 L55.51 15.73 L55.49 15.14 L55.36 14.57 Z";

    private static readonly Geometry OrbitBand = StreamGeometry.Parse(OrbitBandData);
    private static readonly Geometry PulseStar = StreamGeometry.Parse(PulseStarData);
    private static readonly Geometry SatelliteDot = StreamGeometry.Parse(SatelliteDotData);

    public static readonly StyledProperty<IBrush?> MarkBrushProperty =
        AvaloniaProperty.Register<PulsarBrandMark, IBrush?>(nameof(MarkBrush));

    static PulsarBrandMark()
    {
        AffectsRender<PulsarBrandMark>(MarkBrushProperty);
    }

    /// <summary>标记填充画刷。默认由样式绑定到主题前景色。</summary>
    public IBrush? MarkBrush
    {
        get => GetValue(MarkBrushProperty);
        set => SetValue(MarkBrushProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var size = Bounds.Size;
        var extent = Math.Min(size.Width, size.Height);
        var brush = MarkBrush;
        if (brush is null || extent <= 0 || !double.IsFinite(extent))
        {
            return;
        }

        var scale = extent / ViewBoxSize;
        var offsetX = (size.Width - extent) / 2d;
        var offsetY = (size.Height - extent) / 2d;
        using var viewBox = context.PushTransform(
            Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(offsetX, offsetY));

        context.DrawGeometry(brush, null, OrbitBand);
        context.DrawGeometry(brush, null, PulseStar);
        context.DrawGeometry(brush, null, SatelliteDot);
    }
}
