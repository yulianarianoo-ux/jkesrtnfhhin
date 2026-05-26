using Microsoft.Reporting.WebForms;
using ReportViewerTarea.Logica;
using ReportViewerTarea.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ReportViewerTarea.Vista
{
    public partial class Reporte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Inicializaciones iniciales si se requieren
            }
        }

        // ✅ Nombre corregido para coincidir con el .aspx
        protected void ddlJornada_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Podés disparar el filtrado aquí también si querés
            // filtrado automático al cambiar el dropdown
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            string jornada = ddlJornada.SelectedValue;

            AprendizL oAprendiz = new AprendizL();
            List<Aprendiz> listaAprendices = oAprendiz.MtListaAprendices();

            // Filtrado condicional
            List<Aprendiz> listaFiltrada = jornada != "0"
                ? listaAprendices.Where(p => p.Jornada == jornada).ToList()
                : listaAprendices;

            // Configurar el ReportViewer
            ReportViewer1.LocalReport.ReportPath =
                Server.MapPath("~/ReporteProductos.rdlc"); // ✅ Ruta relativa con ~

            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("DataSet1", listaFiltrada)
            );

            ReportViewer1.LocalReport.Refresh();
        }
    }
}
