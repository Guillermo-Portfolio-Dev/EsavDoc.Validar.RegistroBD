using EsavDoc.Validar.BD.Be.Commons;
using EsavDocValidar.BD.Da.Commons;
using System;
using System.Threading.Tasks;

namespace EsavDocValidar.BD.Br.Commons
{
    public class brConfiguracion : brGenerico
    {
        public async Task<beConfiguracionEmisor> Consultar(string ruc, string sede)
        {
            beConfiguracionEmisor resultado = new beConfiguracionEmisor();
            daConfiguracion consultar = new daConfiguracion();
            using (connApi)
            {
                try
                {
                    await connApi.OpenAsync();
                    resultado = await consultar.Obtener(connApi, ruc, sede);
                    connApi.Dispose();
                    connApi.Close();
                }
                catch (Exception ex)
                {

                    _ = LogAsync("ConsultarConfiguracionEmisor", ex);
                }
                finally
                {
                    if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
                }
            }

            return resultado;
        }
    }
}
