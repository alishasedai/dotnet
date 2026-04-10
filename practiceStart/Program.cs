using System;
namespace practiceStart
{
    internal class SI
    {
        float p,t,r,simpleInterest;

        internal void SICalculate()
        {
            Console.WriteLine("Enter the priciple :\n");
            p= float.Parse(Console.ReadLine());

            Console.WriteLine("Enter the time :\n");
            t = float.Parse(Console.ReadLine());

            Console.WriteLine("Enter the rate :\n");
            r = float.Parse(Console.ReadLine());

            simpleInterest = (p*t*r)/100;
            Console.WriteLine($"The Simple Interest is : {simpleInterest}");

        }
    }
    
    internal class Program
    {
         static void Main(string[] args)
        {
            SI si = new SI();
            si.SICalculate();
        }
    }
}



