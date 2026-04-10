namespace GenericIntro
{
    class student<T>
    {
        public T Data;

        public student(T new_data)
        {
            this.Data = new_data;
        }
    }


    internal class Program
    {
        static void Main(String[] args)
        {
            student<string> student1 = new student<string>("John Doe");
            student<int> student2 = new student<int>(123478);

            Console.WriteLine($"Student 1:{student1.Data}");
            Console.WriteLine($"Student 2:{student2.Data}");
        }
    }
}