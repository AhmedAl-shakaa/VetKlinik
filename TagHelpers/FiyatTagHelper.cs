using Microsoft.AspNetCore.Razor.TagHelpers;

namespace VetKlinik.TagHelpers;

// FiyatTagHelper  →  <fiyat>     (تُحذف كلمة TagHelper، ويُكتب الباقي kebab-case)
public class FiyatTagHelper : TagHelper
{
    public decimal Deger { get; set; }              // deger="..."
    public string ParaBirimi { get; set; } = "TL";  // para-birimi="..."

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";                                  // <fiyat> يصبح <span>
        output.TagMode = TagMode.StartTagAndEndTag;               // حتى يعمل <fiyat ... />
        output.Attributes.SetAttribute("class", "fiyat fw-bold");
        output.Content.SetContent($"{Deger:N2} {ParaBirimi}");
    }
}