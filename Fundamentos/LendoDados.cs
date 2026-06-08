using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos {
    internal class LendoDados {
        public static void Executar() {
            Console.WriteLine("Digite o seu CVV?");
            int codigo = int.Parse(Console.ReadLine());

            Console.WriteLine($"O CVV do seu cartão é: {codigo}");

            //Formatando Números
            double valor = 67.67676767;
            //Arredondar números
            Console.WriteLine(valor.ToString("F1"));
            //Valor Monetário
            Console.WriteLine(valor.ToString("C"));
            //Formatar do jeito que quiser
            Console.WriteLine(valor.ToString("#.###"));
            //Porcentagem
            Console.WriteLine(valor.ToString("P"));
        }
    }
}
