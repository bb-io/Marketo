using Apps.Marketo.Dtos.Program;

namespace Apps.Marketo.Models.Programs.Response;

public record SearchProgramsResponse(List<ProgramDto> Programs);