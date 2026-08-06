using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaTotal
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, BoletaTotalModel oBoleta)
        {
            bool TransaccionCorrecta = true;
            if (oBoleta.nameIGV == "IGV" && oBoleta.tExonerada == 0 && oBoleta.tExportacion == 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoIGV != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoIGV);
                    if (oBoleta.idIGV != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.idIGV);
                    if (oBoleta.nameIGV != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameIGV);
                    if (oBoleta.codeIGV != null) oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", oBoleta.codeIGV);
                    if (oBoleta.tIgv != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tIgv);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.nameGravada == "GRAVADO" && oBoleta.tGravada > 0 && oBoleta.tExonerada == 0 && oBoleta.tExportacion == 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoGravada != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoGravada);
                    if (oBoleta.codigotGravada != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.codigotGravada);
                    if (oBoleta.nameGravada != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameGravada);
                    oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", "");
                    if (oBoleta.tGravada != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tGravada);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);
                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.tInafecta > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoInafecta != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoInafecta);
                    if (oBoleta.codigotInafecta != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.codigotInafecta);
                    if (oBoleta.nameInafecta != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameInafecta);
                    /*if (oFactura.codeINF != null)*/
                    oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", "");
                    if (oBoleta.tInafecta != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tInafecta);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);
                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.tGratuita > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoGratuita != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoGratuita);
                    if (oBoleta.codigotGratuita != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.codigotGratuita);
                    if (oBoleta.nameGratuita != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameGratuita);
                    oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", "");
                    if (oBoleta.tGratuita != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tGratuita);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);
                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.tExonerada > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoExonerada != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoExonerada);
                    if (oBoleta.codigotExonerada != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.codigotExonerada);
                    if (oBoleta.nameExonerada != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameExonerada);
                    if (oBoleta.codeEXO != null) oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", oBoleta.codeEXO);
                    if (oBoleta.tExonerada != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tExonerada);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.tIsc > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoISC != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoISC);
                    if (oBoleta.idISC != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.idISC);
                    if (oBoleta.nameISC != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameISC);
                    if (oBoleta.codeISC != null) oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", oBoleta.codeISC);
                    if (oBoleta.tIsc != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tIsc);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.tOtrosTributos > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoOTH != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoOTH);
                    if (oBoleta.idOTH != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.idOTH);
                    if (oBoleta.nameOTH != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameOTH);
                    if (oBoleta.codeOTH != null) oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", oBoleta.codeOTH);
                    if (oBoleta.tOtrosTributos != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tOtrosTributos);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oBoleta.tExportacion > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoExportacion != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoExportacion);
                    if (oBoleta.codigotExportacion != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.codigotExportacion);
                    if (oBoleta.nameExportacion != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameExportacion);
                    oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", "");
                    if (oBoleta.tExportacion != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tExportacion);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }

            if (oBoleta.tIcbper > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaTotal_Guardar", oConnection, sqlTransaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                    if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoleta.IdEmisor);
                    if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoleta.serie);
                    if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoleta.numero);
                    if (oBoleta.tipoICBPER != null) oCommand.Parameters.AddWithValue("@BTot_Tipo", oBoleta.tipoICBPER);
                    if (oBoleta.idICBPER != null) oCommand.Parameters.AddWithValue("@BTot_ID", oBoleta.idICBPER);
                    if (oBoleta.nameICBPER != null) oCommand.Parameters.AddWithValue("@BTot_Name", oBoleta.nameICBPER);
                    oCommand.Parameters.AddWithValue("@BTot_TaxTypeCode", "");
                    if (oBoleta.tIcbper != 0) oCommand.Parameters.AddWithValue("@BTot_Amount", oBoleta.tIcbper);
                    if (oBoleta.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BTot_Amount@CurrencyID", oBoleta.Amount_CurrencyID);
                    if (oBoleta.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oBoleta.Ca22_Id);
                    if (oBoleta.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oBoleta.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }



            return TransaccionCorrecta;
        }

    }
}
