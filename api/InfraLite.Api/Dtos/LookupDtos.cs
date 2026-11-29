namespace InfraLite.Api.Dtos;

public record OptionDto(int Id, string Name);

public record DeoOptionDto(int Id, string Name, int RegionId, string RegionName);

public record LookupsDto(
    IReadOnlyList<OptionDto> Classifications,
    IReadOnlyList<OptionDto> Regions,
    IReadOnlyList<DeoOptionDto> Deos);
