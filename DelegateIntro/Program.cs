// namespace DelegateIntro;
// internal Program {
//     delegate void MathOperation(int a, int b);

// class Calculator
// {
//     public static void Add(int a, int b) => Console.WriteLine($"Sum: {a + b}");
//     public static void Mul(int a, int b) => Console.WriteLine($"Mul: {a * b}");

// }
// MathOPera
// }
namespace DelegateIntro
{

    internal class Program
    {
     delegate void GetDetails(String name, string email);
    class DivyaGyan
        {
            public static void FirstSem(String name,string email) => Console.WriteLine($"welcome to the first semester. Your Name is : {name} and email : {email}");
        
        public static void SecondSem(String name, string email) => Console.WriteLine($"welcome to the Second semester. Your Name is : {name} and email : {email}");
        public static void ThirdSem(String name, string email) => Console.WriteLine($"welcome to the Third semester. Your Name is : {name} and email : {email}");
        }

   static void Main(string[] args)
        {
            GetDetails semester = DivyaGyan.FirstSem;
            semester("Alina", "alina@gmail.com");

            semester = DivyaGyan.SecondSem;
            semester("Sarita","saru2@gmail.com");

             semester = DivyaGyan.ThirdSem;
            semester("Alisha Sedai", "alisha@gmail.com");


        }
    }
} 