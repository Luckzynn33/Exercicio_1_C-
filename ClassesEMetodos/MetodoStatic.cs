using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {
    class CalculadoraEstatica {

        public static int Somar(int a, int b) {
            return a + b;
        }
        public static int Multiplicar(int a, int b) {
            return a * b;
        }
       
    }



    internal class MetodoStatic {
        public static void Executar() {

            var resultado = CalculadoraEstatica.Somar(10, 20);
            Console.WriteLine(resultado);

            Console.WriteLine(CalculadoraEstatica.Somar(20, 10));


        }
    }
}
