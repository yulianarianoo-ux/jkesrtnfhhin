using ReportViewerTarea.Datos;
using ReportViewerTarea.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReportViewerTarea.Logica
{
    public class AprendizL
    {
        public List<Aprendiz> MtListaAprendices()
        {
            AprendizD oAprendizD = new AprendizD();
            return oAprendizD.MtListaAprendices ();
        }
    }
}