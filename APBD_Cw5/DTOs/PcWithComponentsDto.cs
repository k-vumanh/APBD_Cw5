namespace APBD_Cw5.DTOs;

public class PcWithComponentsDto : PcDto
{
    public List<PcComponentDto> Components { get; set; } = new();
}