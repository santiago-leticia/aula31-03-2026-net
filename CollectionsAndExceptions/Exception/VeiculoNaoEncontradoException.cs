using System;
using System.Collections.Generic;
using System.Text;

namespace CollectionsAndExceptions.Exception
{
    //vAMOS PERSONALIZAR ESSA MENSAGEM


    //Erro quando a placa nao existe no sistema
    public class VeiculoNaoEncontradoException : System.Exception
    {
        public VeiculoNaoEncontradoException(string message) : base(message) 
            {
                
            }
    }

    //Erro quando o carro nao poder ser alugado (Ja alugado, Mecanico, lavando, funilaria, pintura, Borracharia)
    public class AluguelException : System.Exception
    {
        public AluguelException(string message) : base(message) { }
    }
}
