using Microsoft.AspNetCore.Razor.TagHelpers;

namespace VetKlinik.TagHelpers;

// FiyatTagHelper  ->  <fiyat>   (the "TagHelper" suffix is dropped, the rest becomes kebab-case)
public class FiyatTagHelper : TagHelper
{
    public decimal Deger { get; set; }              // deger="..."
    public string ParaBirimi { get; set; } = "TL";  // para-birimi="..."

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";                                  // <fiyat> becomes <span>
        output.TagMode = TagMode.StartTagAndEndTag;               // so that <fiyat ... /> also works
        output.Attributes.SetAttribute("class", "fiyat fw-bold");
        output.Content.SetContent($"{Deger:N2} {ParaBirimi}");
    }
}