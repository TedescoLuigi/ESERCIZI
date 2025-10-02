using System;

namespace scenario_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("INSERISCI QUANTI NUMERI DEVE ESSERE LA SEQUENZA");
            int Nnum = Convert.ToInt32(Console.ReadLine());

            int maxPari1=0, maxPari2=0,maxDispari1=0,maxDispari2=0,maxSomma;

            for (int i = 0; i < Nnum; i++)
            {
                Console.WriteLine("inserisci la cifra " + i);
                int NC = Convert.ToInt32(Console.ReadLine());

                if (NC % 2 == 0)
                {
                    if (NC > maxPari1)
                    {
                        NC = maxPari1;
                        maxPari1 = maxPari2;
                    }
                    else if (NC > maxPari2)
                    {
                        maxPari2 = NC;
                    }
                }
                else
                {
                    if (NC > maxDispari1)
                    {
                        maxDispari2 = maxDispari1;
                        maxDispari1 = NC;
                    }
                    else if (NC > maxDispari2)
                    {
                        maxDispari2 = NC;
                    }

                }


                int sommaPari = maxPari1 + maxPari2;
                int sommaDispari = maxDispari1 + maxDispari2;
               


                Console.WriteLine("La somma massima pari è: " + maxSomma);


            }


        }
    }
    
}
