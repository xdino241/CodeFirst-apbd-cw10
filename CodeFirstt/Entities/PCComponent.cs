namespace CodeFirstt.Entities;

public class PCComponent
{
    public int PcId { get; set; }
    public string ComponentCode { get; set; } =  string.Empty;
    public int Amount { get; set; }
    
    public PC pcs { get; set; } = null!;
    public Component Component { get; set; } = null!;
}