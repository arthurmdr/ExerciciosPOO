using System;
using System.Collections.Generic;
using System.Text;

namespace AppExercicio1POO.Model
{
    public class Locacao
    {
        //Locacao (idLocacao, idCarro, idCliente, valorLocado, dataInicio, dataFim)
        public int idLocacao;
        public int idCarro;
        public int idCliente;
        public double valorLocado;
        public DateTime dataInicio;
        public DateTime dataFim;
    }
}
