using System.Text.Json;

namespace JSONSerializer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person
            {
                Name = "Alice",
                Age = 30,
                City = new City { Name = "Wonderland", Population = 100000 }
            };
            Console.WriteLine("The original person:");
            Console.WriteLine(person);  
            // Serialize the person object to JSON
            string jsonString = JsonHandler.SerializeObject(person);
            Console.WriteLine("Serialized JSON:");
            Console.WriteLine(jsonString);
            // Deserialize the JSON back to a person object
            Person deserializedPerson = JsonHandler.DeserializeObject<Person>(jsonString);  
            Console.WriteLine("Deserialized Object:");
            Console.WriteLine(deserializedPerson);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }

    // A static class to handle JSON serialization and deserialization
    public static class JsonHandler
    {
        // Serialize an object to JSON string
        // Generic method to handle any type
        public static string SerializeObject<T>(T obj)
        {
            return JsonSerializer.Serialize(obj);
        }
        // Deserialize a JSON string to an object
        // Generic method to handle any type
        public static T DeserializeObject<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json);
        }
    }
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public City City { get; set; }
        // Override ToString for easy display
        public override string ToString() => $"{Name}, {Age}, {City.Name}, {City.Population}";
    }
    public class City
    {
        public string Name { get; set; }
        public int Population { get; set; }
    }
}
