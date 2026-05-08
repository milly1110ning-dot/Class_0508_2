namespace Class_0508_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Caller Call=new Caller();

            Call.Callname(new Student());
            Call.Callname(new Person());

        }
    }
}
