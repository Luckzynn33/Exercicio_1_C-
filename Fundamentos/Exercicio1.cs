using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos {
    internal class Exercicio1 {
        public static void Executar() {
            const int convocados = 26;

            Console.WriteLine("Qual O nome do jogador?");
            string nome = Console.ReadLine();

            Console.WriteLine("Qual a idade do jogador?");
            int idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Qual o Número da sua camisa?");
            int numero = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o sálario mensal do jogador?");
            int salario = int.Parse(Console.ReadLine());

            Console.WriteLine($"Quantos gols {nome} marcou nessa temporada?");
            int gols = int.Parse(Console.ReadLine());

            Console.WriteLine("Qual a data de nascimento?");
            DateOnly dataNascimento = DateOnly.Parse(Console.ReadLine());

            int anual = (int)salario * 12;
           

            Console.WriteLine($"O seu jogador é: {nome}\nA idade dele é: {idade}\nO número da camisa dele é: {numero}\nO seu sálario é: {salario}\nNa temporada foi marcado {gols} gols\nA sua data de nascimento é: {dataNascimento}\nA quantidade máxima de convocados é: {convocados}");
            Console.WriteLine($"O salário anual é de: {anual}");
            Console.WriteLine(anual.ToString("C"));
            Console.WriteLine(anual.ToString("#.##"));


        } 
    }
}
