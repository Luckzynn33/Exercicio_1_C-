using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {
    internal class Ex1Pessoa {
        public string Nome;
        public string Selecao;
        public int NumeroCamisa;
        public string Continente;
        public string ComidaTipica;

        public string Apresentar() {
            return string.Format($"Olá! Meu nome é {Nome}, jogo pela seleção {Selecao} e uso a camisa {NumeroCamisa}. Meu país está localizado na {Continente} e uma comida típica muito conhecida é {ComidaTipica}.");
        }

        public void ApresentarNoConsole() {
            Console.WriteLine(Apresentar());
        }

        public static void Executar() {
            Ex1Pessoa jogador1 = new Ex1Pessoa();
            jogador1.Nome = "Vampeta";
            jogador1.Selecao = "Brasil";
            jogador1.NumeroCamisa = 11;
            jogador1.Continente = "América do Sul";
            jogador1.ComidaTipica = "Feijoada";



            jogador1.ApresentarNoConsole();
        }
    }
}
