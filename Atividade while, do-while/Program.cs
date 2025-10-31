using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_while__do_while
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cont = 0;
            do
            {
                Console.WriteLine(cont + " ");
                cont += 7;

            } while (cont <= 49);

            int num = 91;
            do
            {
                Console.WriteLine(num + " ");
                num -= 11;

            } while (num >= 25);


        }
    }
    
}
