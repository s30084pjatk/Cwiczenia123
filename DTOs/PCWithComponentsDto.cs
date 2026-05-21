namespace Cwiczenia5.DTOs;

public class PCWithComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<PCComponentDto> Components { get; set; } = new();
}

public class PCComponentDto
{
    public int Amount { get; set; }
    public ComponentDetailsDto Component { get; set; } = null!;
}
