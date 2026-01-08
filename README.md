# Polymorphism Assignment – C#

## 📌 Project Description
This project is a C# Console Application created to demonstrate the use of **polymorphism** through **interfaces**.

The assignment focuses on:
- Creating an interface
- Implementing the interface in a class
- Using polymorphism to call interface methods
- Writing clean, well-commented code

---

## 🛠 Technologies Used
- C#
- .NET Console Application
- Visual Studio

---

## 📂 Project Structure


---

## 🧩 Interface: IQuittable
The `IQuittable` interface defines a contract that requires any implementing class to have a `Quit()` method.

```csharp
interface IQuittable
{
    void Quit();
}
