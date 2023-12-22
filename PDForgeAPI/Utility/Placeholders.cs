using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Document.Pages.Elements.Table;


namespace PDForgeAPI.Utility
{
    public static class Placeholders 
    {
        public static string LoremIpsum =
            "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis sed dui et sapien egestas consequat. Nulla facilisi. Phasellus at risus est. Morbi vestibulum, libero eu maximus rhoncus, arcu libero varius nibh, quis feugiat lorem nulla non libero. Aenean magna justo, congue at ultrices nec, tempus vel nulla. Suspendisse pulvinar placerat feugiat. Aliquam egestas cursus odio, non sollicitudin nibh. Morbi imperdiet mollis mattis. Morbi velit dolor, egestas nec neque vel, accumsan tincidunt orci. In odio mi, aliquet id magna eu, gravida dapibus nunc. ";

        //Image
        public static String Image = Path.Combine(Directory.GetCurrentDirectory(), "Utility", "ImagePlaceholders", "PDForge.png");
        
        
        public static Action<ITableBuilder> Table
        {
            get
            {
                return table => table
                    .SetBorderLineWidth(1) 
                    .SetTableLineColor("#000000") 
                    .Row(row => {row.Column(column =>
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
                        });})
                    .Row(row => {row.Column(column =>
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
                        });})
                    .Row(row => {row.Column(column =>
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
                        });});
            }
        }
        
            public static Action <IHeaderBuilder> Header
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
}

    

