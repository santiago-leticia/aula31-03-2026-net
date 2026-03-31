using System;
using System.Collections.Generic;
using System.Text;

namespace CollectionsAndExceptions.Entities
{
    //quando a classe é abstract 
    public abstract class Veiculo
    {
        public string Placa {  get; set; }
        public string Modelo { get; set; }
        public bool EstAlugado { get; protected set; }

        public Veiculo(string placa,string modelo) 
        {
            Placa = placa;
            Modelo = modelo;
            EstAlugado = true;
        }

        public abstract void RealizarAluguel() { }

    }
}
