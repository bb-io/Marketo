using Apps.Marketo.DataSourceHandlers;
using Apps.Marketo.Dtos;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.Models.Forms.Requests;

public class AddFormFieldRequest
{
    [Display("Field ID"), DataSource(typeof(AvailableFormFieldsDataHandler))]
    public string FieldId { get; set; } = string.Empty;
    public string? Label { get; set; }
    public bool? Required { get; set; }
    [Display("Data type")]
    public string? DataType { get; set; }
    [Display("Hint text")]
    public string? HintText { get; set; }
    [Display("Default value")]
    public string? DefaultValue { get; set; }
    [Display("Validation message")]
    public string? ValidationMessage { get; set; }
    [Display("Maximum length")]
    public int? MaxLength { get; set; }
    [Display("Field width")]
    public int? FieldWidth { get; set; }
    [Display("Minimum value")]
    public decimal? MinValue { get; set; }
    [Display("Maximum value")]
    public decimal? MaxValue { get; set; }
    [Display("Form prefill")]
    public bool? FormPrefill { get; set; }
    [Display("Choices")]
    public IEnumerable<SelectLabelValue>? Values { get; set; }
}
