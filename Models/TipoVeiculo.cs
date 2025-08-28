using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_Estacionamento_com_C_.Models
{
    public class TipoVeiculo
    {
        public string Tipo { get; set; }


    public void Mostrar()
        {
            Console.WriteLine($"Seu modelo de veículo é: {Tipo}");
        }


    }
}