using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {


    class CalculadoraComum {

        public int Somar(int a, int b) {
            return a + b;
        }
        public int Subtrair(int a, int b) {

            return a - b;
        }
        public int Multiplicar(int a, int b) {
            return a * b;
        }
    }

    class ConversorTemperatura {
        public double CelsiusParaFahrenheit(double celsius) {
            return (celsius * 9 / 5) + 32;
        }
        public double FahrenheitParaCelsius(double fahrenheit) {
            return (fahrenheit - 32) * 5 / 9;
        }
        public double CelsiusParaKelvin(double celsius) {
            return (celsius + 273.15);
        }
        public double KelvinParaCelsius(double kelvin) {
            return (kelvin - 273.15);
        }
    }

    internal class MetodosComRetorno {

        public static void Executar() {
            //instancia do método calculadoraComum
            var calculadoraComum = new CalculadoraComum();
            var resultado = calculadoraComum.Somar(10, 15);
            Console.WriteLine(resultado);


            var converterTemperatura = new ConversorTemperatura();
            var temperatura = converterTemperatura.CelsiusParaFahrenheit(30);
            Console.WriteLine(temperatura);

        }

    }

}