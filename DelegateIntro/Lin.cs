using System;
using System.Linq;
namespace DelegateIntro
{
    public class Lin
    {
        public void Display()
        {
            string[] names = {"Bills","Steve","Jame", "Albert"};
            var myName = from name in names where name.Contains('a')
            select name;
            foreach(string n in myName)
            {
                Console.WriteLine(n + " ");
            }
            
        }


    }
}