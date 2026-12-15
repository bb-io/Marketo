using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Forms.Requests;

public class CreateFormRequest
{
    [Display("Name")]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Language { get; set; }
    public string? Locale { get; set; }
    public string? Theme { get; set; }
    [Display("Label position")]
    public string? LabelPosition { get; set; }
    [Display("Font family")]
    public string? FontFamily { get; set; }
    [Display("Font size")]
    public string? FontSize { get; set; }
    [Display("Progressive profiling")]
    public bool? ProgressiveProfiling { get; set; }
}
