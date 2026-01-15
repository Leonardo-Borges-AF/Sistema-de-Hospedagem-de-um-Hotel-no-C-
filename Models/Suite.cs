using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_de_Hospedagem_de_um_Hotel_no_C_.Models
{
    public class Suite
    {
        public Suite(){}
        public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }
        public string TipoSuite {get;set;}
        public int Capacidade {get;set;}
        public decimal ValorDiaria {get;set;}
    }
}