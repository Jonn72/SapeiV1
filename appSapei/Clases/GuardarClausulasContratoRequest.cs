using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace appSapei.Clases
{

    public class GuardarClausulasContratoRequest
    {
        public int IdPlantilla { get; set; }

        public List<ClausulaContratoRequest>
            Clausulas
        { get; set; }
    }


    public class ClausulaContratoRequest
    {
        public int IdClausula { get; set; }

        public string Texto { get; set; }
    }


}