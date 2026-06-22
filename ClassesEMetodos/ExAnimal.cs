using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {
    internal class ExAnimal {

        public string Nome;
        public string Especie;
        public string Cor;
        public string Idade;

        public string Apresentar() {
            return string.Format($"--- Dados do Animal ---\nNome: {Nome}\nEspécie: {Especie}\nCor: {Cor}\nIdade: {Idade} anos.");
        }

        public void ApresentarNoConsole() {
            Console.WriteLine(Apresentar());
        }



    }
}
