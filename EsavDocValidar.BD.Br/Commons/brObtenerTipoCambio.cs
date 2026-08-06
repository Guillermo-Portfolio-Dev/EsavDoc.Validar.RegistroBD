using EsavDocValidar.BD.Da.Commons;
using System;
using System.IO;

namespace EsavDocValidar.BD.Br.Commons
{
    public class brObtenerTipoCambio : brGenerico
    {
        public decimal Obtener(String Fecha, String Moneda)
        {
            daTipoCambio odaTipoCambio = new daTipoCambio();
            decimal cambio = 0;
            using (conn)
            {
                try
                {
                    conn.Open();
                    cambio = odaTipoCambio.fObtener(conn, Fecha, Moneda);
                }
                catch (Exception ex)
                {
                    using (StreamWriter log = new StreamWriter(ruta, true))
                    {
                        log.WriteLine(DateTime.Now.ToString());
                        log.WriteLine(ex.Message);
                        log.WriteLine(ex.StackTrace);
                        log.WriteLine("-----------------------------------");
                    }
                }
                finally
                {
                    if (conn.State == System.Data.ConnectionState.Open) conn.Close();
                }
            }


            return (cambio);
        }
    }
}
