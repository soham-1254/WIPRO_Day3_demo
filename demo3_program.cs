using System;

namespace CSharpBasics
{
    public class Student
    {
        public string Name;
        public int Id;

        // Constructor to initialize fields
        public Student(string name, int id)
        {
            Name = name;
            Id = id;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Student ID: {Id}, Name: {Name}");
        }

        public void UpdateName(string newName)
        {
            Name = newName;
        }

        public void UpdateId(int newId)
        {
            Id = newId;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("Alice", 101);
            Student student2 = new Student("Bob", 102);

            Console.WriteLine("--- Initial Information ---");
            student1.DisplayInfo();
            student2.DisplayInfo();

            student1.UpdateName("Alice Smith");
            student2.UpdateId(999);

            Console.WriteLine("\n--- Updated Information ---");
            student1.DisplayInfo();
            student2.DisplayInfo();
        }
    }
}