namespace MiroslavMOPkolev
{
    internal class task1
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи число: ");
            string number = Console.ReadLine();

            Console.Write("Въведи основа на числото: ");
            int fromBase = int.Parse(Console.ReadLine());

            Console.Write("Въведи нова основа: ");
            int toBase = int.Parse(Console.ReadLine());

            int decimalNumber = Convert.ToInt32(number, fromBase);
            string result = Convert.ToString(decimalNumber, toBase);

            Console.WriteLine("Резултат: " + result);
        }
    }
}
    
