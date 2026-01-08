using System;

// Employee class implements the IQuittable interface
class Employee : IQuittable
{
    // Employee first name
    public string FirstName { get; set; }

    // Employee last name
    public string LastName { get; set; }

    // Implementation of the Quit method from IQuittable interface
    public void Quit()
    {
        Console.WriteLine(FirstName + " " + LastName + " has quit the job.");
    }
}
