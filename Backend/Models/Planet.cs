namespace Backend.Models;

public class Planet
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public double Radius { get; set; }
    public double DistanceFromSun { get; set; }
    public double OrbitalSpeed { get; set; }
    public string Description { get; set; } = string.Empty;
}
