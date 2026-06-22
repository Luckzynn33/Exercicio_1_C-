using System;
using System.Collections.Generic;

using CursoCSharp.Fundamentos;
using CursoCSharp.EstruturasDeControle;
using CursoCSharp.Exercicios;
using CursoCSharp.ClassesEMetodos;

namespace CursoCSharp {
    class Program {
        static void Main(string[] args) {
            var central = new CentralDeExercicios(new Dictionary<string, Action>() {
                {"Primeiro Programa - Fundamentos", PrimeiroPrograma.Executar},
                {"Variaveis e Constantes - Fundamentos", VariaveisEConstantes.Executar},
                {"Notacao Ponto - Fundamentos", NotacaoPonto.Executar},
                {"Lendo Dados - Fundamentos", LendoDados.Executar},
                {"Exercicio 1 - Fundamentos", Exercicio1.Executar },
                {"Operadores Aritméticos - Fundamentos", OperadoresAritmeticos.Executar },
                {"Estrutura IF - Estrutura de Controle", EstruturaIf.Executar },
                {"ExIf - Exercicios", ExIf.Executar },
                {"Estrutura Switch - Estruturas de Controle", EstruturaSwitch.Executar },
                {"Estrutura de Repetição - Estruturas de Controle", EstruturaDeRepeticao.Executar},
                {"Membros - Classes e Metodos", Membros.Executar },
                {"Ex1 Membros - Classes e Metodos", Ex1Pessoa.Executar },
                {"ExAnimal - Classes e Metodos", ExAnimalMembros.Executar },
                {"Construtores - Classes e Metodos", Construtores.Executar },
                {"Metodos com Retorno - Classes e Metodos", MetodosComRetorno.Executar},
                {"Metodo Static - Classes e Metodos", MetodoStatic.Executar },
                {"Calcular Desconto - Classes e Metodos", CalcularDesconto.Executar },
                {"Conta Bancaria - Classes e Metodos", ContaBancaria.Executar },
                {"Seleção Copa - Classes e Metodos",SelecaoCopa.Executar}



            });

            central.SelecionarEExecutar(); 
        }
    }
}