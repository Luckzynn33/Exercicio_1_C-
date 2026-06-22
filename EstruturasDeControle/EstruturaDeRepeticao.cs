using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle {
    internal class EstruturaDeRepeticao {
        public static void Executar() {
            /*
            int contador = 1;

            while (contador <= 10) {
                Console.WriteLine(contador);
                contador++;
            }

            for (int cont = 1; cont <= 10; cont++) {
                Console.WriteLine(cont);
            }
            

            Console.WriteLine("Digite a quantidade de torcedores: ");
            int quantidade = int.Parse(Console.ReadLine());

            for (int i = 1; i <= quantidade; i++) {
                Console.WriteLine($"Torcedor {i} entrou no estadio.");
            }
            */

            Console.WriteLine("Quantos jogos deseja registrar: ");
            int totalJogos = int.Parse(Console.ReadLine());
            int totalGols = 0;

            for (int i = 1; i <= totalJogos; i++) {
                Console.WriteLine($"Jogo {i}: ");
                int golsDoJogo = int.Parse(Console.ReadLine());

                totalGols += golsDoJogo;
            }
            Console.WriteLine($"Total de gols: {totalGols}");

            
        }
    }
}
