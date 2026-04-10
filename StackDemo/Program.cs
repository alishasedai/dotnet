namespace StackDemo;

class Program
{
   static void Main(string[] args)
    {
        Stack<string> browserHistory = new Stack<string>();
        browserHistory.Push("google");
        browserHistory.Push("youtube");
        browserHistory.Push("facebook");

        System.Console.WriteLine("Current page : "+browserHistory.Peek());
        while(browserHistory.Count > 0)
        {
            System.Console.WriteLine("Visiting : "+browserHistory.Pop());

        }
        System.Console.WriteLine("History Empty : " + (browserHistory.Count == 0));

    } 
}
