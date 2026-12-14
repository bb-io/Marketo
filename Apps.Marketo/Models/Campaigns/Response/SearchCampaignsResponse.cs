using Apps.Marketo.Dtos.Campaign;

namespace Apps.Marketo.Models.Campaigns.Response;

public record SearchCampaignsResponse(List<CampaignDto> Campaigns);