using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos {
    internal class ExAnimalMembros {
        public static void Executar() { 
            
            ExAnimal animal1 = new ExAnimal();
            animal1.Nome = "Pyter";
            animal1.Especie = "Cachorro";
            animal1.Cor = "Marrom";
            animal1.Idade = "7";

            animal1.ApresentarNoConsole();


        }
    }
}
