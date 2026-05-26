using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ReportViewerTarea.Datos
{
    public class ConexionDB
    {
        public static SqlConnection AbrirConexion()
        {
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new Exception("La cadena de conexión no está configurada correctamente.");
            }
            return new SqlConnection(cadena);
        }
    }
}