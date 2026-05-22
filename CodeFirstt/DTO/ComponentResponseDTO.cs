namespace CodeFirstt.DTO;

public class ComponentResponseDTO
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ManufacturerResponseDTO Manufacturer { get; set; } = null!;
    public ComponentTypeResponseDTO Type { get; set; } = null!;
}