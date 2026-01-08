using System;

class Program
{
    static void Main()
    {
        // Create a new Employee object
        Employee employee = new Employee();
        employee.FirstName = "Leonardo";
        employee.LastName = "Teixeira";

        // Polymorphism:
        // Employee object is assigned to an interface type
        IQuittable quittableEmployee = employee;

        // Call the Quit method using the interface reference
        quittableEmployee.Quit();

        // Keeps the console open
        Console.ReadLine();
    }
}
