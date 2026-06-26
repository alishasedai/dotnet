using System;
using System.Linq;

namespace DelegateIntro
{
    public class Lists
    {
        public void DisplayData()
        {
            List<string> stringList = new List<string>()
            {
                "C# Tutorials",
                "Learn C++",
                "JAVA",
                "MVC Tutorials"
            };
            // var data = from items in stringList where items.Contains("C") select items;
            var data = stringList.Where(s => s.Contains("T"));

            foreach(string datas in data)
            {
                Console.WriteLine(datas +" ");

            }
        }
    }
}