using Blackbird.Applications.Sdk.Common;

namespace Apps.Marketo.Models.Programs.Request;

public class UpdateProgramRequest
{
    [Display("Program name")]
    public string? Name { get; set; }

    [Display("Start date", Description = "Start date of the program. Applicable to event, email and webinar type programs")]
    public DateTime? StartDate { get; set; }

    [Display("End date", Description = "End date of the program. Applicable to event, email and webinar type programs")]
    public DateTime? EndDate { get; set; }

    [Display("Program description")]
    public string? Description { get; set; }
}