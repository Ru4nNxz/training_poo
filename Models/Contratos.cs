using System;
using System.Data.Common;
using EmpresasTrabalhadores;

namespace EmpresaContratos
{
    public class HorasContrato
    {

        public int Id {get; internal set; }
        
        public DateTime DataTrabalho;
        public double ValorHora;
        public int Horas;
        


        public HorasContrato(DateTime data, double valorHora, int horas)
        {
           
            DataTrabalho = data;
            ValorHora = valorHora;
            Horas = horas;
        }

        public double TotalValor()
        {
            return ValorHora * Horas;
        }

        public override string ToString()
        {
            return $"""
              Data(DD/MM/YYYY): {DataTrabalho}
              Valor Por Hora: {ValorHora}
              Horas trabalhadas: {Horas}
            """;
        }
    }
}