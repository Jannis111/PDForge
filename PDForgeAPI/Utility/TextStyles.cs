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
                .SetAlignment(Alignment.Center);
        }
    }
                
    public static Action<ITextBuilder>  Heading
    {
        get
        {
            return text => text
                .SetFont(Fonts.Arial)
                .SetTextSize(16)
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
                .SetBold();
        }
    }
                
    public static Action<ITextBuilder>  Text
    {
        get
        {
            return text => text
                .SetFont(Fonts.Arial)
                .SetTextSize(10);
        }
    }
    
    public static Action<ITextBuilder>  Quote
    {
        get
        {
            return text => text
                .SetFont(Fonts.Arial)
                .SetTextSize(10)
                .SetItalics();
        }
    }
    
    public static Action<ITextBuilder>  Emphasis
    {
        get
        {
            return text => text
                .SetFont(Fonts.Arial)
                .SetTextSize(10)
                .SetItalics()
                .SetUnderline();
        }
    }
}