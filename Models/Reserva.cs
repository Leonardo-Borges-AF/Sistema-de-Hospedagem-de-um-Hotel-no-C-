using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_de_Hospedagem_de_um_Hotel_no_C_.Models
{
    public class Reserva
    {
        public Reserva(){}
        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public List<Pessoa> Hospedes {get;set;}
        public Suite suite {get;set;}
        public int DiasReservados { get; set; }
    }
}