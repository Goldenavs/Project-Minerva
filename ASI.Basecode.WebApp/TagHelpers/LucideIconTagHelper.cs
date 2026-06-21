using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.TagHelpers
{
    [HtmlTargetElement("lucide-icon")]
    public class LucideIconTagHelper : TagHelper
    {
        public string Name { get; set; } = string.Empty;
        #nullable enable
        public int? Size { get; set; }
        public string? Color { get; set; }
        #nullable disable

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "i";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("data-lucide", Name.ToLower());

            if (Size.HasValue || !string.IsNullOrEmpty(Color))
            {
                var styles = new List<string>();
                if (Size.HasValue) styles.Add($"width: {Size}px; height: {Size}px;");
                if (!string.IsNullOrEmpty(Color)) styles.Add($"stroke: {Color};");
                output.Attributes.SetAttribute("style", string.Join(" ", styles));
            }
        }
    }
}
