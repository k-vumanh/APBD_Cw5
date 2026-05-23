namespace APBD_Cw5.DTOs;

public class PcComponentDto
{
    public int Amount { get; set; }
    public ComponentDetailDto Component { get; set; } = null!;
}