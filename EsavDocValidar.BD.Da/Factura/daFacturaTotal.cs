using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaTotal
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, FacturaTotalModel oFactura)
        {
            bool TransaccionCorrecta = true;
            if (oFactura.nameIGV == "IGV" && oFactura.tExonerada == 0 && oFactura.tExportacion == 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction
                    ))
                {

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoIGV != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoIGV);
                    if (oFactura.idIGV != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.idIGV);
                    if (oFactura.nameIGV != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameIGV);
                    if (oFactura.codeIGV != null) oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", oFactura.codeIGV);
                    if (oFactura.tIgv != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tIgv);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.nameGravada == "GRAVADO" && oFactura.tExonerada == 0 && oFactura.tExportacion == 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoGravada != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoGravada);
                    if (oFactura.codigotGravada != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.codigotGravada);
                    if (oFactura.nameGravada != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameGravada);
                    /*if (oFactura.codeGRT != null)*/
                    oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", "");
                    if (oFactura.tGravada != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tGravada);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);
                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tInafecta > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoInafecta != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoInafecta);
                    if (oFactura.codigotInafecta != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.codigotInafecta);
                    if (oFactura.nameInafecta != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameInafecta);
                    /*if (oFactura.codeINF != null)*/
                    oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", "");
                    if (oFactura.tInafecta != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tInafecta);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);
                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tGratuita > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoGratuita != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoGratuita);
                    if (oFactura.codigotGratuita != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.codigotGratuita);
                    if (oFactura.nameGratuita != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameGratuita);
                    /*if (oFactura.codeGRT != null)*/
                    oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", "");
                    if (oFactura.tGratuita != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tGratuita);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);
                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tExonerada > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoExonerada != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoExonerada);
                    if (oFactura.codigotExonerada != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.codigotExonerada);
                    if (oFactura.nameExonerada != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameExonerada);
                    if (oFactura.codeEXO != null) oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", oFactura.codeEXO);
                    if (oFactura.tExonerada != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tExonerada);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tIsc > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoISC != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoISC);
                    if (oFactura.idISC != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.idISC);
                    if (oFactura.nameISC != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameISC);
                    if (oFactura.codeISC != null) oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", oFactura.codeISC);
                    if (oFactura.tIsc != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tIsc);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tOtrosTributos > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoOTH != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoOTH);
                    if (oFactura.idOTH != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.idOTH);
                    if (oFactura.nameOTH != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameOTH);
                    if (oFactura.codeOTH != null) oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", oFactura.codeOTH);
                    if (oFactura.tOtrosTributos != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tOtrosTributos);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tExportacion > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoExportacion != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoExportacion);
                    if (oFactura.codigotExportacion != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.codigotExportacion);
                    if (oFactura.nameExportacion != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameExportacion);
                    /*if (oFactura.codeEXP != null)*/
                    oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", "");
                    if (oFactura.tExportacion != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tExportacion);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            if (oFactura.tIcbper > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaTotal_Guardar", oConnection, transaction))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                    if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFactura.IdEmisor);
                    if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFactura.serie);
                    if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFactura.numero);
                    //if (oFactura.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFactura.IdFactura);
                    //if (oFactura.IdTotal != 0) oCommand.Parameters.AddWithValue("@FTot_IdTotal", oFactura.IdTotal);
                    if (oFactura.tipoICBPER != null) oCommand.Parameters.AddWithValue("@FTot_Tipo", oFactura.tipoICBPER);
                    if (oFactura.idICBPER != null) oCommand.Parameters.AddWithValue("@FTot_ID", oFactura.idICBPER);
                    if (oFactura.nameICBPER != null) oCommand.Parameters.AddWithValue("@FTot_Name", oFactura.nameICBPER);
                    /*if (oFactura.codeEXP != null)*/
                    oCommand.Parameters.AddWithValue("@FTot_TaxTypeCode", "");
                    if (oFactura.tIcbper != 0) oCommand.Parameters.AddWithValue("@FTot_Amount", oFactura.tIcbper);
                    if (oFactura.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FTot_Amount@CurrencyID", oFactura.Amount_CurrencyID);
                    if (oFactura.Ca22_Id != null) oCommand.Parameters.AddWithValue("@Ca22_Id", oFactura.Ca22_Id);
                    if (oFactura.Ca53_Id != null) oCommand.Parameters.AddWithValue("@Ca53_Id", oFactura.Ca53_Id);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }

            return TransaccionCorrecta;
        }
    }
}
