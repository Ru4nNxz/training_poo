using System;
using EmpresasTrabalhadores;
using NivelTrabalho;
using Departamento;
using System.Globalization;
using EmpresaContratos;

namespace Empresa
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Digite o nome do trabalhador:  ");
            string NameTrab = Console.ReadLine()!;

            Console.WriteLine("Qual nivel de trabalho? ");
            Levels nivel = Enum.Parse<Levels>(Console.ReadLine()!);

            Console.WriteLine("Qual a base salarial? ");
            double baseSalarial = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

            Console.WriteLine("Qual departamento?");
            string nomeDep = Console.ReadLine()!;

            Departament dep = new(nomeDep);

            Trabalhador t1 = new Trabalhador(NameTrab, nivel, baseSalarial, dep);

            Console.WriteLine("Digite o valor recebido por hora: ");
            double valor = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Digite as horas trabalhadas: ");
            int horas = int.Parse(Console.ReadLine()!);

            HorasContrato cv = new HorasContrato(valor, horas);

            t1.AdicionarContrato(cv);

            Console.WriteLine(cv);

            Console.WriteLine("=== Renda por ano ===");

            Console.WriteLine("Digite o ano: ");
            int ano = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Digite o mês: ");
            int mes = int.Parse(Console.ReadLine()!);

            t1.Renda(ano, mes);

            Console.WriteLine(t1);

            Console.WriteLine("Remover contrato: ");
            string contrato = Console.ReadLine()!;

            t1.RemoverContrato(cv);

            
        }

        
    }
}