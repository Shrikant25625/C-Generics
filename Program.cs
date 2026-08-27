
using System;
using System.Collections.Generic;

namespace CSharpGenericsProjects
{
   

    abstract class WarehouseItem
    {
        public int Id { get; set; }
        public string Name { get; set; }

        protected WarehouseItem(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public abstract void Display();
    }

    class Electronics : WarehouseItem
    {
        public Electronics(int id, string name)
            : base(id, name) { }

        public override void Display()
        {
            Console.WriteLine($"Electronics: {Id} - {Name}");
        }
    }

    class Grocery : WarehouseItem
    {
        public Grocery(int id, string name)
            : base(id, name) { }

        public override void Display()
        {
            Console.WriteLine($"Grocery: {Id} - {Name}");
        }
    }

    class Furniture : WarehouseItem
    {
        public Furniture(int id, string name)
            : base(id, name) { }

        public override void Display()
        {
            Console.WriteLine($"Furniture: {Id} - {Name}");
        }
    }

    class Storage<T> where T : WarehouseItem
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public void DisplayAll()
        {
            foreach (T item in items)
            {
                item.Display();
            }
        }
    }


   

    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }

    class Book : Product
    {
        public Book(string name, double price)
            : base(name, price) { }
    }

    class Clothing : Product
    {
        public Clothing(string name, double price)
            : base(name, price) { }
    }

    class Marketplace
    {
        public static void ApplyDiscount<T>(
            T product,
            double percentage)
            where T : Product
        {
            double discount = product.Price * percentage / 100;

            product.Price -= discount;

            Console.WriteLine(
                $"{product.Name} -> New Price: {product.Price}"
            );
        }
    }


    

    abstract class CourseType
    {
        public string CourseName { get; set; }

        protected CourseType(string courseName)
        {
            CourseName = courseName;
        }

        public abstract void Evaluate();
    }

    class ExamCourse : CourseType
    {
        public ExamCourse(string name)
            : base(name) { }

        public override void Evaluate()
        {
            Console.WriteLine(
                $"{CourseName} -> Evaluation through Exam"
            );
        }
    }

    class AssignmentCourse : CourseType
    {
        public AssignmentCourse(string name)
            : base(name) { }

        public override void Evaluate()
        {
            Console.WriteLine(
                $"{CourseName} -> Evaluation through Assignment"
            );
        }
    }

    class Course<T> where T : CourseType
    {
        private readonly List<T> courses = new List<T>();

        public void AddCourse(T course)
        {
            courses.Add(course);
        }

        public void DisplayCourses()
        {
            foreach (T course in courses)
            {
                Console.WriteLine($"Course: {course.CourseName}");
                course.Evaluate();
            }
        }
    }


   

    interface IMealPlan
    {
        string GetMeal();
    }

    class VegetarianMeal : IMealPlan
    {
        public string GetMeal()
        {
            return "Paneer + Rice + Salad";
        }
    }

    class VeganMeal : IMealPlan
    {
        public string GetMeal()
        {
            return "Tofu + Vegetables + Rice";
        }
    }

    class KetoMeal : IMealPlan
    {
        public string GetMeal()
        {
            return "Eggs + Paneer + Vegetables";
        }
    }

    class HighProteinMeal : IMealPlan
    {
        public string GetMeal()
        {
            return "Eggs + Paneer + Whey";
        }
    }

    class Meal<T> where T : IMealPlan
    {
        private readonly List<T> meals = new List<T>();

        public void AddMeal(T meal)
        {
            meals.Add(meal);
        }

        public void GeneratePlan()
        {
            foreach (T meal in meals)
            {
                Console.WriteLine($"Meal: {meal.GetMeal()}");
            }
        }
    }


    

    abstract class JobRole
    {
        public string Name { get; set; }

        protected JobRole(string name)
        {
            Name = name;
        }

        public abstract void Analyze();
    }

    class SoftwareEngineer : JobRole
    {
        public SoftwareEngineer()
            : base("Software Engineer") { }

        public override void Analyze()
        {
            Console.WriteLine(
                "Checking C#, Java, DSA, SQL skills..."
            );
        }
    }

    class DataScientist : JobRole
    {
        public DataScientist()
            : base("Data Scientist") { }

        public override void Analyze()
        {
            Console.WriteLine(
                "Checking Python, ML, Statistics skills..."
            );
        }
    }

    class Resume<T> where T : JobRole
    {
        private readonly List<T> resumes = new List<T>();

        public void AddResume(T resume)
        {
            resumes.Add(resume);
        }

        public void Screen()
        {
            foreach (T resume in resumes)
            {
                Console.WriteLine(
                    $"Screening for: {resume.Name}"
                );

                resume.Analyze();
            }
        }
    }


    

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("1. SMART WAREHOUSE");
            Console.WriteLine("=================================");

            Storage<Electronics> electronics =
                new Storage<Electronics>();

            electronics.Add(
                new Electronics(1, "Laptop")
            );

            electronics.Add(
                new Electronics(2, "Mobile")
            );

            electronics.DisplayAll();


            Storage<Grocery> groceries =
                new Storage<Grocery>();

            groceries.Add(
                new Grocery(3, "Rice")
            );

            groceries.Add(
                new Grocery(4, "Milk")
            );

            groceries.DisplayAll();


            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine("2. ONLINE MARKETPLACE");
            Console.WriteLine("=================================");

            Book book =
                new Book("C# Programming", 1000);

            Clothing shirt =
                new Clothing("Shirt", 1500);

            Marketplace.ApplyDiscount(book, 10);
            Marketplace.ApplyDiscount(shirt, 20);


            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine("3. UNIVERSITY COURSE");
            Console.WriteLine("=================================");

            Course<ExamCourse> examCourses =
                new Course<ExamCourse>();

            examCourses.AddCourse(
                new ExamCourse("Data Structures")
            );

            examCourses.AddCourse(
                new ExamCourse("Operating Systems")
            );

            examCourses.DisplayCourses();


            Course<AssignmentCourse> assignmentCourses =
                new Course<AssignmentCourse>();

            assignmentCourses.AddCourse(
                new AssignmentCourse("Software Engineering")
            );

            assignmentCourses.DisplayCourses();


            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine("4. MEAL PLAN");
            Console.WriteLine("=================================");

            Meal<VegetarianMeal> vegetarian =
                new Meal<VegetarianMeal>();

            vegetarian.AddMeal(
                new VegetarianMeal()
            );

            vegetarian.GeneratePlan();


            Meal<KetoMeal> keto =
                new Meal<KetoMeal>();

            keto.AddMeal(
                new KetoMeal()
            );

            keto.GeneratePlan();


            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine("5. RESUME SCREENING");
            Console.WriteLine("=================================");

            Resume<SoftwareEngineer> softwareResumes =
                new Resume<SoftwareEngineer>();

            softwareResumes.AddResume(
                new SoftwareEngineer()
            );

            softwareResumes.AddResume(
                new SoftwareEngineer()
            );

            softwareResumes.Screen();


            Resume<DataScientist> dataResumes =
                new Resume<DataScientist>();

            dataResumes.AddResume(
                new DataScientist()
            );

            dataResumes.Screen();


            Console.WriteLine();
            Console.WriteLine("All projects executed successfully.");
        }
    }
}
