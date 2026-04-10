// namespace Collections
// {
//     class Program
//     {

//         static void Main(string[] args)
//         {
//             List<string> names = new List<string>();
//             names.Add("Alisha");
//             names.Add("Arju");
//             names.Add("Saru");

//         foreach(object n in names)
//             {
//                 Console.WriteLine(n);
//             }
//         }
//     }
// }

using System.Collections;

namespace Collections;

class Program
{
    static void Main(string[] args)
    {
        ArrayList list = new ArrayList(); //esma type use nagareko kinaki yo generic ho 
        list.Add("Alisha");
        list.Add("Saugat");
        list.Add("Santosh");
        list.Add("Sarita");
        list.Add("Sarita");
        System.Console.WriteLine($"Capacity : {list.Capacity}");
       foreach(object l in list)
        {
            System.Console.WriteLine(l);
        }
    }
}