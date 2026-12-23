using System;
using EmpresasTrabalhadores;
using NivelTrabalho;
using Departamento;
using System.Globalization;
using EmpresaContratos;
using System.Security.Cryptography;

namespace Empresa
{
    class Program
    {
        static void Main()
        {

            List<Trabalhador> listaTrabalhadores = new List<Trabalhador>();


            char op = 'n';


            do
            {


                Console.WriteLine("Digite o nome do trabalhador:  ");
                string NameTrab = Console.ReadLine()!;

                Console.WriteLine("Digite o cpf do trabalhador:  ");
                string cpfTrabalhador = Console.ReadLine()!;

                Console.WriteLine("Qual nivel de trabalho (Junior / MidLevel / Senior)? ");
                Levels nivel = Enum.Parse<Levels>(Console.ReadLine()!);

                Console.WriteLine("Qual a base salarial? ");
                double baseSalarial = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

                Console.WriteLine("Qual departamento?");
                string nomeDep = Console.ReadLine()!;

                Departament dep = new(nomeDep);

                Trabalhador t1 = new Trabalhador(NameTrab, cpfTrabalhador, nivel, baseSalarial, dep);

                listaTrabalhadores.Add(t1);

                Console.WriteLine("Digite a quantidade de contratos: ");
                int qtdContratos = int.Parse(Console.ReadLine()!);

                int quantidade = 1;

                Console.WriteLine($"=== Contrato {quantidade} ===");

                do
                {

                    Console.WriteLine("Date (DD/MM/YYYY): ");
                

                    DateTime dataContrato = DateTime.ParseExact(
                        Console.ReadLine()!,
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture
                    );


                    Console.WriteLine("Digite o valor recebido por hora: ");
                    double valorContrato = double.Parse(Console.ReadLine()!);

                    Console.WriteLine("Digite as horas trabalhadas: ");
                    int HoraContrato = int.Parse(Console.ReadLine()!);

                    HorasContrato cv = new HorasContrato(dataContrato, valorContrato, HoraContrato);

                    t1.AdicionarContrato(cv);

                    quantidade++;

                    Console.WriteLine("Contrato adicionado!.");


                }while(quantidade <= qtdContratos );

                Console.WriteLine("Digite o cpf do trabalhador para calcular renda: ");
                string cpf =  Console.ReadLine()!.ToLower().Trim();


                foreach(Trabalhador t in listaTrabalhadores)
                {
                    if(cpf == t.Cpf)
                    {
                        Console.WriteLine("digite o mes e ano para calcular a renda:");
                        string[] mesAno = Console.ReadLine()!.Split('/');

                        int mes =  int.Parse(mesAno[0]);
                        int ano = int.Parse(mesAno[1]);

                        double renda = t.Renda(mes, ano); 

                        Console.WriteLine("\n=== RELATÓRIO MENSAL ===");
                        Console.WriteLine("\n=== RELATÓRIO MENSAL ===");
                        Console.WriteLine($"Nome: {t.Nome}");
                        Console.WriteLine($"CPF: {t.Cpf}");
                        Console.WriteLine($"Departamento: {t.Departamento.NomeDepartamento}");
                        Console.WriteLine($"Renda: {renda}");

                    }
                }

                Console.WriteLine("Deseja sair?(s/n)");
                op = char.ToLower(char.Parse(Console.ReadLine()!));

                if(op == 's')
                {
                    Console.WriteLine("Saindo do programa...");
                }

            }while(op != 's');
            
            
        }

        
    }
}