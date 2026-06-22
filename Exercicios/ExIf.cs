using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Exercicios {
    internal class ExIf {
        public static void Executar() {
            /*Exercicio 1
            Console.WriteLine("Quantos gols esse jogador marcou na peneira?");
            double gols = double.Parse(Console.ReadLine());

            if (gols >= 10) {
                Console.WriteLine($"O seu jogador marcou:{gols}, ele será titular!");
            } else if (gols >= 5 && gols <= 9) {
                Console.WriteLine($"O seu jogador marcou:{gols}, ele será reserva!");
            } else {
                Console.WriteLine($"O seu jogador marcou:{gols}, ele não será convocado!");
            }
            */

            /*Exercicio 2
            Console.WriteLine("Informe o solicitado para saber se o jogador está apto:");
            Console.WriteLine("Digite a idade do jogador:");
            int idade = int.Parse(Console.ReadLine());
            

            if (idade >= 18 && idade <= 40) {
                Console.WriteLine("O jogador tem alguma lesão:");
                string lesao = Console.ReadLine();
                if (lesao == "não") {
                    Console.WriteLine("O jogador pode jogar!");
                } else {
                    Console.WriteLine("Aguardando recuperação!");
                }
            } else {
                Console.WriteLine("O jogador está fora da convocação!");
            }
            */

            /*Exercicio3
            Console.WriteLine("Digite seu nome:");
            string nome = Console.ReadLine();
            Console.WriteLine("Qual a quantidade de ingressos?");
            int quantidade = int.Parse(Console.ReadLine());

            double ingresso = 120.00;
            double valorTotalOriginal = quantidade * ingresso;

            double desconto = 0.0;
            double valorFinal = 0.0;
            string temDesconto = "";

            if (quantidade > 5) {
                desconto = valorTotalOriginal * (10.0 / 100.0);
                valorFinal = valorTotalOriginal - desconto;
                temDesconto = "Sim";
            } else {
                desconto = 0.0;
                valorFinal = valorTotalOriginal;
                temDesconto = "Não";
            }
            Console.WriteLine("Resumo da compra");
            Console.WriteLine($"Nome do comprador: {nome}");
            Console.WriteLine($"Valor total: R${valorTotalOriginal:F1}");
            Console.WriteLine($"Desconto: {temDesconto} (R${desconto:F1})");
            Console.WriteLine($"Valor Final: R${valorFinal}");
            */

            /*Exercicio4
            Console.WriteLine("Quantos pontos sua seleção fez??");
            double pontos = double.Parse(Console.ReadLine());

            if (pontos >= 7) {
                Console.WriteLine("Sua seleção classificou diretamente!");
            } else if (pontos >= 4 && pontos <= 6) {
                        Console.WriteLine("Quantos gols a sua seleção fez?");
                    double gols = double.Parse(Console.ReadLine());
                    if (gols >= 3) {
                        Console.WriteLine("Sua seleção se classificou");
                } else {
                    Console.WriteLine("Sua seleção está na repescagem");
                }
            } else {
                Console.WriteLine("Sua seleção foi eliminada!");
            }
            */


            /*Exercicio5
            Console.WriteLine("Quantos chutes o jogador deu na partida?");
            int chutes = int.Parse(Console.ReadLine());
            Console.WriteLine("Quantos gols o jogador fez?");
            int gols = int.Parse(Console.ReadLine());

            double calculo = (gols / chutes) * 100;

            if (calculo < 20) {
                Console.WriteLine("Resultado: Ruim");
            } else if (calculo <= 50) {
                Console.WriteLine("Resultado: Bom");
            } else {
                Console.WriteLine("Resultado: Excelente");
            }
            */


            /*Exercicio6
            Console.WriteLine("Digite a quantidade de camisas: ");
            int quantidade = int.Parse(Console.ReadLine());

            double precoUnitario = 199.90;

            double subtotal = quantidade * precoUnitario;
            double desconto = 0.0;

            if (quantidade <= 2) {
                desconto = 0.0;
            } else if (quantidade >= 3 && quantidade <= 5) {
                desconto = 0.05;
            } else {
                desconto = 0.10;
            }

            double descontoFinal = subtotal * desconto;
            double valorFinal = subtotal - descontoFinal;

            Console.WriteLine("Recibo de Venda");
            Console.WriteLine($"Quantidade: {quantidade}");
            Console.WriteLine($"Subtotal: {subtotal:C2}");
            Console.WriteLine($"Desconto: {descontoFinal:C2} ({desconto * 100}%)");
            Console.WriteLine($"Valor Final: {valorFinal:C2}");
            */


            /*Exercicio7
            Console.WriteLine("Digite a idade do Jogador?");
            int idade = int.Parse(Console.ReadLine());

            if (idade >= 18 && idade <= 35) {
                Console.WriteLine("Quantos gols o jogador marcou: ");
                int gols = int.Parse(Console.ReadLine());

                if (gols >= 20) {
                    Console.WriteLine("Jogador Convocado!");
                } else {
                    Console.WriteLine("Jogador na lista de espera!");
                }
            } else {
                Console.WriteLine("Jogador não convocado!");
            }
            */


            /*Exercicio8
            Console.WriteLine("Digite o nome do jogador: ");
            string nome = Console.ReadLine();

            Console.WriteLine("Digite a idade do jogador: ");
            int idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite a quantidade de gols: ");
            int gols = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite a quantidade de assistências; ");
            int assistencia = int.Parse(Console.ReadLine());

            int pontuacao = (gols * 5) + (assistencia * 3);

            string classificacao = "";

            if (pontuacao >= 100) {
                classificacao = "Lenda da copa!";
            }else if (pontuacao >= 50) {
                classificacao = "Craque!";
            } else if (pontuacao >= 20) {
                classificacao = "Bom jogador!";
            } else {
                classificacao = "Reserva!";
            }

            Console.WriteLine("   Relatório do jogador ");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Gols: {gols}");
            Console.WriteLine($"Assistências: {assistencia}");
            Console.WriteLine($"Pontuação total: {pontuacao} pontos");
            Console.WriteLine($"Classificação: {classificacao}");
            */






        }
    }
}
