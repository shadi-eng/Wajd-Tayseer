namespace Wajd_Tayseer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("X");
            int x=int.Parse(Console.ReadLine());
            Console.WriteLine("X");
            int y=int.Parse(Console.ReadLine());
            Console.WriteLine();


            if (x.ToString().Length != y.ToString().Length)
                Console.WriteLine("Numbers are not the same length");
            else
                Console.WriteLine("The same");

            string strx = x + ""; //عدد+نص= نص
            string stry = y.ToString();
            if(strx.Length!=stry.Length)
                Console.WriteLine("Numbers are not the same length");
            else
                Console.WriteLine("The same");

            Console.WriteLine();
            if(GetNumLength(x)!=GetNumLength(y))
                Console.WriteLine("Numbers are not the same length");
            else
                Console.WriteLine("The same");

        }

        public static int GetNumLength(int num)
        {
            int c = 0;
            while (num > 0)
            {
                c++;
                num/= 10;
            }
            return c;
        }
    }
}
