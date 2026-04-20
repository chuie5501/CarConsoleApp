namespace CarHelper;
using CarConsoleApp;
using ConsoleTables;

public class Services
{
    public static Car? GetCarById(List<Car> cars)
    {
        Console.WriteLine("Enter Car ID: ");
        if (!Guid.TryParse(Console.ReadLine(), out Guid cID))
        {
            Console.WriteLine("Invalid ID format.");
            return null;
        }
        Car? selectedCar = cars.Find(car => car.CarID == cID);
        if (selectedCar == null)
            Console.WriteLine("Car not found.");
        return selectedCar;
    }

    public static void GetCarsByPrice(List<Car> cars)
    {
        Console.Clear();
        Console.WriteLine("Find cars at or below a price. Enter max price:");
        if (!double.TryParse(Console.ReadLine(), out double price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        var filtered = cars.Where(car => car.Price <= price).ToList();
        if (!filtered.Any())
        {
            Console.WriteLine("No cars found at or below that price.");
            return;
        }

        PrintListOfCars(filtered);
    }

    public static void PrintListOfCars(List<Car> cars)
    {
        Console.Clear();
        var table = new ConsoleTable("ID", "Make", "Model", "Year", "Price");
        foreach (Car car in cars)
        {
            table.AddRow(car.CarID, car.Make, car.Model, car.Year, car.Price.ToString("C"));
        }
        table.Write();
    }
}
