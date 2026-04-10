namespace FileHandling;
internal class Prograam
{
    static void Main(string[] args)
    {
        string filepath = "alisha.txt";

        if (File.Exists(filepath))
        {
            Console.WriteLine("File already exists");
            string contentR = File.ReadAllText(filepath);
            Console.WriteLine("File Content");
            Console.WriteLine(contentR);

        }
        else
        {
            Console.WriteLine("File does not exists .Creating the file and writing the content");
            string contents = "Hello i am Alisha Sedai hahha hehhe";
            File.WriteAllText(filepath,contents);
            Console.WriteLine("File created and content written");
        }
    }
}