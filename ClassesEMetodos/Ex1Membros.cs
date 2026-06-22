using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {
    internal class Ex1Membros {
          public static void Executar() {
            Ex1Pessoa jogador1 = new Ex1Pessoa();
            jogador1.Nome = "Vampeta";
            jogador1.Selecao = "Brasil";
            jogador1.NumeroCamisa = 11 ;
            jogador1.Continente = "América do Sul";
            jogador1.ComidaTipica = "Feijoada";



            jogador1.ApresentarNoConsole();
        }
}
}
