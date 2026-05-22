namespace CodeFirstt.DTO;

public class PcComponentResponseDto
{
    public int Amount { get; set; }
    public ComponentResponseDTO Component { get; set; } = null!;
}