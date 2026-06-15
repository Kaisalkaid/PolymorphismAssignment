// Create an interface called IQuittable
interface IQuittable
{
    // Define the Quit method
    void Quit();
}

// Create the Employee class and implement the interface
class Employee : IQuittable
{
    // Implement the Quit method
    public void Quit()
    {
        Console.WriteLine("Employee has quit the job.");
    }
}

// Main program
class Program
{
    static void Main(string[] args)
    {
        // Create an object using polymorphism
        IQuittable employee = new Employee();

        // Call the Quit method
        employee.Quit();
    }
}
