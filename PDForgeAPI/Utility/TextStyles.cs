using PDForgeAPI.Document.Pages.Elements;

namespace PDForgeAPI.Utility;

public class TextStyles
{
    public static Text Title
                {
                    get
                    {
                        return (Text)new Text("Your title here")
                            .SetFont(Fonts.Arial)
                            .SetTextSize(20)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
                
                public static Text Heading
                {
                    get
                    {
                        return (Text)new Text("Your heading here")
                            .SetFont(Fonts.Arial)
                            .SetTextSize(16)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
                
                public static Text Subtext
                {
                    get
                    {
                        return (Text)new Text("Your subtext here")
                            .SetFont(Fonts.Arial)
                            .SetTextSize(12)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
                
                public static Text Text
                {
                    get
                    {
                        return (Text)new Text("Your text here")
                            .SetFont(Fonts.Arial)
                            .SetTextSize(10)
                            .SetAlignment(Alignment.Center)
                            .SetBold();
                    }
                }
}