using Apps.Marketo.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Forms.Responses;

public class AddFormFieldResponse
{
    public AddFormFieldResponse(string formId, FormFieldDto field)
    {
        FormId = formId; FieldId = field.Id; Label = field.Label; DataType = field.DataType;
        Required = field.Required; HintText = field.HintText; DefaultValue = field.DefaultValue;
        ValidationMessage = field.ValidationMessage; RowNumber = field.RowNumber;
        ColumnNumber = field.ColumnNumber; Values = field.FieldMetaData?.Values;
    }
    [Display("Form ID")] public string FormId { get; set; }
    [Display("Field ID")] public string FieldId { get; set; }
    public string? Label { get; set; }
    [Display("Data type")] public string? DataType { get; set; }
    public bool? Required { get; set; }
    [Display("Hint text")] public string? HintText { get; set; }
    [Display("Default value")] public string? DefaultValue { get; set; }
    [Display("Validation message")] public string? ValidationMessage { get; set; }
    [Display("Row number")] public int RowNumber { get; set; }
    [Display("Column number")] public int ColumnNumber { get; set; }
    [Display("Choices")] public IEnumerable<SelectLabelValue>? Values { get; set; }
}
