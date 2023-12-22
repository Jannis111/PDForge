using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Document.Pages.Elements.Table;


namespace PDForgeAPI.Utility
{
    public static class Placeholders 
    {
        public static string LoremIpsum =
            "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis sed dui et sapien egestas consequat. Nulla facilisi. Phasellus at risus est. Morbi vestibulum, libero eu maximus rhoncus, arcu libero varius nibh, quis feugiat lorem nulla non libero. Aenean magna justo, congue at ultrices nec, tempus vel nulla. Suspendisse pulvinar placerat feugiat. Aliquam egestas cursus odio, non sollicitudin nibh. Morbi imperdiet mollis mattis. Morbi velit dolor, egestas nec neque vel, accumsan tincidunt orci. In odio mi, aliquet id magna eu, gravida dapibus nunc. ";

        //Image
        public static Image PlaceholderImage
        {
            get
            {
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Utility", "ImagePlaceholders", "PDForge.png");

                return (Image)new Image(imagePath)
                    .SetDimensions(0, 0, 300) 
                    .SetDpi(96)
                    .SetAlignment(Alignment.Center);
            }
        }
        

        //Tabel
        public static Table PlaceholderTable
        {
            get
            {
                return (Table)new Table()
                    .SetBorderLineWidth(1) 
                    .SetTableLineColor("#000000") 
                    .Row(row => { })
                    .Row(row => { })
                    .Row(row => { });
            }
        }

        //Header/Footer
            public static Header PlaceholderHeader
            {
                get
                {
                    return (Header)new Header()
                        .SetMargins(1, Unit.CM)
                        .AddText("Your header text here", text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                }
            }
            
            public static Footer PlaceholderFooter
            {
                get
                {
                    return (Footer)new Footer(1)
                        .SetMargins(1, Unit.CM)
                        .AddPageNumbering(Style.OnlyNumber, text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center));
                }
            }
        }
}

    

