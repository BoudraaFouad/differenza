namespace differenza
{
    internal class Program
    {
        static bool dCop(int n1, int n2)
        {
            for (int i = 2; i <= n1; i++)
            {
                if(n1%i==0 && n2 % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static int somma(int n)
        {
            int somma = 0;
            for (int i = 2; i <= n; i++)
            {
                if (dCop(i, n) == true)
                {
                    somma = somma + i;
                }
            }
            return somma;
        }
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("dimmi numero");
            n=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(somma(n));
        }
    }
}
