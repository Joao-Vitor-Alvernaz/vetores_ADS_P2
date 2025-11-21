using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace vetores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numeros = new int[5];
            int[] numerosDobros = new int[5];
            int soma = 0, quantidade = 0;
            double media;
            int maior =0, menor = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Informe {i+1}º número: ");
                numeros[i] = Convert.ToInt32(Console.ReadLine());
                soma = soma + numeros[i];
                quantidade++;
            }
            media = soma / quantidade;
            Console.WriteLine("\nVETOR PREENCHIDO\n");
            Console.WriteLine($"A média do Vetor número é {media}");

            for(int i = 0; i < 5; i++)
            {
                numerosDobros[i] = numeros[i] * 2;

                Console.WriteLine($"O {i+1}º número dos númerosDobro é {numerosDobros[i]}");
            }

            for (int i = 0;i < 5; i++)
            {
                if (i != 0)
                {
                    if (maior < numerosDobros[i])
                    {
                        maior = numerosDobros[i];
                    }
                    else if (menor > numerosDobros[i])
                    {
                        menor = numerosDobros[i];
                    }
                }
                else
                {
                    maior = numerosDobros[i];
                    menor = numerosDobros[i];
                }
                
            }

            Console.WriteLine($"O maior número do Vetor é {maior}");
            Console.WriteLine($"O menor número do Vetor é {menor}");
        }
    }
}
