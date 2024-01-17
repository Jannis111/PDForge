using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using SkiaSharp;

namespace PDForgeAPI.Utility;

public class Placeholders
{
    public static readonly Random Random = new Random();

    public static string LoremIpsum = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis sed dui et sapien egestas consequat. Nulla facilisi. Phasellus at risus est. Morbi vestibulum, libero eu maximus rhoncus, arcu libero varius nibh, quis feugiat lorem nulla non libero. Aenean magna justo, congue at ultrices nec, tempus vel nulla. Suspendisse pulvinar placerat feugiat. Aliquam egestas cursus odio, non sollicitudin nibh. Morbi imperdiet mollis mattis. Morbi velit dolor, egestas nec neque vel, accumsan tincidunt orci. In odio mi, aliquet id magna eu, gravida dapibus nunc. ";


    public static byte[] Image => CreateImage(100, 100);

    

    private static readonly string[] BackgroundColors =
        {
            Colors.Red.Lighten3,
            Colors.Pink.Lighten3,
            Colors.Purple.Lighten3,
            Colors.DeepPurple.Lighten3,
            Colors.Indigo.Lighten3,
            Colors.Blue.Lighten3,
            Colors.LightBlue.Lighten3,
            Colors.Cyan.Lighten3,
            Colors.Teal.Lighten3,
            Colors.Green.Lighten3,
            Colors.LightGreen.Lighten3,
            Colors.Lime.Lighten3,
            Colors.Yellow.Lighten3,
            Colors.Amber.Lighten3,
            Colors.Orange.Lighten3,
            Colors.DeepOrange.Lighten3,
            Colors.Brown.Lighten3,
            Colors.Grey.Lighten3,
            Colors.BlueGrey.Lighten3
        };

    public static byte[] CreateImage(int width, int height)
    {
        // shuffle corner positions
        var targetPositions = new[]
        {
                new SKPoint(0, 0),
                new SKPoint(width, 0),
                new SKPoint(0, height),
                new SKPoint(width, height)
            };

        var positions = targetPositions
            .OrderBy(x => Random.Next())
            .ToList();

        // rand and shuffle colors
        var colors = BackgroundColors
            .OrderBy(x => Random.Next())
            .Take(4)
            .Select(SKColor.Parse)
            .ToArray();

        // create image with white background
        var imageInfo = new SKImageInfo(width, height);
        using var surface = SKSurface.Create(imageInfo);

        using var backgroundPaint = new SKPaint
        {
            Color = SKColors.White
        };

        surface.Canvas.DrawRect(0, 0, width, height, backgroundPaint);

        // draw gradient
        SKShader GetForegroundShader(int index)
        {
            var radius = Math.Max(width, height);
            var color = colors[index];

            return SKShader.CreateRadialGradient(
                positions[index], radius,
                new[] { color, color.WithAlpha(0) }, new[] { 0, 1f },
                SKShaderTileMode.Decal);
        }

        using var shaderPaint = new SKPaint
        {
            Shader = SKShader.CreateCompose(
                SKShader.CreateCompose(GetForegroundShader(0), GetForegroundShader(1)),
                SKShader.CreateCompose(GetForegroundShader(2), GetForegroundShader(3)))
        };

        surface.Canvas.DrawRect(0, 0, width, height, shaderPaint);

        // return result as an image
        surface.Canvas.Save();
        return surface.Snapshot().Encode(SKEncodedImageFormat.Jpeg, 90).ToArray();
    }

    public static Action<ITableBuilder> Table
    {
        get
        {
            return table => table
                .SetBorderLineWidth(1)
                .SetTableLineColor("#000000")
                .Row(row =>
                {
                    row.Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    })
                    .Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    })
                    .Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    });
                })
                .Row(row =>
                {
                    row.Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    })
                    .Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    })
                    .Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    });
                })
                .Row(row =>
                {
                    row.Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    })
                    .Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    })
                    .Column(column =>
                    {
                        column.AddText("", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                    });
                });
        }
    }

    public static Action<IHeaderBuilder> Header
    {
        get
        {
            return header => header
                .SetMargins(1, Unit.CM)
                .AddText("Your header text here", text => text
                    .SetFont(Fonts.Arial)
                    .SetTextSize(10)
                    .SetAlignment(Alignment.Center));
        }
    }

    public static Action<IFooterBuilder> Footer
    {
        get
        {
            return footer => footer
                .SetMargins(1, Unit.CM)
                .AddPageNumbering(Style.OnlyNumber, text => text
                    .SetFont(Fonts.Arial)
                    .SetTextSize(10)
                    .SetAlignment(Alignment.Center));
        }
    }
}
