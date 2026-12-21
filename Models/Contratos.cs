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
        


        public HorasContrato(double valorHora, int horas)
        {
           
            DataTrabalho = DateTime.Now;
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
              Data: {DataTrabalho}
              Valor Por Hora: {ValorHora}
              Horas trabalhadas: {Horas}
            """;
        }
    }
}