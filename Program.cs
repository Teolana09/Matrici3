namespace Matrici3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool verifica = true;
            int contatorePrima = 0;
            int contatoreDopo = 0;
            Console.WriteLine("Progetto Matrici 3 17/03/2026");
            int[,] m = new int[8,8];
            Random r = new Random();

            for (int i = 1; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    m[i, j] = r.Next(0, 2);
                    Console.Write(m[i, j]);
                }
                Console.WriteLine();
            }

            for (int  i = 1;  i < m.GetLength(0);  i++)
            {
                for(int j = 0; j < m.GetLength(1); j++)
                {

                    if (m[i - 1 , j] == 1 )
                    {
                        contatorePrima++;
                    }
                    if (m[i,j] == 1 )
                    {
                        contatoreDopo++;
                    }
                    

                }

                if (contatoreDopo != contatorePrima)
                {
                    verifica = false;
                }
                contatoreDopo = 0;
                contatorePrima = 0;
            }
            if (verifica == false)
            {
                Console.WriteLine("falso");
            }
            else if (verifica == true)
            {
                Console.WriteLine("vero");
            }
            
        }
    }
}
