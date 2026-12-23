using System;
using NivelTrabalho;
using EmpresaContratos;
using Departamento;


namespace EmpresasTrabalhadores
{
    public class Trabalhador
    {
        public List<HorasContrato> listaContratos = new List<HorasContrato>();
        public string Nome {get; set; } = "";

        public string Cpf {get; set; } = "";
        public Levels NivelTrabalho {get; set; }
        public double BaseSalary;
        public Departament Departamento {get; private set; }


        public Trabalhador(string nome, string cpf, Levels nivel, double baseSalario, Departament depart)
        {
            Nome = nome;
            Cpf = cpf;
            NivelTrabalho = nivel;
            BaseSalary = baseSalario;
            Departamento = depart;
        }

        public override string ToString()
        {
            return $"""
              Nome: {Nome}
              Cpf: {Cpf}
              Nível: {NivelTrabalho}
              Departamento: {Departamento.NomeDepartamento}
              Salário: {BaseSalary}
            """;
           
        }

        int idIncrement = 0;


        public void AdicionarContrato(HorasContrato contract)
        {
            idIncrement++;
            contract.Id = idIncrement;
            listaContratos.Add(contract);
        }

        public void RemoverContrato(HorasContrato id)
        {
            listaContratos.Remove(id);
        }

        public double Renda(int mes, int ano)
        {

            double valorContratos = BaseSalary;

            foreach(HorasContrato contrato in listaContratos)
            {
                if(ano == contrato.DataTrabalho.Year && mes == contrato.DataTrabalho.Month)
                {
                    valorContratos += contrato.TotalValor();
                }
            }

            return valorContratos;
        }



    }

}