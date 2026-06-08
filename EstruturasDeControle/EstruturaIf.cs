using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle {
    internal class EstruturaIf {
        public static void Executar() {
            /*
            Console.WriteLine("Digite a sua idade: ");
            int idade = int.Parse(Console.ReadLine());

            if (idade >= 18) {
                Console.WriteLine("Posso ser preso!");
            } else {
                Console.WriteLine("Vou para o reformatório!");
            }
            */

            Console.WriteLine("Digite a 1° Nota:");
            double n1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite a 2° Nota:");
            double n2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite a 3° Nota:");
            double n3 = double.Parse(Console.ReadLine());

            double media = (n1 + n2 + n3) / 3;

            if (media >= 7) {
                Console.WriteLine($"A média foi {media:f1}, você está aprovado");
            } else if(media >= 5){
                Console.WriteLine($"A média do aluno foi {media:F1}, o aluno está de recuperação");
            } else {
                Console.WriteLine($"A média foi {media:f1}, você está reprovado");
            }
            

        }

    }
}
    

