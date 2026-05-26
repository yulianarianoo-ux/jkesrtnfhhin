using ReportViewerTarea.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ReportViewerTarea.Datos
{
    public class AprendizD
    {
        public List<Aprendiz> MtListaAprendices()
        {
            List<Aprendiz> listaAprendices = new List<Aprendiz>();

            using (SqlConnection cn = ConexionDB.AbrirConexion())
            {
                cn.Open();

                string consulta = @"select
A.Id,
A.Nombre,
F.NumeroFicha,
F.Jornada,
P.NombrePrograma,
S.NombreSede,
CJ.Tarjeton
From Aprendiz A
INNER JOIN Ficha F ON F.Id= A.IdFicha
INNER JOIN Programa P ON P.Id=F.IdPrograma
INNER JOIN Sede S ON S.Id= F.IdSede
INNER JOIN CandidatoJornada CJ ON CJ.IdCandidato = A.Id;";

                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listaAprendices.Add(new Aprendiz
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Nombre = dr["Nombre"].ToString(),
                                NumeroFicha = Convert.ToInt32(dr["NumeroFicha"]),
                                Jornada = dr["Jornada"].ToString(),
                                NombrePrograma = dr["NombrePrograma"].ToString(),
                                NombreSede = dr["NombreSede"].ToString(),
                                Tarjeton = dr["Tarjeton"].ToString()

                            });

                        }
                    }
                }

            }
            return listaAprendices;
        }
    }
}