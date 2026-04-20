namespace CarConsoleApp;

public class Car //Create Car class
{
    public required string Make { get; set; } /* Getter and setters */
    public required string Model { get; set; }
    public required string Year { get; set; }
    public required double Price { get; set; }
    public Guid CarID { get; init; } = Guid.NewGuid(); // init; used for deserialization 

    public string Display()
    {
        return $"ID: {CarID}, {Year}, {Make}, {Model},  {Price:C}";
    }
}
