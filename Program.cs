using System.Text.Json;
using CarHelper;

namespace CarConsoleApp;

class Program
{
    static List<Car> CarList = new List<Car>();

    async static Task Main(string[] args)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), "Cars.json");

        if (!File.Exists(path))
        {
            Car c = new Car
            {
                Make = "Honda",
                Model = "Civic",
                Year = "2009",
                Price = 8000
            };
            CarList.Add(c);
            string initialJson = JsonSerializer.Serialize(CarList);
            await File.WriteAllTextAsync(path, initialJson);
        }
        else
        {
            string cars = await File.ReadAllTextAsync(path);
            CarList = JsonSerializer.Deserialize<List<Car>>(cars)!;
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("Please enter command (type help for help)");
            string userInput = Console.ReadLine()!.ToLower();

            switch (userInput)
            {
                case "help":
                    Console.WriteLine("Options: addcar, listcars, updatecar, deletecar, searchcar, findcarbyprice, exit");
                    break;

                case "addcar":
                    Console.Clear();
                    Console.WriteLine("Please enter car Make.");
                    var carMake = Console.ReadLine()!;
                    Console.WriteLine("Please enter car Model");
                    var carModel = Console.ReadLine()!;
                    Console.WriteLine("Please enter car Year");
                    var carYear = Console.ReadLine()!;
                    Console.WriteLine("Please enter car Price");
                    var carPrice = double.Parse(Console.ReadLine()!);
                    Car myCar = new Car
                    {
                        Make = carMake,
                        Model = carModel,
                        Year = carYear,
                        Price = carPrice
                    };
                    CarList.Add(myCar);
                    Console.WriteLine("Car added.");
                    break;

                case "exit":
                    running = false;
                    string json = JsonSerializer.Serialize(CarList);
                    await File.WriteAllTextAsync(path, json);
                    Console.WriteLine("Cars saved. Goodbye!");
                    break;

                case "listcars":
                    Services.PrintListOfCars(CarList);
                    break;

                case "updatecar":
                {
                    Console.Clear();
                    Car? selectedCar = Services.GetCarById(CarList);
                    if (selectedCar == null) break;
                    Console.WriteLine("Enter the new Make value:");
                    string make = Console.ReadLine()!;
                    Console.WriteLine("Enter the new Model value:");
                    string model = Console.ReadLine()!;
                    Console.WriteLine("Enter the new Year value:");
                    string year = Console.ReadLine()!;
                    Console.WriteLine("Enter the new Price value:");
                    double price = double.Parse(Console.ReadLine()!);
                    selectedCar.Make = make;
                    selectedCar.Model = model;
                    selectedCar.Year = year;
                    selectedCar.Price = price;
                    Console.WriteLine("Car updated.");
                    break;
                }

                case "deletecar":
                {
                    Console.Clear();
                    Car? selectedCar = Services.GetCarById(CarList);
                    if (selectedCar == null) break;
                    CarList.Remove(selectedCar);
                    Console.WriteLine("Car deleted.");
                    break;
                }

                case "searchcar":
                {
                    Console.WriteLine("Enter the year");
                    string year = Console.ReadLine()!;

                    IEnumerable<Car> carsOfACertainYear =
                        from car in CarList
                        where car.Year == year
                        select car;

                    if (!carsOfACertainYear.Any())
                    {
                        Console.WriteLine("No cars found.");
                        break;
                    }

                    foreach (var car in carsOfACertainYear);
                    {
                        Console.WriteLine($"{car.CarID} - {car.Make} {car.Model}");
                    }
                    break;
                }

                case "findcarbyprice":
                    Services.GetCarsByPrice(CarList);
                    break;

                default:
                    Console.WriteLine("Unknown command. Type 'help' for options.");
                    break;
            }
        }
    }
}
