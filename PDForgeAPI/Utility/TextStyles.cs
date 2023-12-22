using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Utility;

public class TextStyles
{
    public static Action<ITextBuilder> Title
                {
                    get
                    {
                        return text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(20)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
                
                public static Action<ITextBuilder>  Heading
                {
                    get
                    {
                        return text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(16)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
                
                public static Action<ITextBuilder>  Subtext
                {
                    get
                    {
                        return text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(12)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
                
                public static Action<ITextBuilder>  Text
                {
                    get
                    {
                        return text => text
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
}