using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {

    class Selecao {
        public string Pais;
        public string Continente;
        public int Titulos;

        public Selecao(string pais, string continente, int titulos) {
            Pais = pais;
            Continente = continente;
            Titulos = titulos;
        }
        public void GanharTitulo() {
            Titulos += 1;
        }
        public void PerderTitulo() {
            if (Titulos > 0) {
                Titulos -= 1;
            } else {
                Console.WriteLine($"A seleção do {Pais} já possui 0 títulos. Não pode ficar negativo!");
            }
        }
        public void MostrarDados() {
            Console.WriteLine($"Seleção: {Pais} | Continente: {Continente} | Títulos Mundiais: {Titulos}");
        }
    }

    internal class SelecaoCopa {
        public static void Executar() {

            Selecao selecao1 = new Selecao("Brasil", "América do Sul", 5);
            Selecao selecao2 = new Selecao("Japão", "Asia", 0);

            selecao1.GanharTitulo();
            
            selecao1.MostrarDados();

            selecao2.GanharTitulo();
            selecao2.GanharTitulo();
            selecao2.PerderTitulo();
            selecao2.MostrarDados();

        }
    }
}

