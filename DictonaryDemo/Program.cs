namespace DictionaryDemo
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                Dictionary<int,string> sub = new Dictionary<int, string>
                {
                    {1,"C#"},
                    {2,"Javascript"},
                    {3,"Python"}
                };
                foreach(var ele in sub)
                {
                    Console.WriteLine($"Key : {ele.key}, value : {ele.Value}");
                }
            }
            catch(Exception err){
                System.Console.WriteLine("An error occured : "+err.Message);
            };
        }
    }
}