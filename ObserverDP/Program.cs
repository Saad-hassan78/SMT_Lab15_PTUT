using System;
using System.Collections.Generic;

// Observer Interface
interface IObserver
{
    void Update(string alert);
}

// Subject
class WeatherStation
{
    private List<IObserver> observers = new List<IObserver>();

    // Subscribe Method
    public void Subscribe(IObserver observer)
    {
        observers.Add(observer);
    }

    // Publish Alert Method
    public void PublishAlert(string alert)
    {
        Console.WriteLine("\nNew Weather Alert: " + alert);

        foreach (var observer in observers)
        {
            observer.Update(alert);
        }
    }
}

// Concrete Observer
class Resident : IObserver
{
    private string name;

    // Constructor
    public Resident(string name)
    {
        this.name = name;
    }

    // Update Method
    public void Update(string alert)
    {
        Console.WriteLine(name + " received alert: " + alert);
    }
}

// Main Program
class Program
{
    static void Main()
    {
        // Create Weather Station
        WeatherStation station = new WeatherStation();

        // Create Observers
        IObserver user1 = new Resident("Sara");
        IObserver user2 = new Resident("Hamza");
        IObserver user3 = new Resident("Zainab");

        // Subscribe Users
        station.Subscribe(user1);
        station.Subscribe(user2);
        station.Subscribe(user3);

        // Publish Alert
        station.PublishAlert("Heavy rain expected today");
    }
}
