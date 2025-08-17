using System;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.IO;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

[WebService(Namespace = "http://172.20.19.90/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Service : System.Web.Services.WebService
{
    Parameters oP = new Parameters();
    Engine oE = new Engine();
    Funciones func = new Funciones();
    public string cdgEmpresa;
    public string emisoraBanorte;

    public Service () {
        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    #region Ocupa flex

    //EXTRAE LA INFORMACION DE LOS REPORTES HISTORICOS DE REPORTE DE CREDITO 
    [WebMethod]
    public string getConsultaRepCreditoHist(string acred, string tipoRep)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CDGCL " +
                       ",TO_CHAR(FCONSULTA,'DD/MM/YYYY') FECHACONS, " +
                       ",TO_CHAR(FVIGENCIA,'DD/MM/YYYY') FECHAVIG " +
                       "FROM CONSULTA_REP_CREDITO " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCL = '" + acred + "' " +
                       "AND INSTCRED = '" + tipoRep + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LOS AJUSTES MANUALES 
    [WebMethod]
    public string getRepAjustesManuales(string fechaIni, string fechaFin)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string detAct = string.Empty;
        string detSig = string.Empty;
        Boolean band = true;
        decimal cantidad;
        decimal capital;
        decimal interes;
        decimal totalCant;
        decimal totalCap;
        decimal totalInt;
        int cont;
        int i;

        string query = "SELECT TO_CHAR(FPAGO, 'DD/MM/YYYY') FECHA_VALOR " +
                       ",GL.CDGCLNS CODIGO " +
                       ",NS.NOMBRE GRUPO " +
                       ",CASE WHEN GL.ESTATUS = 'RE' AND GL.CDGCB = '12' THEN GL.CICLO " +
                       "WHEN GL.ESTATUS = 'CG' THEN GL.CICLO " +
                       "ELSE '' " +
                       "END CICLO " +
                       ",GL.REFERENCIA " +
                       ",NVL(GL.CANTIDAD,0) CANTIDAD " +
                       ",NVL(CASE WHEN ESTATUS = 'CP' THEN (SELECT PAGADOCAP FROM MP WHERE CDGEM = '" + empresa + "' AND CLNS = 'G' AND ESTATUS <> 'E' AND TIPO = 'PD' AND CDGCLNS = GL.CDGCLNS AND FREALDEP = GL.FPAGO AND CDGCB = '12') " +
                       "WHEN ESTATUS = 'RE' AND CDGCB = '19' THEN  (SELECT PAGADOCAP FROM MP WHERE CDGEM = '" + empresa + "' AND CLNS = 'G' AND ESTATUS <> 'E' AND TIPO IN ('AC','AA') AND CDGCLNS = GL.CDGCLNS AND FREALDEP = GL.FPAGO) " +
                       "ELSE NULL END,0) CAPITAL " +
                       ",NVL(CASE WHEN ESTATUS = 'CP' THEN (SELECT PAGADOINT FROM MP WHERE CDGEM = '" + empresa + "' AND CLNS = 'G' AND ESTATUS <> 'E' AND TIPO = 'PD' AND CDGCLNS = GL.CDGCLNS AND FREALDEP = GL.FPAGO AND CDGCB = '12') " +
                       "WHEN ESTATUS = 'RE' AND CDGCB = '19' THEN (SELECT PAGADOINT FROM MP WHERE CDGEM = '" + empresa + "' AND CLNS = 'G' AND ESTATUS <> 'E' AND TIPO IN ('MI','CI') AND CDGCLNS = GL.CDGCLNS AND FREALDEP = GL.FPAGO) " +
                       "ELSE NULL END,0) INTERES " +
                       ", IB.NOMBRE BANCO " +
                       ",CB.NUMERO CUENTA " +
                       ",GL.CDGPE USUARIO " +
                       ",CASE WHEN GL.ESTATUS = 'RE' AND GL.CDGCB = '19' THEN 'ABONO A GARANTIA POR EXCEDENTE DE CREDITO' " +
                       "WHEN GL.ESTATUS = 'RE' AND GL.CDGCB = '12' THEN 'ABONO POR TRASPASO DE GARANTIA DE UN CICLO A OTRO (NETEO)' " +
                       "WHEN GL.ESTATUS = 'CP' THEN 'CARGO POR PAGO AL CREDITO DEL CLIENTE' " +
                       "WHEN GL.ESTATUS = 'CG' THEN 'CARGO POR TRASPASO DE GARANTIA DE UN CICLO A OTRO (NETEO)' " +
                       "ELSE CAT.DESCRIPCION " +
                       "END DETALLE " +
                       ",(SELECT CASE WHEN SUBSTR(fnCicloGpoXFecha(NS.CDGEM,NS.CODIGO,GL.FPAGO),1,1) = 'R' THEN ( " +
                       "SELECT NVL(TRIM(PE.PRIMAPE),'') || ' ' || NVL(TRIM(PE.SEGAPE),'') || ' ' || NVL(TRIM(PE.nombre1),'')|| ' ' || NVL(TRIM(PE.nombre2),'') " +
                       "FROM SN, PE " +
                       "WHERE SN.CDGEM = PE.CDGEM " +
                       "AND SN.CDGOCPE = PE.CODIGO " +
                       "AND SN.CDGEM = NS.CDGEM " +
                       "AND SN.CDGNS = NS.CODIGO " +
                       "AND SN.CICLO = fnCicloGpoXFecha(NS.CDGEM,NS.CODIGO,GL.FPAGO)) " +
                       "ELSE " +
                       "(SELECT NVL(TRIM(PE.PRIMAPE),'') || ' ' || NVL(TRIM(PE.SEGAPE),'') || ' ' || NVL(TRIM(PE.nombre1),'')|| ' ' || NVL(TRIM(PE.nombre2),'') " +
                       "FROM PRN, PE " +
                       "WHERE PRN.CDGEM = PE.CDGEM " +
                       "AND PRN.CDGOCPE = PE.CODIGO " +
                       "AND PRN.CDGEM = NS.CDGEM " +
                       "AND PRN.CDGNS = NS.CODIGO " +
                       "AND PRN.CICLO = fnCicloGpoXFecha(NS.CDGEM,NS.CODIGO,GL.FPAGO)) " +
                       "END " +
                       "FROM DUAL " +
                       ") ASESOR " +
            //--,GL.*, CAT.*
                       "FROM PAG_GAR_SIM GL, CAT_MOVS_GAR CAT, NS,CB, IB " +
                       "WHERE  GL.ESTATUS = CAT.CODIGO " +
                       "AND GL.CDGEM = NS.CDGEM " +
                       "AND GL.CDGCLNS = NS.CODIGO " +
                       "AND CB.CDGEM = IB.CDGEM " +
                       "AND CB.CDGIB = IB.CODIGO " +
                       "AND GL.CDGEM = CB.CDGEM " +
                       "AND GL.CDGCB = CB.CODIGO " +
                       "AND GL.CDGEM = '" + empresa + "' " +
                       "AND GL.FPAGO BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
            //--AND GL.CDGCB NOT IN ('02','03') 
                       "AND GL.ESTATUS NOT IN ('CA') " +
                       "AND NOT (GL.ESTATUS =  'RE' AND GL.CDGCB NOT IN ('12','19')) " +
            //--ORDER BY FPAGO, FREGISTRO, CDGCLNS, GL.CICLO
                       "UNION " +
                       "SELECT TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA_VALOR " +
            //",TO_CHAR(TRUNC(FTRANSAC),'DD/MM/YYYY') FECHA_OPERACION " +
                       ",CDGCLNS CODIGO " +
                       ",NS.NOMBRE GRUPO " +
                       ",MP.CICLO " +
                       ",NULL REFERENCIA " +
                       ",NVL(CANTIDAD,0) CANTIDAD " +
                       ",NVL(PAGADOCAP,0) CAPITAL " +
                       ",NVL(PAGADOINT,0) INTERES " +
                       ",NULL BANCO " +
                       ",NULL CUENTA " +
                       ",MP.ACTUALIZARPE USUARIO " +
                       ",REFERENCIA DETALLE " +
                       ",NVL(TRIM(PE.PRIMAPE),'') || ' ' || NVL(TRIM(PE.SEGAPE),'') || ' ' || NVL(TRIM(PE.nombre1),'')|| ' ' || NVL(TRIM(PE.nombre2),'') ASESOR " +
                       "FROM MP, NS, PRN, PE " +
                       "WHERE MP.CDGEM = NS.CDGEM " +
                       "AND MP.CDGCLNS = NS.CODIGO " +
                       "AND MP.CDGEM = PRN.CDGEM " +
                       "AND MP.CDGCLNS = PRN.CDGNS " +
                       "AND MP.CICLO = PRN.CICLO " +
                       "AND PRN.CDGEM = PE.CDGEM " +
                       "AND PRN.CDGOCPE = PE.CODIGO " +
                       "AND MP.CDGEM = '" + empresa + "' " +
                       "AND TIPO IN ('AA','CI','AC','MI') " +
                       "AND MP.FREALDEP BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                       "ORDER BY 12,1,2,3,5 ";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (res == 1)
        {
            cont = dref.Tables[0].Rows.Count;
            dsRepAjustes.dtAjustesDataTable dt = new dsRepAjustes.dtAjustesDataTable();
            try
            {
                cantidad = 0;
                capital = 0;
                interes = 0;
                totalCap = 0;
                totalInt = 0;
                totalCant = 0;

                if (cont > 0)
                {
                    for (i = 0; i < cont; i++)
                    {
                        band = true;
                        DataRow dr = dt.NewRow();
                        dr["FECHA_VALOR"] = dref.Tables[0].Rows[i]["FECHA_VALOR"].ToString();
                        //dr["FECHA_OPERACION"] = dref.Tables[0].Rows[i]["FECHA_OPERACION"].ToString();
                        dr["CDGNS"] = dref.Tables[0].Rows[i]["CODIGO"].ToString();
                        dr["GRUPO"] = dref.Tables[0].Rows[i]["GRUPO"].ToString();
                        dr["CICLO"] = dref.Tables[0].Rows[i]["CICLO"].ToString();
                        dr["REFERENCIA"] = dref.Tables[0].Rows[i]["REFERENCIA"].ToString();
                        dr["CANTIDAD"] = dref.Tables[0].Rows[i]["CANTIDAD"].ToString();
                        dr["CAPITAL"] = dref.Tables[0].Rows[i]["CAPITAL"].ToString();
                        dr["INTERES"] = dref.Tables[0].Rows[i]["INTERES"].ToString();
                        dr["BANCO"] = dref.Tables[0].Rows[i]["BANCO"].ToString();
                        dr["CUENTA"] = dref.Tables[0].Rows[i]["CUENTA"].ToString();
                        dr["USUARIO"] = dref.Tables[0].Rows[i]["USUARIO"].ToString();
                        dr["DETALLE"] = dref.Tables[0].Rows[i]["DETALLE"].ToString();
                        dr["ASESOR"] = dref.Tables[0].Rows[i]["ASESOR"].ToString();

                        cantidad += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());
                        capital += Convert.ToDecimal(dref.Tables[0].Rows[i]["CAPITAL"].ToString());
                        interes += Convert.ToDecimal(dref.Tables[0].Rows[i]["INTERES"].ToString());
                        totalCant += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());
                        totalCap += Convert.ToDecimal(dref.Tables[0].Rows[i]["CAPITAL"].ToString());
                        totalInt += Convert.ToDecimal(dref.Tables[0].Rows[i]["INTERES"].ToString());

                        dt.Rows.Add(dr);

                        if (i + 1 < cont)
                        {
                            detSig = dref.Tables[0].Rows[i + 1]["DETALLE"].ToString();
                        }
                        detAct = dref.Tables[0].Rows[i]["DETALLE"].ToString();

                        if (detSig != detAct)
                        {
                            DataRow dfec = dt.NewRow();
                            dfec["FECHA_VALOR"] = "--- SUBTOTAL ---";
                            dfec["CANTIDAD"] = cantidad;
                            dfec["CAPITAL"] = capital;
                            dfec["INTERES"] = interes;
                            dt.Rows.Add(dfec);
                            DataRow drLine = dt.NewRow();
                            dt.Rows.Add(drLine);
                            cantidad = 0;
                            capital = 0;
                            interes = 0;
                            band = false;
                        }
                    }
                    if (i == cont && band == true)
                    {
                        DataRow dfec = dt.NewRow();
                        dfec["FECHA_VALOR"] = "--- SUBTOTAL ---";
                        dfec["CANTIDAD"] = cantidad;
                        dfec["CAPITAL"] = capital;
                        dfec["INTERES"] = interes;
                        dt.Rows.Add(dfec);
                        DataRow drLine = dt.NewRow();
                        dt.Rows.Add(drLine);
                    }
                    DataRow dtot = dt.NewRow();
                    dtot["FECHA_VALOR"] = "--- TOTAL ---";
                    dtot["CANTIDAD"] = totalCant;
                    dtot["CAPITAL"] = totalCap;
                    dtot["INTERES"] = totalInt;
                    dt.Rows.Add(dtot);
                    ds.Tables.Add(dt);
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return "";
            }
            xml = ds.GetXml();
        }
        return xml;
    }

    [WebMethod]
    public string getRepAntSaldos(string fecha, string nivel, string tipoCart, string usuario, string nomUsuario, string region, string coord, string asesor)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();

        dsRepBandas.dtBandasDataTable dt = new dsRepBandas.dtBandasDataTable();

        string empresa = cdgEmpresa;
        string xml = "";
        int i;
        int contFilas;
        int iRes;
        try
        {
            iRes = oE.myExecuteNonQuery("SP_REP_ANT_SALDOS_BANDAS", CommandType.StoredProcedure, oP.ParamsBandas(empresa, Convert.ToDateTime(fecha), Convert.ToInt32(tipoCart), usuario, region, coord, asesor));

            string query = "SELECT RS.* " +
                           ",TO_CHAR(SYSDATE,'DD/MM/YYYY') FECHAIMP " +
                           ",TO_CHAR(SYSDATE,'HH24:MI:SS') HORAIMP " +
                           "FROM REP_ANT_SALDOS_BANDAS RS " +
                           "WHERE RS.CDGEM = '" + empresa + "' " +
                           "AND RS.CDGPE = '" + usuario + "'";

            iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

            contFilas = dref.Tables[0].Rows.Count;

            for (i = 0; i < contFilas; i++)
            {
                DataRow drBandas = dt.NewRow();
                drBandas["COD_REGIONAL"] = dref.Tables[0].Rows[i]["CDGRG"];
                drBandas["REGIONAL"] = dref.Tables[0].Rows[i]["NOMRG"];
                drBandas["COD_COORD"] = dref.Tables[0].Rows[i]["CDGCO"];
                drBandas["COORDINACION"] = dref.Tables[0].Rows[i]["NOMCO"];
                drBandas["COD_ASESOR"] = dref.Tables[0].Rows[i]["CDGOCPE"];
                drBandas["OF_CREDITO"] = dref.Tables[0].Rows[i]["NOMPE"];
                drBandas["COD_GRUPO"] = dref.Tables[0].Rows[i]["CDGCLNS"];
                drBandas["GRUPO"] = dref.Tables[0].Rows[i]["NOMCLNS"];
                drBandas["CICLO"] = dref.Tables[0].Rows[i]["CICLO"];
                drBandas["INICIO"] = Convert.ToDateTime(dref.Tables[0].Rows[i]["INICIO"]).ToString("dd/MM/yyyy");
                drBandas["SALDO_TOTAL"] = dref.Tables[0].Rows[i]["SALDOCAP"];
                drBandas["MORA_TOTAL"] = dref.Tables[0].Rows[i]["MORA_TOTAL"];
                drBandas["MORA_7"] = dref.Tables[0].Rows[i]["MORA1"];
                drBandas["MORA_15"] = dref.Tables[0].Rows[i]["MORA2"];
                drBandas["MORA_30"] = dref.Tables[0].Rows[i]["MORA3"];
                drBandas["MORA_60"] = dref.Tables[0].Rows[i]["MORA4"];
                drBandas["MORA_90"] = dref.Tables[0].Rows[i]["MORA5"];
                drBandas["MORA_120"] = dref.Tables[0].Rows[i]["MORA6"];
                drBandas["MORA_SUP_120"] = dref.Tables[0].Rows[i]["MORA7"];
                drBandas["MORATORIOS"] = dref.Tables[0].Rows[i]["MORATORIOS"];
                drBandas["SALDO_GL"] = dref.Tables[0].Rows[i]["SDOGARANTIA"];
                dt.Rows.Add(drBandas);
            }
            ds.Tables.Add(dt);
            xml = ds.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE OBTIENE LA INFORMACION DE LAS DISPOSICIONES DE CREDITO CORRESPONDIENTES AL FONDEO
    [WebMethod]
    public string getRepAsignaFondeo(string orgFond, string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strOrgFond = string.Empty;
        string strFecha = string.Empty;

        if (orgFond != "0")
            strOrgFond = "AND D.CDGORF = '" + orgFond + "' ";
        if (fecha != "" && fecha != null)
            strFecha = "AND D.FDISPOSICION <= '" + fecha + "' ";

        string query = "SELECT D.CDGORF " +
                       ",NOMBREC(NULL,NULL,'I','N',ORF.NOMBRE1,ORF.NOMBRE2,ORF.PRIMAPE,ORF.SEGAPE) ORGFOND " +
                       ",D.CDGLC " +
                       ",LC.DESCRIPCION LINEACRED " +
                       ",D.CODIGO CDGDISP " +
                       ",D.DESCRIPCION " +
                       ",D.CANTIDAD " +
                       ",TO_CHAR(D.FDISPOSICION,'DD/MM/YYYY') FDISP " +
                       ",D.PLAZO " +
                       ",D.CONTRATO " +
                       ",D.GRACIACAP " +
                       ",D.GRACIAINT " +
                       ",DECODE(D.PAGOCAP,'M','Mensual' " +
                                        ",'B','Bimestral' " +
                                        ",'T','Trimestral' " +
                                        ",'C','Cuatrimestral' " +
                                        ",'S','Semestral' " +
                                        ",'A','Anual') CAPITAL " +
                       ",DECODE(D.PAGOINT,'M','Mensual' " +
                                        ",'B','Bimestral' " +
                                        ",'T','Trimestral' " +
                                        ",'C','Cuatrimestral' " +
                                        ",'S','Semestral' " +
                                        ",'A','Anual') INTERES " +
                       ",FNMARCADISPOSICION(D.CDGEM,D.CDGORF,D.CDGLC,D.CODIGO) MARCADO " +
                       ",(D.CANTIDAD - FNMARCADISPOSICION(D.CDGEM,D.CDGORF,D.CDGLC,D.CODIGO)) SALDO " +
                       ",LC.MONTOMAX " +
                       ",VTI.TASA " +
                       "FROM DISPOSICION D, ORF, LC, VTI " +
                       "WHERE D.CDGEM = '" + empresa + "' " +
                       strOrgFond +
                       strFecha +
                       "AND ORF.CDGEM = D.CDGEM " +
                       "AND ORF.CODIGO = D.CDGORF " +
                       "AND LC.CDGEM = D.CDGEM " +
                       "AND LC.CDGORF = D.CDGORF " +
                       "AND LC.CODIGO = D.CDGLC " +
                       "AND VTI.CDGEM = LC.CDGEM " +
                       "AND VTI.CDGTI = LC.CDGTI";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA BITACORA DE OPERACIONES
    [WebMethod]
    public string getRepBitacoraOp(string fechaIni, string fechaFin)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT BO.* " +
                       ",TO_CHAR(BO.FREGISTRO, 'DD/MM/YYYY') FECREG " +
                       ",TO_CHAR(BO.FREGISTRO,'HH24:MI:SS') AS HORAREG " +
                       ",NOMBREC(NULL,NULL,NULL,'A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) USUARIO " +
                       ",(CASE WHEN BO.CDGNS <> '-' THEN " +
                                  "(SELECT NS.NOMBRE " +
                                    "FROM NS " +
                                   "WHERE NS.CDGEM = BO.CDGEM " +
                                     "AND NS.CODIGO = BO.CDGNS) " +
                             "ELSE '' END) GRUPO " +
                       ",(CASE WHEN BO.CDGCL IS NOT NULL THEN " +
                                 "(SELECT NOMBREC(NULL,NULL,NULL,'A',CL.NOMBRE1,CL.NOMBRE2,CL.PRIMAPE,CL.SEGAPE) " +
                                    "FROM CL " +
                                   "WHERE CL.CDGEM = BO.CDGEM " +
                                     "AND CL.CODIGO = BO.CDGCL) " +
                             "ELSE '' END) ACRED " +
                       ",CO.NOMBRE COORD " +
                       ",AO.DESCRIPCION " +
                       "FROM BITACORA_OPERACION BO, PE, CO, CAT_ACT_OPERACION AO " +
                       "WHERE BO.CDGEM = '" + empresa + "' " +
                       "AND TRUNC(BO.FREGISTRO) BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                       "AND BO.ESTATUS = 'RE' " +
                       "AND PE.CDGEM = BO.CDGEM " +
                       "AND PE.CODIGO = BO.CDGPE " +
                       "AND CO.CDGEM = BO.CDGEM " +
                       "AND CO.CODIGO = BO.CDGCO " +
                       "AND AO.CODIGO = BO.CDGACT " +
                       "ORDER BY SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE CHEQUES CANCELADOS
    [WebMethod]
    public string getRepChequeCanc(string fecIni, string fecFin, int impreso, int preimp)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryEstatus = string.Empty;

        try
        {
            if (impreso == 1)
                queryEstatus = "'IM', 'IG'";
            if (preimp == 1)
                queryEstatus += (queryEstatus != "" ? "," : "") + "'PR'";

            string query = "SELECT TO_CHAR(CC.FCANCELA,'DD/MM/YYYY') FECHA " +
                           ",CC.NOCHEQUE " +
                           ",CC.CANTIDAD " +
                           ",DECODE(ESTATUS,'PR','PREIMPRESO','IM','IMPRESO','IG','IMPRESO') SITUACION " +
                           ",DECODE(ESTATUS,'IM','DESEMBOLSO','IG','DEV. GARANTIA') TIPO " +
                           ",IB.NOMBRE BANCO " +
                           ",CC.CDGCB " +
                           ",CB.NUMERO CUENTA " +
                           ",CC.CDGCO " +
                           ",CO.NOMBRE NOMCO " +
                           ",CC.CDGPE " +
                           ",NOMBREC(NULL,NULL,NULL,'A',A.NOMBRE1,A.NOMBRE2,A.PRIMAPE,A.SEGAPE) NOMPE " +
                           "FROM CHEQUE_CANCELADO CC, CB, IB, CO, PE A " +
                           "WHERE CC.CDGEM = '" + empresa + "' " +
                           "AND CC.ESTATUS IN (" + queryEstatus + ") " +
                           "AND CC.FCANCELA BETWEEN '" + fecIni + "' AND '" + fecFin + "' " +
                           "AND CC.CDGEM = CB.CDGEM " +
                           "AND CC.CDGCB = CB.CODIGO " +
                           "AND CB.CDGEM = IB.CDGEM " +
                           "AND CB.CDGIB = IB.CODIGO " +
                           "AND CO.CDGEM = CC.CDGEM " +
                           "AND CO.CODIGO = CC.CDGCO " +
                           "AND A.CDGEM = CC.CDGEM " +
                           "AND A.CODIGO = CC.CDGPE " +
                           "ORDER BY CC.FCANCELA";

            int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

            if (dref.Tables[0].Rows.Count > 0)
            {
                DataRow dtot = dref.Tables[0].NewRow();
                dtot["FECHA"] = "-- TOTAL --";
                dtot["NOCHEQUE"] = Convert.ToDecimal(dref.Tables[0].Compute("Count(NOCHEQUE)", ""));
                if (impreso == 1)
                    dtot["CANTIDAD"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(CANTIDAD)", ""));
                dref.Tables[0].Rows.Add(dtot);
            }
            if (res == 1)
                xml = dref.GetXml();
            return xml;
        }
        catch (Exception e)
        {
            string msg = e.Message;
            return "";
        }
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE CHEQUES IMPRESOS
    [WebMethod]
    public string getRepChequeImpreso(string fecIni, string fecFin, string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryEstatus = string.Empty;

        try
        {
            int iRes = oE.myExecuteNonQuery("SP_REP_CHEQUE_IMP", CommandType.StoredProcedure, oP.ParamsChqImp(empresa, fecIni, fecFin, usuario));

            string query = "SELECT TO_CHAR(FMOVIMIENTO, 'DD/MM/YYYY') FECMOV " +
                           ",CDGNS CODGRUPO " +
                           ",NOMNS GRUPO " +
                           ",CICLO " +
                           ",TO_CHAR(FECHA, 'DD/MM/YYYY') FINICIO " +
                           ",TIPO " +
                           ",CDGCO  " +
                           ",NOMCO " +
                           ",CDGCL " +
                           ",NOMCL CLIENTE " +
                           ",NOCHEQUE " +
                           ",CANTIDAD " +
                           ",CDGIB BANCO " +
                           ",CUENTA " +
                           ",CDGOCPE " +
                           ",NOMOCPE " +
                           "FROM REP_CHEQUE_IMP " +
                           "WHERE CDGEM = '" + empresa + "' " +
                           "AND CDGPE = '" + usuario + "' " +
                           "ORDER BY FMOVIMIENTO";

            int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

            if (dref.Tables[0].Rows.Count > 0)
            {
                DataRow dtot = dref.Tables[0].NewRow();
                dtot["FECMOV"] = "-- TOTAL --";
                dtot["NOCHEQUE"] = Convert.ToDecimal(dref.Tables[0].Compute("Count(NOCHEQUE)", ""));
                dtot["CANTIDAD"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(CANTIDAD)", ""));
                dref.Tables[0].Rows.Add(dtot);
            }

            if (res == 1)
                xml = dref.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE EXTRAE LA INFORMACION GENERADA DURANTE LA EJECUCION DEL PROCESO DE CIERRE DE DIA
    [WebMethod]
    public string getRepCierreDia(string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryEstatus = string.Empty;

        string query = "SELECT TCD.* " +
                       ",TO_CHAR(TCD.FECHA_CALC,'DD/MM/YYYY') FFECHA_CALC " +
                       ",TO_CHAR(TCD.FECHA_LIQUIDA,'DD/MM/YYYY') FFECHA_LIQUIDA " +
                       ",TO_CHAR(TCD.INICIO,'DD/MM/YYYY') FINICIO " +
                       ",TO_CHAR(TCD.FIN,'DD/MM/YYYY') FFIN " +
                       "FROM TBL_CIERRE_DIA TCD " +
                       "WHERE TCD.CDGEM = '" + empresa + "' " +
                       "AND TCD.FECHA_CALC = '" + fecha + "'";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (res == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE CIFRAS CONTROL CONTABLES
    [WebMethod]
    public string getRepCifrasControl(string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryEstatus = string.Empty;

        string query = "SELECT CASE WHEN TIPO = 1 THEN " +
                                        "'POLIZA DE DESEMBOLSO' " +
                                   "WHEN TIPO = 2 THEN " +
                                        "'POLIZA DE DEVENGO' " +
                                   "WHEN TIPO = 3 THEN " +
                                        "'POLIZA DE CHEQUES' " +
                                   "WHEN TIPO = 4 THEN " +
                                        "'POLIZA DE PAGOS' " +
                                   "WHEN TIPO = 5 THEN " +
                                        "'POLIZA DE CHEQUES CANCELADOS' " +
                                   "WHEN TIPO = 6 THEN " +
                                        "'POLIZA DE DEVOLUCION' " +
                                   "END NOMBRE " +
                       ",TIPOPOLIZA " +
                       ",NUMPOLIZA " +
                       ",COUNT(*) REGISTROS " +
                       ",SUM(CARGO) SUM_CARGOS " +
                       ",SUM(ABONO) SUM_ABONOS " +
                       "FROM layoutpolizas a " +
                       "WHERE a.fpoliza = '" + fecha + "' " +
                       "AND A.ORDEN <> 1 " +
                       "AND a.fregistro = (SELECT MAX (fregistro) " +
                                          "FROM layoutpolizas " +
                                          "WHERE fpoliza = '" + fecha + "' " +
                                          "AND tipopoliza = a.tipopoliza " +
                                          "AND tipo = a.tipo) " +
                       "GROUP BY FPOLIZA, TIPOPOLIZA, NUMPOLIZA, TIPO, FREGISTRO";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (res == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE CIFRAS CONTROL OPERATIVAS
    [WebMethod]
    public string getRepCifrasControlOperac(string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryEstatus = string.Empty;

        string query = "SELECT * FROM (SELECT 'DESEMBOLSO' NOMBRE " +
                                      ",COUNT(*) REGISTROS " +
                                      ",NVL(SUM(CANTENTRE),0) IMPORTE " +
                                      ",NULL CARTERA " +
                                      ",NULL CAPITAL " +
                                      ",NULL INTERES " +
                                      ",NULL GARANTIA " +
                                      ",NULL NOIDEN " +
                                      "FROM PRN " +
                                      "WHERE CDGEM = '" + empresa + "' " +
                                      "AND INICIO = '" + fecha + "' " +
                                      "UNION " +
                                      "SELECT 'DEVENGO DIARIO' NOMBRE " +
                                      ",COUNT(*) REGISTROS " +
                                      ",NVL(SUM(DEV_DIARIO),0) IMPORTE " +
                                      ",NULL CARTERA " +
                                      ",NULL CAPITAL " +
                                      ",NULL INTERES " +
                                      ",NULL GARANTIA " +
                                      ",NULL NOIDEN " +
                                      "FROM DEVENGO_DIARIO " +
                                      "WHERE CDGEM = '" + empresa + "' " +
                                      "AND FECHA_CALC = '" + fecha + "' " +
                                      "AND ESTATUS = 'RE' " +
                                      "UNION " +
                                      "SELECT 'DEVOLUCION PARCIAL/TOTAL' nombre " +
                                      ",COUNT(*) " +
                                      ",(sum(cantidad) + sum(monto_interes)) IMPORTE " +
                                      ",(sum(cantidad) + sum(monto_interes)) CARTERA " +
                                      ",sum(cantidad) capital " +
                                      ",sum(monto_interes) interes " +
                                      ",NULL GARANTIA " +
                                      ",NULL NOIDEN " +
                                      "FROM (SELECT (SELECT SUM(CANTAUTOR) " +
                                                    "FROM PRC " +
                                                    "WHERE CDGEM = PRN.CDGEM " +
                                                    "AND CDGNS = PRN.CDGNS " +
                                                    "AND CICLO = PRN.CICLO " +
                                                    "AND TRUNC(ENTREGA) = '" + fecha + "' " +
                                                    "AND SITUACION = 'D') CANTIDAD, " +
                                                    "(SELECT SUM (ABS (dev_diario)) " +
                                                    "FROM devengo_diario " +
                                                    "WHERE cdgem = prN.cdgem " +
                                                    "AND cdgns = prN.cdgns " +
                                                    "AND ciclo = prN.ciclo " +
                                                    "AND fecha_calc = '" + fecha + "' " +
                                                    "AND estatus = 'DE') MONTO_INTERES " +
                                            "FROM PRN " +
                                            "WHERE PRN.CDGEM = '" + empresa + "' " +
                                            "AND CDGNS || CICLO IN (SELECT CDGNS || CICLO " +
                                                                   "FROM PRC " +
                                                                   "WHERE CDGEM = PRN.CDGEM " +
                                                                   "AND TRUNC(PRC.ENTREGA) = '" + fecha + "' " +
                                                                   "AND PRC.SITUACION = 'D')) " +
                                      "UNION " +
                                      "SELECT NOMBRE " +
                                      ",(SUM(REGPAGOS) + SUM(REGGL) + SUM(REGPDI)) REGISTROS " +
                                      ",(NVL(SUM(PAGO),0) + NVL(SUM(GARANTIA),0) + NVL(SUM(NOIDEN),0)) IMPORTE " +
                                      ",SUM(PAGO) " +
                                      ",SUM(CAPITAL) " +
                                      ",SUM(INTERES) " +
                                      ",SUM(GARANTIA) " +
                                      ",SUM(NOIDEN) " +
                                      "FROM ((SELECT 'DEPOSITOS' NOMBRE " +
                                             ",COUNT(*) REGPAGOS " +
                                             ",NVL(SUM(CANTIDAD),0) PAGO " +
                                             ",NVL(SUM(PAGADOCAP),0) CAPITAL " +
                                             ",NVL(SUM(PAGADOINT),0) INTERES " +
                                             ",NULL REGGL " +
                                             ",NULL GARANTIA " +
                                             ",NULL REGPDI " +
                                             ",NULL NOIDEN " +
                                             "FROM MP " +
                                             "WHERE CDGEM = '" + empresa + "' " +
                                             "AND FREALDEP = '" + fecha + "' " +
                                             "AND TIPO = 'PD' " +
                                             "AND ESTATUS <> 'E' " +
                                             "AND CDGCB <> '12') " +
                                             "UNION " +
                                             "(SELECT 'DEPOSITOS' NOMBRE " +
                                             ",NULL REGPAGOS " +
                                             ",NULL PAGO " +
                                             ",NULL CAPITAL " +
                                             ",NULL INTERES " +
                                             ",COUNT(*) REGGL " +
                                             ",NVL(SUM(CANTIDAD),0) GARANTIA " +
                                             ",NULL REGPDI " +
                                             ",NULL NOIDEN " +
                                             "FROM PAG_GAR_SIM " +
                                             "WHERE CDGEM = '" + empresa + "' " +
                                             "AND FPAGO = '" + fecha + "' " +
                                             "AND ESTATUS = 'RE' " +
                                             "AND CDGCB NOT IN ('12','19')) " +
                                             "UNION " +
                                             "(SELECT 'DEPOSITOS' NOMBRE " +
                                             ",NULL REGPAGOS " +
                                             ",NULL PAGO " +
                                             ",NULL CAPITAL " +
                                             ",NULL INTERES " +
                                             ",NULL REGGL " +
                                             ",NULL GARANTIA " +
                                             ",COUNT(*) REGPDI " +
                                             ",SUM(CANTIDAD) NOIDEN " +
                                             "FROM PDI " +
                                             "WHERE CDGEM = '" + empresa + "' " +
                                             "AND FDEPOSITO = '" + fecha + "' " +
                                             "AND ESTATUS <> 'CA')) " +
                                      "GROUP BY NOMBRE " +
                                      "UNION " +
                                      "SELECT 'CHEQUES CANCELADOS' NOMBRE " +
                                      ",COUNT(*) REGISTROS " +
                                      ",NVL(SUM(CANTIDAD),0) IMPORTE " +
                                      ",NULL CARTERA " +
                                      ",NULL CAPITAL " +
                                      ",NULL INTERES " +
                                      ",NULL GARANTIA " +
                                      ",NULL NOIDEN " +
                                      "FROM CHEQUE_CANCELADO " +
                                      "WHERE CDGEM = '" + empresa + "' " +
                                      "AND FCANCELA = '" + fecha + "' " +
                                      "AND ESTATUS IN ('IM','IG') " +
                                      "UNION " +
                                      "SELECT 'CHEQUES IMPRESOS' NOMBRE " +
                                      ",COUNT(*) REGISTROS " +
                                      ",NVL(SUM(MONTO),0) IMPORTE " +
                                      ",NULL CARTERA " +
                                      ",NULL CAPITAL " +
                                      ",NULL INTERES " +
                                      ",NULL GARANTIA " +
                                      ",NULL NOIDEN " +
                                      "FROM (SELECT CASE WHEN PRC.SITUACION = 'E' THEN " +
                                                         "PRC.CANTENTRE " +
                                                         "ELSE " +
                                                         "PRC.CANTAUTOR END MONTO " +
                                            ",PRC.NOCHEQUE " +
                                            ",PRC.CDGCL " +
                                            "FROM PRC, PRN " +
                                            "WHERE PRC.CDGEM = PRN.CDGEM " +
                                            "AND PRC.CDGNS = PRN.CDGNS " +
                                            "AND PRC.CICLO = PRN.CICLO " +
                                            "AND PRC.CDGEM = '" + empresa + "' " +
                                            "AND PRN.INICIO = '" + fecha + "' " +
                                            "AND PRC.FEXP <= '" + fecha + "' " +
                                            "UNION " +
                                            "SELECT ABS(CANTIDAD) MONTO " +
                                            ",NOCHEQUE " +
                                            ",CDGCL " +
                                            "FROM PAG_GAR_SIM PGS " +
                                            "WHERE PGS.CDGEM = '" + empresa + "' " +
                                            "AND PGS.FPAGO = '" + fecha + "' " +
                                            "AND PGS.CLNS = 'G' " +
                                            "AND PGS.ESTATUS IN ('DE','DS','DC') " +
                                            "AND NOCHEQUE IS NOT NULL " +
                                            "AND PGS.FEXPCHEQUE <= '" + fecha + "' " +
                                            "UNION " +
                                            "SELECT CC.CANTIDAD MONTO, " +
                                            "CC.NOCHEQUE, " +
                                            "CC.CDGCL " +
                                            "FROM PRN, PRC, CHEQUE_CANCELADO CC " +
                                            "WHERE PRN.CDGEM = '" + empresa + "' " +
                                            "AND PRN.INICIO = '" + fecha + "' " +
                                            "AND PRC.CDGEM = PRN.CDGEM " +
                                            "AND PRC.CDGNS = PRN.CDGNS " +
                                            "AND PRC.CICLO = PRN.CICLO " +
                                            "AND CC.CDGEM = PRC.CDGEM " +
                                            "AND CC.CDGNS = PRC.CDGNS " +
                                            "AND CC.CICLO = PRC.CICLO " +
                                            "AND CC.CDGCL = PRC.CDGCL " +
                                            "AND CC.FCANCELA = '" + fecha + "' " +
                                            "UNION " +
                                            "SELECT CC.CANTIDAD MONTO, " +
                                            "CC.NOCHEQUE, " +
                                            "CC.CDGCL " +
                                            "FROM PAG_GAR_SIM PGS, CHEQUE_CANCELADO CC " +
                                            "WHERE  PGS.CDGEM = '" + empresa + "' " +
                                            "AND PGS.FPAGO = '" + fecha + "' " +
                                            "AND PGS.CLNS = 'G' " +
                                            "AND PGS.ESTATUS IN ('DE','DC','DS') " +
                                            "AND CC.CDGEM = PGS.CDGEM " +
                                            "AND CC.CDGNS = PGS.CDGCLNS " +
                                            "AND CC.CICLO = PGS.CICLO " +
                                            "AND ABS(CC.CANTIDAD) = ABS(PGS.CANTIDAD) " +
                                            "AND CC.ESTATUS = 'IG' " +
                                            "AND CC.FCANCELA = '" + fecha + "' " +
                                            "UNION " +
                                            "SELECT CC.CANTIDAD MONTO, " +
                                            "CC.NOCHEQUE, " +
                                            "CC.CDGCL " +
                                            "FROM PRN, PRC, CHEQUE_CANCELADO CC " +
                                            "WHERE PRN.CDGEM = '" + empresa + "' " +
                                            "AND PRN.INICIO < '" + fecha + "' " +
                                            "AND PRC.CDGEM = PRN.CDGEM " +
                                            "AND PRC.CDGNS = PRN.CDGNS " +
                                            "AND PRC.CICLO = PRN.CICLO " +
                                            "AND CC.CDGEM = PRC.CDGEM " +
                                            "AND CC.CDGNS = PRC.CDGNS " +
                                            "AND CC.CICLO = PRC.CICLO " +
                                            "AND CC.CDGCL = PRC.CDGCL " +
                                            "AND CC.FCANCELA = '" + fecha + "' " +
                                            "AND PRC.SITUACION <> 'D' " +
                                            "UNION " +
                                            "SELECT CC.CANTIDAD MONTO, " +
                                            "CC.NOCHEQUE, " +
                                            "CC.CDGCL " +
                                            "FROM PAG_GAR_SIM PGS, CHEQUE_CANCELADO CC " +
                                            "WHERE  PGS.CDGEM = '" + empresa + "' " +
                                            "AND PGS.FPAGO < '" + fecha + "' " +
                                            "AND PGS.CLNS = 'G' " +
                                            "AND PGS.ESTATUS IN ('DE','DC','DS') " +
                                            "AND CC.CDGEM = PGS.CDGEM " +
                                            "AND CC.CDGNS = PGS.CDGCLNS " +
                                            "AND CC.CICLO = PGS.CICLO " +
                                            "AND ABS(CC.CANTIDAD) = ABS(PGS.CANTIDAD) " +
                                            "AND CC.ESTATUS = 'IG' " +
                                            "AND PGS.NOCHEQUE <> CC.NOCHEQUE " +
                                            "AND CC.FCANCELA = '" + fecha + "'))";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (res == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE CIFRAS CONTROL OPERATIVAS
    [WebMethod]
    public string getRepCirculoCredito(string fecIni, string fecFin, string usuario)
    {
        DataSet dref = new DataSet();
        int cont = 0;
        string xml = "";
        string empresa = cdgEmpresa;
        string status = string.Empty;

        int iRes = oE.myExecuteNonQuery(ref status, "SP_REP_CIRC_CRED", CommandType.StoredProcedure,
                 oP.ParamsCirculoCredito(empresa, fecIni, fecFin, usuario));

        string query = "SELECT * " +
                       "FROM REP_CIRCULO_CRED RCC " +
                       "WHERE RCC.CDGEM = '" + empresa + "' " +
                       "AND RCC.CVE_USUARIO = '" + usuario + "' " +
                       "ORDER BY RCC.FEC_CIERRE_CTA, RCC.CTA_ACTUAL";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);
        cont = dref.Tables[0].Rows.Count;

        if (cont > 0)
        {
            dref.Tables[0].Rows[0]["TOT_SDOS_ACT"] = Convert.ToInt32(dref.Tables[0].Compute("Sum(SALDO)", ""));
            dref.Tables[0].Rows[0]["TOT_SDOS_VENC"] = Convert.ToInt32(dref.Tables[0].Compute("Sum(SALDO_VENCIDO)", ""));
            dref.Tables[0].Rows[0]["TOT_NOM_REP"] = cont;
            dref.Tables[0].Rows[0]["TOT_DIR_REP"] = cont;
            dref.Tables[0].Rows[0]["TOT_EMP_REP"] = cont;
            dref.Tables[0].Rows[0]["TOT_CTA_REP"] = cont;
            dref.Tables[0].Rows[0]["NOM_OTOR"] = "PORTAFOLIO DE OPORTUNIDADES";
            dref.Tables[0].Rows[0]["DIR_DEVOL"] = "AV INSURGENTES SUR 716 PISO 12 COL DEL VALLE DEL BENITO JUAREZ CP 03100";
        }

        if (res == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION GENERAL DE LOS CLIENTES
    [WebMethod]
    public string getRepClientes(string region, string coord, string asesor)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryAsesor = string.Empty;
        string queryCoord = string.Empty;

        try
        {
            if (coord != "000")
                queryCoord = "AND PRN.CDGCO = '" + coord + "' ";
            if (asesor != "000000")
                queryAsesor = "AND PRN.CDGOCPE = '" + asesor + "' ";

            string query = "SELECT DISTINCT PRN.CDGCO COD_SUC " +
                           ",CO.NOMBRE SUCURSAL " +
                           ",CO.CDGRG COD_REG " +
                           ",RG.NOMBRE REGION " +
                           ",PRN.CDGNS COD_GPO " +
                           ",NS.NOMBRE GRUPO " +
                           ",PRN.CICLO " +
                           ",PE.CODIGO COD_ASESOR " +
                           ",NOMBREC(NULL, NULL, 'I', 'A', PE.NOMBRE1, PE.NOMBRE2, PE.PRIMAPE, PE.SEGAPE) ASESOR " +
                           ",PRC.CDGCL COD_CTE " +
                           ",CL.PRIMAPE PATERNO " +
                           ",CL.SEGAPE MATERNO " +
                           ",CL.NOMBRE1 || ' ' || CL.NOMBRE2 NOMBRE_S " +
                           ",TO_CHAR(CL.NACIMIENTO,'DD/MM/YYYY') FECHA_NACIMIENTO " +
                           ",CL.SEXO " +
                           ",TRUNC((months_between(sysdate, CL.NACIMIENTO))/12) EDAD " +
                           ",DECODE(NVL(CL.EDOCIVIL,''), 'S', 'Soltero', " +
                                                        "'C', 'Casado', " +
                                                        "'U', 'Unión Libre', " +
                                                        "'D', 'Divorciado', " +
                                                        "'V', 'Viudo', " +
                                                        "'', '') AS EDO_CIVIL " +
                           ",CL.CALLE " +
                           ",MU.NOMBRE MUNICIPIO " +
                           ",EF.NOMBRE ENTIDAD_F " +
                           ",COL.CDGPOSTAL " +
                           ",CL.TELEFONO " +
                           ",DECODE(NVL(CL.NIVESCOLAR,''), 'U', 'TECNICO SUPERIOR', " +
                                                          "'R', 'MAESTRIA', " +
                                                          "'P', 'PRIMARIA', " +
                                                          "'B', 'PREPARATORIA', " +
                                                          "'C', 'CARRERA CORTA', " +
                                                          "'T', 'TECNICO', " +
                                                          "'N', 'NINGUNA', " +
                                                          "'S', 'SECUNDARIA', " +
                                                          "'L', 'LICENCIATURA', " +
                                                          "'O', 'DOCTORADO', " +
                                                          "'', 'NINGUNA') AS ESCOLARIDAD " +
                           ",CL.RFC " +
                           ",CL.CURP " +
                           ",DECODE(NVL(PRC.SITUACION,''), 'L', 'Liquidado', " +
                                                          "'E', 'Entregado', " +
                                                          "'A', 'Aut. Cartera', " +
                                                          "'T', 'Aut. Tesoreria', " +
                                                           "'', '') AS SITUACION " +
                           ",PRC.CANTENTRE CANT_ENTRE " +
                           ",LO.NOMBRE LOCALIDAD " +
                           ",COL.NOMBRE COLONIA " +
                           ",PI.NOMBRE PROYECTO " +
                           "FROM PRN, NS, PRC, CL, CO, COL, LO, MU, PI, AE, SC, EF, PE, RG " +
                           "WHERE PRN.CDGEM = NS.CDGEM " +
                           "AND PRN.CDGNS = NS.CODIGO " +
                           "AND PRN.CDGEM = PRC.CDGEM " +
                           "AND PRN.CDGNS = PRC.CDGNS " +
                           "AND PRN.CICLO = PRC.CICLO " +
                           "AND PRC.CDGEM = CL.CDGEM " +
                           "AND PRC.CDGCL = CL.CODIGO " +
                           "AND PRN.CDGEM = CO.CDGEM " +
                           "AND PRN.CDGCO = CO.CODIGO " +
                           "AND RG.CDGEM = CO.CDGEM " +
                           "AND RG.CODIGO = CO.CDGRG " +
                           "AND CL.CDGPAI = COL.CDGPAI " +
                           "AND CL.CDGEF = COL.CDGEF " +
                           "AND CL.CDGMU = COL.CDGMU " +
                           "AND CL.CDGLO = COL.CDGLO " +
                           "AND CL.CDGCOL = COL.CODIGO " +
                           "AND COL.CDGPAI = LO.CDGPAI " +
                           "AND COL.CDGEF = LO.CDGEF " +
                           "AND COL.CDGMU = LO.CDGMU " +
                           "AND COL.CDGLO = LO.CODIGO " +
                           "AND LO.CDGPAI = MU.CDGPAI " +
                           "AND LO.CDGEF = MU.CDGEF " +
                           "AND LO.CDGMU = MU.CODIGO " +
                           "AND CL.CDGPAI= EF.CDGPAI " +
                           "AND CL.CDGEF = EF.CODIGO " +
                           "AND PRC.CDGEM = SC.CDGEM " +
                           "AND PRC.CDGNS = SC.CDGNS " +
                           "AND PRC.CICLO = SC.CICLO " +
                           "AND PRC.CDGCL = SC.CDGCL " +
                           "AND PI.CDGEM (+)= SC.CDGEM " +
                           "AND PI.CDGCL (+)= SC.CDGCL " +
                           "AND PI.PROYECTO (+)= SC.CDGPI " +
                           "AND AE.CDGEM (+)= PI.CDGEM " +
                           "AND AE.CDGSE (+)= PI.CDGSE " +
                           "AND AE.CDGGI (+)= PI.CDGGI " +
                           "AND AE.CODIGO (+)= PI.CDGAE " +
                           "AND PRN.CDGEM = PE.CDGEM " +
                           "AND PRN.CDGOCPE = PE.CODIGO " +
                           "AND PRN.CDGEM = '" + empresa + "' " +
                           queryCoord +
                           queryAsesor +
                           "AND PRC.CANTENTRE > 0 " +
                           "AND PRN.CANTENTRE > 0 " +
                           "AND PRN.SITUACION = 'E' " +
                           "ORDER BY PRN.CDGCO,PRN.CDGNS,PRN.CICLO,PRC.CDGCL";

            int res = oE.ExecuteDS(ref dref, query, CommandType.Text);
            if (res == 1)
                xml = dref.GetXml();
            return xml;
        }
        catch (Exception e)
        {
            string msg = e.Message;
            return "";
        }
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE CONCILIACION DE GL
    [WebMethod]
    public string getRepConciliacionGL(string fecha, string usuario)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string xml = "";
        int iRes;

        try
        {
            iRes = oE.myExecuteNonQuery("SP_REP_CONCILIACION_GL", CommandType.StoredProcedure, oP.ParamsConciliacionGL(empresa, fecha, usuario));

            string query = "SELECT CDGEM " +
                           ",NOMRG " +
                           ",NOMCO " +
                           ",CDGOCPE " +
                           ",NOMPE " +
                           ",CDGCLNS " +
                           ",NOMNS " +
                           ",SITUACION " +
                           ",ROUND(SDOINI,2) SDO_INI " +
                           ",ROUND(DEPBANCOS,2) DEP_BANCOS " +
                           ",ROUND(DEPEXCEDENTE,2) DEP_EXCEDENTE " +
                           ",ROUND(DEPTRASPASO,2) DEP_TRASPASO " +
                           ",ROUND(DEVEXCEDENTE,2) DEV_EXCEDENTE " +
                           ",ROUND(DEVCHEQUECAN,2) DEV_CHEQUE_CAN " +
                           ",ROUND(DEVSOLICITUD,2) DEV_SOLICITUD " +
                           ",ROUND(CANTRASPASO,2) CAN_TRASPASO " +
                           ",ROUND(PAGOGL,2) PAGO_GL " +
                           ",ROUND(PAGOMORAT,2) PAGO_MORAT " +
                           ",ROUND(E_DEPBANCOS,2) E_DEP_BANCOS " +
                           ",ROUND(E_DEPEXCEDENTE,2) E_DEP_EXCEDENTE " +
                           ",ROUND(E_DEPTRASPASO,2) E_DEP_TRASPASO " +
                           ",ROUND(E_DEVEXCEDENTE,2) E_DEV_EXCEDENTE " +
                           ",ROUND(E_DEVCHEQUECAN,2) E_DEV_CHEQUE_CAN " +
                           ",ROUND(E_DEVSOLICITUD,2) E_DEV_SOLICITUD " +
                           ",ROUND(E_CANTRASPASO,2) E_CAN_TRASPASO " +
                           ",ROUND(E_PAGOGL,2) E_PAGO_GL " +
                           ",ROUND(E_PAGOMORAT,2) E_PAGO_MORAT " +
                           ",ROUND(SDOFINAL,2) SDO_FINAL " +
                           ",TO_CHAR(FECHA_OPER,'DD/MM/YYYY') AS FOPER " +
                           ",TO_CHAR(SYSDATE,'DD/MM/YYYY') AS FECHAIMP " +
                           ",TO_CHAR(SYSDATE,'HH24:MI:SS') AS HORAIMP " +
                           "FROM REP_CONCILIACION_GL " +
                           "WHERE CDGEM = '" + empresa + "' " +
                           "AND CDGPE = '" + usuario + "'";

            iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

            xml = dref.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //OBTIENE EL LISTADO DE DESCUENTOS POR CONVENIO
    [WebMethod]
    public string getRepDescuentosConvenio(string fecha, string convenio)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CO.NOMBRE CONVENIO " +
                ",PRC.CDGCL CODIGO " +
                ",PRC.CICLO " +
                ",PRC.CDGCL || PRC.CICLO CREDITO " +
                ",TO_CHAR(PRC.INICIO, 'DD/MM/YYYY') INICIO " +
                ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMBRE " +
                ",FNCALPARCIALIDAD(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, '" + fecha + "') PARCIALIDAD " +
                "FROM TBL_AMORT TA, PRC, CL, CO " +
                "WHERE TA.CDGEM = '" + empresa + "' " +
                "AND TA.FECHA_PAGO = '" + fecha + "' " +
                "AND PRC.CDGEM = TA.CDGEM " +
                "AND PRC.CDGCLNS = TA.CDGCLNS " +
                "AND PRC.CICLO = TA.CICLO " +
                "AND PRC.CLNS = TA.CLNS " +
                "AND PRC.SITUACION = 'E' " +
                "AND PRC.CDGCO = '" + convenio + "' " +
                "AND CL.CDGEM = PRC.CDGEM " +
                "AND CL.CODIGO = PRC.CDGCL " +
                "AND CO.CDGEM = PRC.CDGEM " +
                "AND CO.CODIGO = PRC.CDGCO " +
                "ORDER BY PRC.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (dref.Tables[0].Rows.Count > 0)
        {
            DataRow dtot = dref.Tables[0].NewRow();
            dtot["CONVENIO"] = "-- TOTAL --";
            dtot["PARCIALIDAD"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(PARCIALIDAD)", ""));
            dref.Tables[0].Rows.Add(dtot);
        }

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE EL REPORTE DE DEVOLUCION DE PRESTAMOS
    [WebMethod]
    public string getRepDevPrn(string tipo, string fechaIni, string fechaFin, string usuario)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        if (tipo == "1")
        {
            query = "SELECT DISTINCT TO_CHAR(PRC.ENTREGA, 'DD/MM/YYYY') FECHA " +
                    ",PRN.CDGCO " +
                    ",CO.NOMBRE SUCURSAL " +
                    ",PRN.CDGNS " +
                    ",NS.NOMBRE GRUPO " +
                    ",PRN.CICLO " +
                    ",TO_CHAR(PRN.INICIO,'DD/MM/YYYY') FINICIO " +
                    ",(SELECT SUM(CANTAUTOR) " +
                    "FROM PRC " +
                    "WHERE CDGEM = PRN.CDGEM " +
                    "AND CDGNS = PRN.CDGNS " +
                    "AND CICLO = PRN.CICLO " +
                    "AND TRUNC(ENTREGA) BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                    "AND SITUACION = 'D') DEVOLUCION " +
                    ",(SELECT SUM(ABS(DEV_DIARIO)) " +
                    "FROM DEVENGO_DIARIO " +
                    "WHERE CDGEM = PRC.CDGEM " +
                    "AND CDGNS = PRC.CDGNS " +
                    "AND CICLO = PRC.CICLO " +
                    "AND FECHA_CALC = TRUNC(PRC.ENTREGA) " +
                    "AND ESTATUS = 'DE') DEV_CANCELADO " +
                    "FROM PRC, PRN, CO, NS " +
                    "WHERE PRC.CDGEM = '" + empresa + "' " +
                    "AND TRUNC(PRC.ENTREGA) BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                    "AND PRC.SITUACION = 'D' " +
                    "AND PRN.CDGEM = PRC.CDGEM " +
                    "AND PRN.CDGNS = PRC.CDGNS " +
                    "AND PRN.CICLO = PRC.CICLO " +
                    "AND CO.CDGEM = PRN.CDGEM " +
                    "AND CO.CODIGO = PRN.CDGCO " +
                    "AND NS.CDGEM = PRN.CDGEM " +
                    "AND NS.CODIGO = PRN.CDGNS " +
                    "ORDER BY FECHA";
        }
        else if (tipo == "2")
        {
            query = "SELECT DISTINCT TO_CHAR(PRC.ENTREGA, 'DD/MM/YYYY') FECHA " +
                    ",PRN.CDGCO " +
                    ",CO.NOMBRE SUCURSAL " +
                    ",PRN.CDGNS " +
                    ",NS.NOMBRE GRUPO " +
                    ",PRN.CICLO " +
                    ",TO_CHAR(PRN.INICIO,'DD/MM/YYYY') FINICIO " +
                    ",PRC.CDGCL " +
                    ",NOMBREC(CL.CDGEM,CL.CODIGO,'I','N','','','','') CLIENTE " +
                    ",PRC.CANTAUTOR CANTIDAD " +
                    "FROM PRC, PRN, CO, NS, CL " +
                    "WHERE PRC.CDGEM = '" + empresa + "' " +
                    "AND TRUNC(PRC.ENTREGA) BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                    "AND PRC.SITUACION = 'D' " +
                    "AND PRN.CDGEM = PRC.CDGEM " +
                    "AND PRN.CDGNS = PRC.CDGNS " +
                    "AND PRN.CICLO = PRC.CICLO " +
                    "AND CO.CDGEM = PRN.CDGEM " +
                    "AND CO.CODIGO = PRN.CDGCO " +
                    "AND NS.CDGEM = PRN.CDGEM " +
                    "AND NS.CODIGO = PRN.CDGNS " +
                    "AND CL.CDGEM = PRC.CDGEM " +
                    "AND CL.CODIGO = PRC.CDGCL " +
                    "ORDER BY FECHA";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LOS CREDITOS APROBADOS CON EXCEPCION
    [WebMethod]
    public string getRepExcepciones(string excepcion, string grupo, string ciclo, string fecIni, string fecFin)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryExc = string.Empty;
        string queryGrupo = string.Empty;

        if (excepcion != "000")
            queryExc = "AND P.CDGEXC = '" + excepcion + "' ";
        if (grupo != "" && ciclo != "")
            queryGrupo = "AND P.CDGNS = '" + grupo + "' " +
                         "AND P.CICLO = '" + ciclo + "' ";

        string query = "SELECT P.* " +
                       ",CEC.DESCRIPCION EXCEPCION " +
                       ",NS.NOMBRE GRUPO " +
                       ",CO.CODIGO COORD " +
                       ",CO.NOMBRE NOMCO " +
                       ",RG.NOMBRE REGION " +
                       ",PE.CODIGO ASESOR " +
                       ",NOMBREC(NULL,NULL,NULL,'A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMPE " +
                       "FROM PRN_EXCEPCION P, CAT_EXCEPCION_CRED CEC, PRN, NS, CO, RG, PE " +
                       "WHERE P.CDGEM = '" + empresa + "' " +
                       queryExc +
                       queryGrupo +
                       "AND CEC.CODIGO = P.CDGEXC " +
                       "AND PRN.CDGEM = P.CDGEM " +
                       "AND PRN.CDGNS = P.CDGNS " +
                       "AND PRN.CICLO = P.CICLO " +
                       "AND TRUNC(PRN.FAUTCAR) BETWEEN '" + fecIni + "' AND '" + fecFin + "' " +
                       "AND NS.CDGEM = P.CDGEM " +
                       "AND NS.CODIGO = P.CDGNS " +
                       "AND CO.CDGEM = PRN.CDGEM " +
                       "AND CO.CODIGO = PRN.CDGCO " +
                       "AND RG.CDGEM = CO.CDGEM " +
                       "AND RG.CODIGO = CO.CDGRG " +
                       "AND PE.CDGEM = PRN.CDGEM " +
                       "AND PE.CODIGO = PRN.CDGOCPE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA AQUELLOS CREDITOS AUTORIZADOS CON EXCEPCION EN SU GL
    [WebMethod]
    public string getRepExcepGL(int tipo, string fecha, string situacion)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strInicio = string.Empty;

        //tipo = 2 Indica que debe considerarse la fecha de inicio como parametro de consulta
        if (tipo == 2)
            strInicio = "AND PRN.INICIO = '" + fecha + "' ";

        string query = "SELECT PRN.CDGNS " +
                       ",NS.NOMBRE GRUPO " +
                       ",PRN.CICLO " +
                       ",TO_CHAR(INICIO,'DD/MM/YYYY') INICIO " +
                       ",((CASE WHEN SITUACION = 'T' THEN PRN.CANTAUTOR " +
                              "WHEN SITUACION = 'E' THEN PRN.CANTENTRE END) * 0.10) MONTO " +
                       ",FNSDOGARANTIA(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, 'G') SALDO_GL " +
                       ",(((CASE WHEN SITUACION = 'T' THEN PRN.CANTAUTOR " +
                               "WHEN SITUACION = 'E' THEN PRN.CANTENTRE END) * 0.10) - FNSDOGARANTIA(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, 'G')) FALTANTE " +
                       ",PRN.CDGCO " +
                       ",CO.NOMBRE NOMCO " +
                       "FROM PRN, NS, CO " +
                       "WHERE PRN.CDGEM = '" + empresa + "' " +
                       "AND PRN.SITUACION = '" + situacion + "' " +
                       "AND (((CASE WHEN SITUACION = 'T' THEN PRN.CANTAUTOR " +
                                   "WHEN SITUACION = 'E' THEN PRN.CANTENTRE END) * 0.10) - FNSDOGARANTIA(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, 'G')) BETWEEN 1 AND 100 " +
                       strInicio +
                       "AND NS.CDGEM = PRN.CDGEM " +
                       "AND NS.CODIGO = PRN.CDGNS " +
                       "AND CO.CDGEM = PRN.CDGEM " +
                       "AND CO.CODIGO = PRN.CDGCO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE OBTIENE LOS DATOS DE INDICADORES QUE SE PRESENTARAN EN GRAFICAS
    [WebMethod]
    public string getRepGraficas(int tipo, string asesor, string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string status = string.Empty;
        int iRes;

        try
        {
            iRes = oE.myExecuteNonQuery(ref status, "SP_REP_GRAFICAS", CommandType.StoredProcedure, 
                                        oP.ParamsGraficas(empresa, tipo, asesor, usuario));

            string query = "SELECT * " +
                           "FROM REP_GRAFICAS " +
                           "WHERE CDGEM = '" + empresa + "' " +
                           "AND TIPO = " + tipo + " " +
                           "AND CDGPE = '" + usuario + "'";
            
            iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
            if (iRes == 1)
                xml = dref.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE HISTORICO DE PRESTAMOS POR ACREDITADO
    [WebMethod]
    public string getRepHistPrcAcred(string acred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        query = "SELECT PRC.CDGCL " +
                ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMBRE_CL " +
                ",PRC.CICLO " +
                ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') FINICIO " +
                ",PRC.CANTENTRE " +
                ",(SELECT B.CANTENTRE " +
                  "FROM PRC B " +
                  "WHERE B.CDGEM = PRC.CDGEM " +
                  "AND B.INICIO = (SELECT MAX(A.INICIO) " +
                                  "FROM PRC A " +
                                  "WHERE A.CDGEM = PRC.CDGEM " +
                                  "AND A.INICIO < PRC.INICIO " +
                                  "AND A.CDGCL = PRC.CDGCL " +
                                  "AND A.CLNS = PRC.CLNS) " +
                  "AND B.CDGCL = PRC.CDGCL " +
                  "AND B.CLNS = PRC.CLNS) CANTENTRE_ANT " +
                ",ROUND(((PRC.CANTENTRE / (SELECT C.CANTENTRE " +
                                          "FROM PRC C " +
                                          "WHERE C.CDGEM = PRC.CDGEM " +
                                          "AND C.INICIO = (SELECT MAX(A.INICIO) " +
                                                          "FROM PRC A " +
                                                          "WHERE A.CDGEM = PRC.CDGEM " +
                                                          "AND A.INICIO < PRC.INICIO " +
                                                          "AND A.CDGCL = PRC.CDGCL " +
                                                          "AND A.CLNS = PRC.CLNS) " +
                                          "AND C.CDGCL = PRC.CDGCL " +
                                          "AND C.CLNS = PRC.CLNS) - 1) * 100),2) PORC_INC " +
                ",DECODE(PRC.SITUACION,'E','ENTREGADO','L','LIQUIDADO') SITUA " +
                ",(SELECT NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGOCPE) ASESOR " +
                "FROM CL, PRC " +
                "WHERE CL.CDGEM = '" + empresa + "' " +
                "AND CL.CODIGO = '" + acred + "' " +
                "AND PRC.CDGEM = CL.CDGEM " +
                "AND PRC.CDGCL = CL.CODIGO " +
                "AND PRC.SITUACION IN ('E','L') " +
                "ORDER BY PRC.INICIO";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (res == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE OBTIENE LOS DATOS DE INDICADORES QUE SE PRESENTARAN EN GRAFICAS
    [WebMethod]
    public string getRepIndicadores(string moneda, string naturaleza, string asesor)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strMoneda = string.Empty;

        if (moneda != "" && moneda != null)
            strMoneda = "AND PRC.CDGMO = '" + moneda + "' ";

        string query = "SELECT PRC.CDGMO " +
                       ",(SELECT NOMBRE FROM MO WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGMO) MONEDA " +
                       ",SUM(PRC.CANTENTRE) MONTO_INVERTIDO " +
                       ",SUM(SALDOCAPITALPRC(PRC.CDGEM, PRC.CDGCL, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, PRC.CANTENTRE, PRC.TASA, PRC.PLAZO, PRC.PERIODICIDAD, PRC.CDGMCI, PRC.INICIO, PRC.DIAJUNTA, PRC.MULTPER, PRC.PERIGRCAP, PRC.PERIGRINT, PRC.DESFASEPAGO, PRC.CDGTI, PRC.MODOAPLIRECA, TRUNC(SYSDATE), NULL, 'N')) SALDO_CAPITAL " +
                       ",SUM(INTERESDEVENGADO(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, TRUNC(SYSDATE))) DEVENGO " +
                       ",SUM(PAGADOCAPITALPRC(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, PRC.CDGMCI, TRUNC(SYSDATE), 'N')) PAGADO_CAPITAL " +
                       ",SUM(PAGADOINTERESPRC(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, TRUNC(SYSDATE))) PAGADO_INTERES " +
                       ",SUM(PAGADOCOMISIONESPRC(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, TRUNC(SYSDATE))) PAGADO_COMISION " +
                       ",0 INDICE_MOROSIDAD " +
                       //",ROUND(SUM(NVL(SALDOVENCIDOCAPITALPRC(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, PRC.CANTENTRE, PRC.TASA, PRC.PLAZO, PRC.PERIODICIDAD, PRC.CDGMCI, PRC.INICIO, PRC.DIAJUNTA, PRC.MULTPER, PRC.PERIGRCAP, PRC.PERIGRINT, PRC.DESFASEPAGO, PRC.CDGTI, PRC.MODOAPLIRECA, TRUNC(SYSDATE), NULL, 'N'),0)) / SUM(NVL(SALDOCAPITALPRC(PRC.CDGEM, PRC.CDGCL, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, PRC.CANTENTRE, PRC.TASA, PRC.PLAZO, PRC.PERIODICIDAD, PRC.CDGMCI, PRC.INICIO, PRC.DIAJUNTA, PRC.MULTPER, PRC.PERIGRCAP, PRC.PERIGRINT, PRC.DESFASEPAGO, PRC.CDGTI, PRC.MODOAPLIRECA, TRUNC(SYSDATE), NULL, 'N'),0)),2) INDICE_MOROSIDAD " +
                       ",(SELECT TO_CHAR(MAX(FECHA_CALC),'DD/MM/YYYY') FROM TBL_CIERRE_DIA WHERE CDGEM = PRC.CDGEM) FECHA_CIERRE " +
                       ",0 MARGENINT " +
                       ",COUNT(*) NUM_REGISTROS " +
                       "FROM PRC " +
                       "WHERE PRC.CDGEM = '" + empresa + "' " +
                       "AND PRC.SITUACION = 'E' " +
                       "AND PRC.CDGOCPE = '" + asesor + "' " +
                       "AND PRC.NATURALEZA = '" + naturaleza + "' " +
                       strMoneda +
                       "GROUP BY PRC.CDGEM, PRC.CDGMO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE EL REPORTE DE INTERES DEVENGADO
    [WebMethod]
    public string getRepInteresDevengado(string tipo, string fechaIni, string fechaFin)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";
        int iRes;

        try
        {
            if (tipo == "1")
            {
                query = "SELECT D.CDGCLNS CODIGO " +
                               ",NOMBREC(CL.CDGEM,CL.CODIGO,'I','N',NULL,NULL,NULL,NULL) NOMBRE " +
                               ",D.CICLO " +
                               ",PRC.CDGOCPE COD_ASESOR " +
                               ",NOMBREC(NULL,NULL,'I','A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) ASESOR " +
                               ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') FINICIO " +
                               ",PRC.CANTENTRE CANTIDAD_ENTREGADA " +
                               ",ROUND((ROUND(DECODE(NVL(PRC.PERIODICIDAD,''), 'S', NVL(PRC.CANTENTRE,0) + (NVL(PRC.TASA,0) * NVL(PRC.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(4 * 100), " +
                                                                               "'Q', NVL(PRC.CANTENTRE,0) + (NVL(PRC.TASA,0) * NVL(PRC.PLAZO,0) * NVL(PRC.CANTENTRE,0) * 15)/(30 * 100), " +
                                                                               "'C', NVL(PRC.CANTENTRE,0) + (NVL(PRC.TASA,0) * NVL(PRC.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(2 * 100), " +
                                                                               "'M', NVL(PRC.CANTENTRE,0) + (NVL(PRC.TASA,0) * NVL(PRC.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(100), " +
                                                                               "'',  ''),2)) ,2) AS TOTAL_A_PAGAR " +
                               ",ROUND(SUM(D.DEV_DIARIO),2) DEV_DEL_MES " +
                               ",ROUND(SUM(D.DEV_DIARIO_SIN_IVA),2) DEV_MES_SIN_IVA " +
                               ",ROUND(SUM(D.IVA_INT),2) IVA_INT_MES " +
                               ",COUNT(*) DIAS_DEV " +
                               ",CF.IVA " +
                               "FROM DEVENGO_DIARIO D, CL, PRC, PE, CF " +
                               "WHERE D.CDGEM = PRC.CDGEM " +
                               "AND D.CDGCLNS = PRC.CDGCLNS " +
                               "AND D.CICLO = PRC.CICLO " +
                               "AND D.CLNS = PRC.CLNS " +
                               "AND PRC.CDGEM = CL.CDGEM " +
                               "AND PRC.CDGCLNS = CL.CODIGO " +
                               "AND PRC.CDGEM = PE.CDGEM " +
                               "AND PRC.CDGOCPE = PE.CODIGO " +
                               "AND D.CDGEM = CL.CDGEM " +
                               "AND D.CDGCLNS = CL.CODIGO " +
                               "AND D.CDGEM = '" + empresa + "' " +
                               "AND D.FECHA_CALC BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                               "AND D.ESTATUS = 'RE' " +
                               "AND D.CLNS = 'I' " +
                               "AND CF.CDGEM = PRC.CDGEM " +
                               "AND CF.CDGFDI = PRC.CDGFDI " +
                               "GROUP BY D.CDGCLNS, NOMBREC(CL.CDGEM,CL.CODIGO,'I','N',NULL,NULL,NULL,NULL), D.CICLO " +
                               ",PRC.CDGOCPE " +
                               ",NOMBREC(NULL,NULL,'I','A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) " +
                               ",PRC.INICIO " +
                               ",PRC.CANTENTRE " +
                               ",CF.IVA " +
                               ",round((round(decode(nvl(PRC.periodicidad,''), 'S', nvl(PRC.cantentre,0) + (nvl(PRC.tasa,0) * nvl(PRC.plazo,0) * nvl(PRC.cantentre,0))/(4 * 100), " +
                                                                               "'Q', nvl(PRC.cantentre,0) + (nvl(PRC.tasa,0) * nvl(PRC.plazo,0) * nvl(PRC.cantentre,0) * 15)/(30 * 100), " +
                                                                               "'C', nvl(PRC.cantentre,0) + (nvl(PRC.tasa,0) * nvl(PRC.plazo,0) * nvl(PRC.cantentre,0))/(2 * 100),  " +
                                                                               "'M', nvl(PRC.cantentre,0) + (nvl(PRC.tasa,0) * nvl(PRC.plazo,0) * nvl(PRC.cantentre,0))/(100), " +
                                                                               "'',  ''),2)) ,2) " +
                               "ORDER BY D.CDGCLNS";

                iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

                if (dref.Tables[0].Rows.Count > 0)
                {
                    DataRow dtot = dref.Tables[0].NewRow();
                    dtot["CODIGO"] = "-- TOTAL --";
                    dtot["NOMBRE"] = Convert.ToDecimal(dref.Tables[0].Compute("Count(TOTAL_A_PAGAR)", ""));
                    dtot["CANTIDAD_ENTREGADA"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(CANTIDAD_ENTREGADA)", ""));
                    dtot["TOTAL_A_PAGAR"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(TOTAL_A_PAGAR)", ""));
                    dtot["DEV_DEL_MES"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(DEV_DEL_MES)", ""));
                    dtot["DEV_MES_SIN_IVA"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(DEV_MES_SIN_IVA)", ""));
                    dtot["IVA_INT_MES"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(IVA_INT_MES)", ""));
                    dref.Tables[0].Rows.Add(dtot);
                }

            }
            else if (tipo == "2")
            {
                query = "SELECT D.CDGNS COD_GPO " +
                               ",NS.NOMBRE GRUPO " +
                               ",D.CICLO " +
                               ",TO_CHAR(PRN.INICIO,'DD/MM/YYYY') FINICIO " +
                               ",PRN.CANTENTRE CANTIDAD_ENTREGADA " +
                               ",round((round(decode(nvl(PRN.periodicidad,''), 'S', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(4 * 100), " +
                               "'Q', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0) * 15)/(30 * 100), " +
                               "'C', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(2 * 100), " +
                               "'M', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(100), " +
                               "'',  ''),2)) ,2) AS TOTAL_A_PAGAR " +
                               ",SUM(D.DEV_DIARIO) DEV_ACUMULADO, SUM(D.DEV_DIARIO_SIN_IVA) DEV_ACUMULADO_SIN_IVA, SUM(D.IVA_INT) IVA_INT_ACUMULADO, COUNT(*) DIAS_DEV " +
                               ",IT.INT_PAGADO_ACUM, TO_CHAR(IT.FIN_REAL,'DD/MM/YYYY') FFIN_REAL " +
                               ",TO_CHAR(FNFECHAPROXPAGO(PRN.INICIO,PRN.PERIODICIDAD,PRN.PLAZO),'DD/MM/YYYY') FIN_TEO " +
                               ",IT.INT_PAGADO_ACUM - SUM(D.DEV_DIARIO) INT_NO_DEV_PAG_ANT " +
                               ",ROUND((IT.INT_PAGADO_ACUM - SUM(D.DEV_DIARIO)) - ROUND((IT.INT_PAGADO_ACUM - SUM(D.DEV_DIARIO))/((CF.IVA/100)+1),2),2) IVA_INT_NO_DEV " +
                               ",ROUND((IT.INT_PAGADO_ACUM - SUM(D.DEV_DIARIO))/((CF.IVA/100)+1),2) INT_NO_DEV_SIN_IVA " +
                               ",PRN.CDGOCPE COD_ASESOR " +
                               ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOM_ASESOR " +
                               ",CF.IVA " +
                               "FROM DEVENGO_DIARIO D, NS, PRN, (SELECT CDGCLNS,CICLO,SUM(PAGADOINT) INT_PAGADO_ACUM, MAX(FREALDEP) FIN_REAL FROM MP WHERE CDGEM = '" + empresa + "' AND TIPO <> 'IN' AND CLNS = 'G' GROUP BY CDGCLNS,CICLO) IT, PE, CF " +
                               "WHERE D.CDGEM = PRN.CDGEM " +
                               "AND D.CDGNS = PRN.CDGNS " +
                               "AND D.CICLO = PRN.CICLO " +
                               "AND PRN.CDGEM = NS.CDGEM " +
                               "AND PRN.CDGNS = NS.CODIGO " +
                               "AND PE.CDGEM = PRN.CDGEM " +
                               "AND PE.CODIGO = PRN.CDGOCPE " +
                               "AND D.CDGEM = NS.CDGEM " +
                               "AND D.CDGNS = NS.CODIGO " +
                               "AND D.CDGNS = IT.CDGCLNS " +
                               "AND D.CICLO = IT.CICLO " +
                               "AND D.CDGEM = '" + empresa + "' " +
                               "AND IT.FIN_REAL BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                               "AND IT.FIN_REAL < (PRN.INICIO + (PRN.PLAZO * 7)) " +
                               "AND TRUNC(D.FECHA_CALC) <= '" + fechaFin + "' " +
                               "AND PRN.SITUACION = 'L' " +
                               "AND CF.CDGEM = PRN.CDGEM " +
                               "AND CF.CDGFDI = PRN.CDGFDI " +
                               "GROUP BY D.CDGNS, NS.NOMBRE, D.CICLO,PRN.INICIO,PRN.CANTENTRE " +
                               ", round((round(decode(nvl(PRN.periodicidad,''), 'S', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(4 * 100), " +
                               "'Q', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0) * 15)/(30 * 100), " +
                               "'C', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(2 * 100), " +
                               "'M', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(100), " +
                               "'',  ''),2)) ,2),IT.INT_PAGADO_ACUM, IT.FIN_REAL,FNFECHAPROXPAGO(PRN.INICIO,PRN.PERIODICIDAD,PRN.PLAZO) " +
                               ",PRN.CDGOCPE " +
                               ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) " +
                               ",CF.IVA " +
                               "ORDER BY IT.FIN_REAL";

                iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

                if (dref.Tables[0].Rows.Count > 0)
                {
                    DataRow dtot = dref.Tables[0].NewRow();
                    dtot["COD_GPO"] = "-- TOTAL --";
                    dtot["NOMBRE"] = Convert.ToDecimal(dref.Tables[0].Compute("Count(TOTAL_A_PAGAR)", ""));
                    dtot["CANTIDAD_ENTREGADA"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(CANTIDAD_ENTREGADA)", ""));
                    dtot["TOTAL_A_PAGAR"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(TOTAL_A_PAGAR)", ""));
                    dtot["DEV_ACUMULADO"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(DEV_ACUMULADO)", ""));
                    dtot["DEV_ACUMULADO_SIN_IVA"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(DEV_ACUMULADO_SIN_IVA)", ""));
                    dtot["IVA_INT_ACUMULADO"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(IVA_INT_ACUMULADO)", ""));
                    dtot["INT_PAGADO_ACUM"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(INT_PAGADO_ACUM)", ""));
                    dtot["INT_NO_DEV_PAG_ANT"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(INT_NO_DEV_PAG_ANT)", ""));
                    dtot["INT_NO_DEV_SIN_IVA"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(INT_NO_DEV_SIN_IVA)", ""));
                    dtot["IVA_INT_NO_DEV"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(IVA_INT_NO_DEV)", ""));
                    dref.Tables[0].Rows.Add(dtot);
                }
            }

            xml = dref.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE CONSULTA AQUELLOS CREDITOS AUTORIZADOS CON EXCEPCION EN SU GL
    [WebMethod]
    public string getRepListaNegra()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CM.CDGCL " +
                       ",CM.CURP " +
                       ",TO_CHAR(CM.ALTA,'DD/MM/YYYY') FALTA " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO,'I','N',NULL,NULL,NULL,NULL) ACRED " +
                       ",CN.CDGNS " +
                       ",NS.NOMBRE GRUPO " +
                       ",PE.CODIGO CDGPE " +
                       ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1, PE.NOMBRE2,PE.PRIMAPE, PE.SEGAPE) ASESOR " +
                       ",CO.NOMBRE COORD " +
                       "FROM CL, CL_MARCA CM LEFT OUTER JOIN CN ON CM.CDGEM = CN.CDGEM " +
                                        "AND CM.CDGCL = CN.CDGCL " +
                                        "AND CN.ESTATUS = 'A' " +
                                        "AND CN.FIN IS NULL LEFT OUTER JOIN NS ON CN.CDGEM = NS.CDGEM " +
                                                            "AND CN.CDGNS = NS.CODIGO LEFT OUTER JOIN PE ON NS.CDGEM = PE.CDGEM " +
                                                                                     "AND NS.CDGACPE = PE.CODIGO LEFT OUTER JOIN CO ON NS.CDGEM = CO.CDGEM " +
                                                                                                                "AND NS.CDGCO = CO.CODIGO " +
                       "WHERE CM.CDGEM = '" + empresa + "' " +
                       "AND CM.TIPOMARCA = 'LN' " +
                       "AND CM.ESTATUS = 'A' " +
                       "AND CL.CDGEM = CM.CDGEM " +
                       "AND CL.CODIGO = CM.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LOS PAGOS MENSUALES POR CONCEPTO Y NATURALEZA
    [WebMethod]
    public string getRepListaPagos(string moneda, string concepto, string naturaleza)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strConcepto = string.Empty;

        if (concepto == "C")
            strConcepto = "SUM(MP.PAGADOCAP) ";
        else if (concepto == "I")
            strConcepto = "SUM(MP.PAGADOINT) ";

        string query = "SELECT TO_CHAR(MP.FREALDEP, 'YYYY/MM') PERIODO " +
                       "," + strConcepto + "MONTO " +
                       "FROM MP, PRC " +
                       "WHERE MP.CDGEM = '" + empresa + "' " +
                       "AND MP.TIPO = 'PD' " +
                       "AND PRC.CDGEM = MP.CDGEM " +
                       "AND PRC.CDGCLNS = MP.CDGCLNS " +
                       "AND PRC.CICLO = MP.CICLO " +
                       "AND PRC.CLNS = MP.CLNS " +
                       "AND PRC.CDGMO = '" + moneda + "' " +
                       "AND PRC.NATURALEZA = '" + naturaleza + "' " +
                       "GROUP BY TO_CHAR(MP.FREALDEP, 'YYYY/MM') " +
                       "HAVING " + strConcepto + " > 0 " +
                       "ORDER BY TO_CHAR(MP.FREALDEP, 'YYYY/MM')";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE SITUACION DE CARTERA
    [WebMethod]
    public string getRepMora(string fecha, string nivel, string cartVig, string cartVenc, string cartRest, string usuario, 
                             string nomUsuario, string region, string sucursal, string asesor, string tipoProd, string nivelMora)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();

        dsRepMora.dtMoraDataTable dt = new dsRepMora.dtMoraDataTable();

        string empresa = cdgEmpresa;
        string xml = "";
        int i;
        int contFilas;
        int iRes;
        try
        {
            iRes = oE.myExecuteNonQuery("SP_REP_ANT_SALDOS", CommandType.StoredProcedure, oP.ParamsMora(empresa, Convert.ToDateTime(fecha),
                                        Convert.ToInt32(nivel), Convert.ToInt32(cartVig), Convert.ToInt32(cartVenc), Convert.ToInt32(cartRest),
                                        usuario, region, sucursal, asesor, tipoProd, nivelMora));

            string query = "SELECT RA.* " +
                          ",RA.MONEDA " +
                          ",TO_CHAR(SYSDATE,'DD/MM/YYYY') FECHAIMP " +
                          ",TO_CHAR(SYSDATE,'HH24:MI:SS') HORAIMP " +
                          "FROM REP_ANT_SALDOS RA " +
                          "WHERE CDGEM = '" + empresa + "' " +
                          "AND CDGPE = '" + usuario + "' " +
                          "ORDER BY CDGRG, CDGCO, INICIO DESC";

            iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

            contFilas = dref.Tables[0].Rows.Count;

            for (i = 0; i < contFilas; i++)
            {
                DataRow drMora = dt.NewRow();
                drMora["COD_REGIONAL"] = dref.Tables[0].Rows[i]["CDGRG"];
                drMora["REGIONAL"] = dref.Tables[0].Rows[i]["NOMRG"];
                drMora["COD_SUCURSAL"] = dref.Tables[0].Rows[i]["CDGCO"];
                drMora["SUCURSAL"] = dref.Tables[0].Rows[i]["NOMCO"];
                drMora["COD_ASESOR"] = dref.Tables[0].Rows[i]["CDGOCPE"];
                drMora["OF_CREDITO"] = dref.Tables[0].Rows[i]["NOMPE"];
                drMora["COD_GRUPO"] = dref.Tables[0].Rows[i]["CDGCLNS"];
                drMora["GRUPO"] = dref.Tables[0].Rows[i]["NOMCLNS"];
                drMora["CICLO"] = dref.Tables[0].Rows[i]["CICLO"];
                drMora["INICIO"] = Convert.ToDateTime(dref.Tables[0].Rows[i]["INICIO"]).ToString("dd/MM/yyyy");
                drMora["CANT_ENTRE"] = dref.Tables[0].Rows[i]["CARTERAVIG"];
                drMora["TASA"] = dref.Tables[0].Rows[i]["TASA"];
                drMora["MONEDA"] = dref.Tables[0].Rows[i]["MONEDA"];
                drMora["FEC_ULT_PAGO"] = dref.Tables[0].Rows[i]["FECHA_ULT_PAGO"];
                drMora["MONTO_ULT_PAGO"] = dref.Tables[0].Rows[i]["MONTO_ULT_PAGO"];
                drMora["SALDO_CAPITAL"] = dref.Tables[0].Rows[i]["SALDO_CAPITAL"];
                drMora["SALDO_TOTAL"] = dref.Tables[0].Rows[i]["MORA3"];
                drMora["PAGOS_COMP"] = dref.Tables[0].Rows[i]["MORA1"];
                drMora["PAGOS_EFECT"] = dref.Tables[0].Rows[i]["MORA2"];
                drMora["MORA_TOTAL"] = dref.Tables[0].Rows[i]["SALDO"];
                drMora["DIAS_MORA"] = dref.Tables[0].Rows[i]["DIAS_MORA"];
                drMora["NUM_INTEG"] = dref.Tables[0].Rows[i]["MORA4"];
                drMora["SALDO_GL"] = dref.Tables[0].Rows[i]["MORA5"];
                drMora["MORATORIOS"] = dref.Tables[0].Rows[i]["MORA6"];
                dt.Rows.Add(drMora);
            }
            ds.Tables.Add(dt);
            xml = ds.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE PAGOS IDENTIFICADOS
    [WebMethod]
    public string getRepPagosIdent(int tipo, string fecIni, string fecFin)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string fecAct = string.Empty;
        string fecSig = string.Empty;
        string strFecGL = string.Empty;
        string strFecPago = string.Empty;
        decimal cantidad;
        decimal total;
        int cont;
        int i;

        if (tipo == 1 || tipo == 4)
        {
            string strCuenta = string.Empty;
            if (tipo == 1)
                strCuenta = "AND MP.CDGCB <> '12' ";
            if (tipo == 4)
                strCuenta = "AND MP.CDGCB = '12' ";

            query = "SELECT TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA_PAGO, MP.CDGCLNS GRUPO, NS.NOMBRE,MP.CICLO,MP.REFERENCIA, MP.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO, MP.CANTIDAD, MP.SECUENCIA " +
                    ",MP.PAGADOCAP CAPITAL,MP.PAGADOINT INTERES, MP.PAGADOREC RECARGOS, MP.ACTUALIZARPE USUARIO " +
                    "FROM CB, IB, MP, NS " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND MP.CDGEM = CB.CDGEM " +
                    "AND MP.CDGEM = IB.CDGEM " +
                    "AND MP.CDGCB = CB.CODIGO " +
                    "AND MP.CDGEM = NS.CDGEM " +
                    "AND MP.CDGCLNS = NS.CODIGO " +
                    "AND CB.CDGEM = '" + empresa + "' " +
                    "AND MP.TIPO = 'PD' " +
                    "AND MP.ESTATUS <> 'E' " +
                    "AND MP.CLNS = 'G' " +
                    "AND MP.FREALDEP BETWEEN TO_DATE('" + fecIni + "', 'DD/MM/YYYY') AND TO_DATE('" + fecFin + "', 'DD/MM/YYYY') " +
                //"AND MP.FREALDEP > '30/04/2010' " + 
                //"AND MP.FREALDEP < '01/06/2010' " +
                    "ORDER BY MP.FREALDEP,MP.CDGCLNS,MP.CICLO";
        }
        else if (tipo == 2)
        {
            query = "SELECT TO_CHAR(PAG_GAR_SIM.FPAGO,'DD/MM/YYYY') FECHA_PAGO,PAG_GAR_SIM.CDGCLNS GRUPO,NS.NOMBRE,PAG_GAR_SIM.CICLO,PAG_GAR_SIM.REFERENCIA " +
                    ",PAG_GAR_SIM.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO,PAG_GAR_SIM.CANTIDAD,TO_CHAR(PAG_GAR_SIM.SECPAGO) SECUENCIA " +
                    ",NULL AS CAPITAL, NULL AS INTERES, NULL AS RECARGOS, PAG_GAR_SIM.CDGPE USUARIO " +
                    "FROM CB, IB, PAG_GAR_SIM, NS " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = CB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGEM = IB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCB = CB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = NS.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCLNS = NS.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = '" + empresa + "' " +
                    "AND PAG_GAR_SIM.ESTATUS = 'RE' " +
                    "AND PAG_GAR_SIM.CLNS = 'G' " +
                    "AND PAG_GAR_SIM.CDGCB <> '12' " +
                    "AND PAG_GAR_SIM.FPAGO BETWEEN TO_DATE('" + fecIni + "', 'DD/MM/YYYY') AND TO_DATE('" + fecFin + "', 'DD/MM/YYYY') " +
                //"AND PAG_GAR_SIM.FPAGO > '30/04/2010' " +
                //"AND PAG_GAR_SIM.FPAGO < '01/06/2010' " +
                    "ORDER BY PAG_GAR_SIM.FPAGO,PAG_GAR_SIM.CDGCLNS,PAG_GAR_SIM.CICLO";
        }
        else if (tipo == 3)
        {
            query = "SELECT TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA_PAGO, MP.CDGCLNS GRUPO, NS.NOMBRE,MP.CICLO,MP.REFERENCIA " +
                    ",MP.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO, MP.CANTIDAD, MP.SECUENCIA " +
                    ",MP.PAGADOCAP CAPITAL,MP.PAGADOINT INTERES, MP.PAGADOREC RECARGOS, MP.ACTUALIZARPE USUARIO " +
                    "FROM CB, IB, MP, NS " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND MP.CDGEM = CB.CDGEM " +
                    "AND MP.CDGEM = IB.CDGEM " +
                    "AND MP.CDGCB = CB.CODIGO " +
                    "AND MP.CDGEM = NS.CDGEM " +
                    "AND MP.CDGCLNS = NS.CODIGO " +
                    "AND CB.CDGEM = '" + empresa + "' " +
                    "AND MP.TIPO = 'PD' " +
                    "AND MP.ESTATUS <> 'E' " +
                    "AND MP.CLNS = 'G' " +
                    "AND MP.CDGCB <> '12' " +
                    "AND MP.FREALDEP BETWEEN TO_DATE('" + fecIni + "', 'DD/MM/YYYY') AND TO_DATE('" + fecFin + "', 'DD/MM/YYYY') " +
                    "UNION " +
                    "SELECT TO_CHAR(PAG_GAR_SIM.FPAGO,'DD/MM/YYYY') FECHA_PAGO,PAG_GAR_SIM.CDGCLNS GRUPO,NS.NOMBRE,PAG_GAR_SIM.CICLO,PAG_GAR_SIM.REFERENCIA " +
                    ",PAG_GAR_SIM.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO,PAG_GAR_SIM.CANTIDAD,TO_CHAR(PAG_GAR_SIM.SECPAGO) SECUENCIA " +
                    ",NULL AS CAPITAL, NULL AS INTERES, NULL AS RECARGOS, PAG_GAR_SIM.CDGPE USUARIO " +
                    "FROM CB, IB, PAG_GAR_SIM, NS " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = CB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGEM = IB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCB = CB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = NS.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCLNS = NS.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = '" + empresa + "' " +
                    "AND PAG_GAR_SIM.ESTATUS = 'RE' " +
                    "AND PAG_GAR_SIM.CLNS = 'G' " +
                    "AND PAG_GAR_SIM.CDGCB <> '12' " +
                    "AND PAG_GAR_SIM.FPAGO BETWEEN TO_DATE('" + fecIni + "', 'DD/MM/YYYY') AND TO_DATE('" + fecFin + "', 'DD/MM/YYYY') " +
                    "ORDER BY 1,2,4";
        }

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (res == 1)
        {
            cont = dref.Tables[0].Rows.Count;
            dsPagos.dtPagosDataTable dt = new dsPagos.dtPagosDataTable();
            try
            {
                cantidad = 0;
                total = 0;
                for (i = 0; i < cont; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["FECHA"] = dref.Tables[0].Rows[i]["FECHA_PAGO"].ToString();
                    dr["CODIGO"] = dref.Tables[0].Rows[i]["GRUPO"].ToString();
                    dr["GRUPO"] = dref.Tables[0].Rows[i]["NOMBRE"].ToString();
                    dr["REFERENCIA"] = dref.Tables[0].Rows[i]["REFERENCIA"].ToString();
                    dr["CICLO"] = dref.Tables[0].Rows[i]["CICLO"].ToString();
                    dr["CANTIDAD"] = dref.Tables[0].Rows[i]["CANTIDAD"].ToString();
                    dr["CDGCB"] = dref.Tables[0].Rows[i]["ID_BANCO"].ToString();
                    dr["BANCO"] = dref.Tables[0].Rows[i]["BANCO"].ToString();
                    dr["CUENTA"] = dref.Tables[0].Rows[i]["CTA_BCO"].ToString();
                    dr["SECUENCIA"] = dref.Tables[0].Rows[i]["SECUENCIA"].ToString();
                    dr["CAPITAL"] = dref.Tables[0].Rows[i]["CAPITAL"].ToString();
                    dr["INTERES"] = dref.Tables[0].Rows[i]["INTERES"].ToString();
                    dr["RECARGOS"] = dref.Tables[0].Rows[i]["RECARGOS"].ToString();
                    dr["USUARIO"] = dref.Tables[0].Rows[i]["USUARIO"].ToString();

                    cantidad += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());
                    total += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());

                    dt.Rows.Add(dr);

                    if (i + 1 < cont)
                    {
                        fecSig = dref.Tables[0].Rows[i + 1]["FECHA_PAGO"].ToString();
                    }
                    fecAct = dref.Tables[0].Rows[i]["FECHA_PAGO"].ToString();

                    if (fecSig != fecAct)
                    {
                        DataRow dfec = dt.NewRow();
                        dfec["FECHA"] = "-- SUBTOTAL --";
                        dfec["CANTIDAD"] = cantidad;
                        dt.Rows.Add(dfec);
                        DataRow drLine = dt.NewRow();
                        dt.Rows.Add(drLine);
                        cantidad = 0;
                    }
                }
                if (i == cont)
                {
                    DataRow dfec = dt.NewRow();
                    dfec["FECHA"] = "-- SUBTOTAL --";
                    dfec["CANTIDAD"] = cantidad;
                    dt.Rows.Add(dfec);
                    DataRow drLine = dt.NewRow();
                    dt.Rows.Add(drLine);
                }
                DataRow dtot = dt.NewRow();
                dtot["FECHA"] = cont;
                dtot["CANTIDAD"] = total;
                dt.Rows.Add(dtot);
                ds.Tables.Add(dt);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return "";
            }

            xml = ds.GetXml();
        }
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE PAGOS IDENTIFICADOS 
    //CONSIDERANDO EL TIPO DE FECHA
    [WebMethod]
    public string getRepPagosIdentFecha(int tipo, string fecIni, string fecFin, int tipoFecha)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string fecAct = string.Empty;
        string fecSig = string.Empty;
        string strCap = string.Empty;
        string strInt = string.Empty;
        string strFecGL = string.Empty;
        string strFecPago = string.Empty;
        decimal cantidad;
        decimal capital;
        decimal interes;
        decimal deposito;
        decimal garantia;
        decimal total;
        int cont;
        int i;

        //INDICA QUE LA BUSQUEDA SE REALIZARA UTILIZANDO LA FECHA DE OPERACION
        if (tipoFecha == 1)
        {
            strFecPago = "AND TRUNC(MP.IDENTIFICA) BETWEEN TO_DATE('" + fecIni + "', 'dd/mm/yyyy') AND TO_DATE('" + fecFin + "', 'dd/mm/yyyy') ";
            strFecGL = "AND TRUNC(PAG_GAR_SIM.FREGISTRO) BETWEEN TO_DATE('" + fecIni + "', 'dd/mm/yyyy') AND TO_DATE('" + fecFin + "', 'dd/mm/yyyy') ";
        }
        //INDICA QUE LA BUSQUEDA SE REALIZARA UTILIZADO LA FECHA VALOR
        else if (tipoFecha == 2)
        {
            strFecPago = "AND MP.FREALDEP BETWEEN TO_DATE('" + fecIni + "', 'dd/mm/yyyy') AND TO_DATE('" + fecFin + "', 'dd/mm/yyyy') ";
            strFecGL = "AND PAG_GAR_SIM.FPAGO BETWEEN TO_DATE('" + fecIni + "', 'dd/mm/yyyy') AND TO_DATE('" + fecFin + "', 'dd/mm/yyyy') ";
        }

        if (tipo == 1 || tipo == 4)
        {
            string strCuenta = string.Empty;
            if (tipo == 1)
                strCuenta = "AND MP.CDGCB <> '12' ";
            if (tipo == 4)
                strCuenta = "AND MP.CDGCB = '12' ";

            query = "SELECT TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA_PAGO, MP.CDGCLNS GRUPO, NS.NOMBRE,MP.CICLO,MP.REFERENCIA, MP.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO, MP.CANTIDAD, MP.SECUENCIA " +
                    ",MP.PAGADOCAP CAPITAL,MP.PAGADOINT INTERES, MP.PAGADOREC RECARGOS, MP.ACTUALIZARPE USUARIO, TO_CHAR(IDENTIFICA,'DD/MM/YYYY') FECHA_OPERA " +
                    ",PRN.CDGOCPE ASESOR " +
                    ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOM_ASESOR " +
                    "FROM CB, IB, MP, NS, PRN, PE " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND MP.CDGEM = CB.CDGEM " +
                    "AND MP.CDGEM = IB.CDGEM " +
                    "AND MP.CDGCB = CB.CODIGO " +
                    "AND MP.CDGEM = NS.CDGEM " +
                    "AND MP.CDGCLNS = NS.CODIGO " +
                    "AND CB.CDGEM = '" + empresa + "' " +
                    "AND MP.TIPO = 'PD' " +
                    "AND MP.ESTATUS <> 'E' " +
                    "AND MP.CLNS = 'G' " +
                    strCuenta +
                    strFecPago +
                    "AND PRN.CDGEM = MP.CDGEM " +
                    "AND PRN.CDGNS = MP.CDGCLNS " +
                    "AND PRN.CICLO = MP.CICLO " +
                    "AND PE.CDGEM = PRN.CDGEM " +
                    "AND PE.CODIGO = PRN.CDGOCPE " +
                //"AND MP.FREALDEP BETWEEN TO_DATE('" + formatoFecha(fecIni) + "', 'yyyy/mm/dd') AND TO_DATE('" + formatoFecha(fecFin) + "', 'yyyy/mm/dd') " +
                //"AND MP.FREALDEP > '30/04/2010' " + 
                //"AND MP.FREALDEP < '01/06/2010' " +
                    "ORDER BY MP.FREALDEP, MP.IDENTIFICA, MP.CDGCLNS,MP.CICLO";
        }
        else if (tipo == 2)
        {
            query = "SELECT TO_CHAR(PAG_GAR_SIM.FPAGO,'DD/MM/YYYY') FECHA_PAGO,PAG_GAR_SIM.CDGCLNS GRUPO,NS.NOMBRE,PAG_GAR_SIM.CICLO,PAG_GAR_SIM.REFERENCIA " +
                    ",PAG_GAR_SIM.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO,PAG_GAR_SIM.CANTIDAD,TO_CHAR(PAG_GAR_SIM.SECPAGO) SECUENCIA " +
                    ",NULL AS CAPITAL, NULL AS INTERES, NULL AS RECARGOS, PAG_GAR_SIM.CDGPE USUARIO, TO_CHAR(FREGISTRO,'DD/MM/YYYY') FECHA_OPERA " +
                    ",NS.CDGACPE ASESOR " +
                    ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOM_ASESOR " +
                    "FROM CB, IB, PAG_GAR_SIM, NS, PE " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = CB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGEM = IB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCB = CB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = NS.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCLNS = NS.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = '" + empresa + "' " +
                    "AND PAG_GAR_SIM.ESTATUS = 'RE' " +
                    "AND PAG_GAR_SIM.CLNS = 'G' " +
                    "AND PAG_GAR_SIM.CDGCB NOT IN ('12','19') " +
                    strFecGL +
                    "AND PE.CDGEM = NS.CDGEM " +
                    "AND PE.CODIGO = NS.CDGACPE " +
                //"AND PAG_GAR_SIM.FPAGO BETWEEN TO_DATE('" + formatoFecha(fecIni) + "', 'yyyy/mm/dd') AND TO_DATE('" + formatoFecha(fecFin) + "', 'yyyy/mm/dd') " +
                //"AND PAG_GAR_SIM.FPAGO > '30/04/2010' " +
                //"AND PAG_GAR_SIM.FPAGO < '01/06/2010' " +
                    "ORDER BY PAG_GAR_SIM.FPAGO, PAG_GAR_SIM.FREGISTRO, PAG_GAR_SIM.CDGCLNS,PAG_GAR_SIM.CICLO";
        }
        else if (tipo == 3)
        {
            query = "SELECT TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA_PAGO, MP.CDGCLNS GRUPO, NS.NOMBRE,MP.CICLO,MP.REFERENCIA " +
                    ",MP.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO, MP.CANTIDAD, MP.SECUENCIA " +
                    ",MP.PAGADOCAP CAPITAL,MP.PAGADOINT INTERES, MP.PAGADOREC RECARGOS, MP.ACTUALIZARPE USUARIO, TO_CHAR(IDENTIFICA,'DD/MM/YYYY') FECHA_OPERA " +
                    ",PRN.CDGOCPE ASESOR " +
                    ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOM_ASESOR " +
                    "FROM CB, IB, MP, NS, PRN, PE " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND MP.CDGEM = CB.CDGEM " +
                    "AND MP.CDGEM = IB.CDGEM " +
                    "AND MP.CDGCB = CB.CODIGO " +
                    "AND MP.CDGEM = NS.CDGEM " +
                    "AND MP.CDGCLNS = NS.CODIGO " +
                    "AND CB.CDGEM = '" + empresa + "' " +
                    "AND MP.TIPO = 'PD' " +
                    "AND MP.ESTATUS <> 'E' " +
                    "AND MP.CLNS = 'G' " +
                    "AND MP.CDGCB NOT IN ('12','19') " +
                    strFecPago +
                    "AND PRN.CDGEM = MP.CDGEM " +
                    "AND PRN.CDGNS = MP.CDGCLNS " +
                    "AND PRN.CICLO = MP.CICLO " +
                    "AND PE.CDGEM = PRN.CDGEM " +
                    "AND PE.CODIGO = PRN.CDGOCPE " +
                //"AND MP.FREALDEP BETWEEN TO_DATE('" + formatoFecha(fecIni) + "', 'yyyy/mm/dd') AND TO_DATE('" + formatoFecha(fecFin) + "', 'yyyy/mm/dd') " +
                    "UNION " +
                    "SELECT TO_CHAR(PAG_GAR_SIM.FPAGO,'DD/MM/YYYY') FECHA_PAGO,PAG_GAR_SIM.CDGCLNS GRUPO,NS.NOMBRE,PAG_GAR_SIM.CICLO,PAG_GAR_SIM.REFERENCIA " +
                    ",PAG_GAR_SIM.CDGCB ID_BANCO,IB.NOMBRE BANCO,CB.NUMERO CTA_BCO,PAG_GAR_SIM.CANTIDAD,TO_CHAR(PAG_GAR_SIM.SECPAGO) SECUENCIA " +
                    ",NULL AS CAPITAL, NULL AS INTERES, NULL AS RECARGOS, PAG_GAR_SIM.CDGPE USUARIO, TO_CHAR(FREGISTRO,'DD/MM/YYYY') FECHA_OPERA " +
                    ",NS.CDGACPE ASESOR " +
                    ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOM_ASESOR " +
                    "FROM CB, IB, PAG_GAR_SIM, NS, PE " +
                    "WHERE CB.CDGEM = IB.CDGEM " +
                    "AND CB.CDGIB = IB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = CB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGEM = IB.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCB = CB.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = NS.CDGEM " +
                    "AND PAG_GAR_SIM.CDGCLNS = NS.CODIGO " +
                    "AND PAG_GAR_SIM.CDGEM = '" + empresa + "' " +
                    "AND PAG_GAR_SIM.ESTATUS = 'RE' " +
                    "AND PAG_GAR_SIM.CLNS = 'G' " +
                    "AND PAG_GAR_SIM.CDGCB NOT IN ('12','19') " +
                    strFecGL +
                    "AND PE.CDGEM = NS.CDGEM " +
                    "AND PE.CODIGO = NS.CDGACPE " +
                //"AND PAG_GAR_SIM.FPAGO BETWEEN TO_DATE('" + formatoFecha(fecIni) + "', 'yyyy/mm/dd') AND TO_DATE('" + formatoFecha(fecFin) + "', 'yyyy/mm/dd') " +
                    "ORDER BY 1,2,4,15";
        }

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (res == 1)
        {
            cont = dref.Tables[0].Rows.Count;
            dsPagos.dtPagosDataTable dt = new dsPagos.dtPagosDataTable();
            try
            {
                cantidad = 0;
                capital = 0;
                interes = 0;
                deposito = 0;
                garantia = 0;
                total = 0;
                for (i = 0; i < cont; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["FECHA"] = dref.Tables[0].Rows[i]["FECHA_PAGO"].ToString();
                    dr["FECHA_OPERA"] = dref.Tables[0].Rows[i]["FECHA_OPERA"].ToString();
                    dr["CODIGO"] = dref.Tables[0].Rows[i]["GRUPO"].ToString();
                    dr["GRUPO"] = dref.Tables[0].Rows[i]["NOMBRE"].ToString();
                    dr["REFERENCIA"] = dref.Tables[0].Rows[i]["REFERENCIA"].ToString();
                    dr["CICLO"] = dref.Tables[0].Rows[i]["CICLO"].ToString();
                    dr["CANTIDAD"] = dref.Tables[0].Rows[i]["CANTIDAD"].ToString();
                    dr["CDGCB"] = dref.Tables[0].Rows[i]["ID_BANCO"].ToString();
                    dr["BANCO"] = dref.Tables[0].Rows[i]["BANCO"].ToString();
                    dr["CUENTA"] = dref.Tables[0].Rows[i]["CTA_BCO"].ToString();
                    dr["SECUENCIA"] = dref.Tables[0].Rows[i]["SECUENCIA"].ToString();
                    dr["CAPITAL"] = dref.Tables[0].Rows[i]["CAPITAL"].ToString();
                    dr["INTERES"] = dref.Tables[0].Rows[i]["INTERES"].ToString();
                    dr["RECARGOS"] = dref.Tables[0].Rows[i]["RECARGOS"].ToString();
                    dr["USUARIO"] = dref.Tables[0].Rows[i]["USUARIO"].ToString();
                    dr["ASESOR"] = dref.Tables[0].Rows[i]["ASESOR"].ToString();
                    dr["NOMASESOR"] = dref.Tables[0].Rows[i]["NOM_ASESOR"].ToString();

                    cantidad += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());
                    strCap = dref.Tables[0].Rows[i]["CAPITAL"].ToString();
                    strInt = dref.Tables[0].Rows[i]["INTERES"].ToString();
                    if (strCap != "" || strInt != "")
                    {
                        capital += strCap != "" ? Convert.ToDecimal(strCap) : 0;
                        interes += strInt != "" ? Convert.ToDecimal(strInt) : 0;
                        deposito += strCap != "" ? Convert.ToDecimal(strCap) : 0;
                        deposito += strInt != "" ? Convert.ToDecimal(strInt) : 0;
                    }
                    else
                    {
                        garantia += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());
                    }
                    total += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTIDAD"].ToString());

                    dt.Rows.Add(dr);

                    if (i + 1 < cont)
                    {
                        fecSig = dref.Tables[0].Rows[i + 1]["FECHA_PAGO"].ToString();
                    }
                    fecAct = dref.Tables[0].Rows[i]["FECHA_PAGO"].ToString();

                    if (fecSig != fecAct)
                    {
                        DataRow dfec = dt.NewRow();
                        dfec["FECHA"] = "-- SUBTOTAL --";
                        dfec["CANTIDAD"] = cantidad;
                        dt.Rows.Add(dfec);
                        DataRow drLine = dt.NewRow();
                        dt.Rows.Add(drLine);
                        cantidad = 0;
                    }
                }
                if (i == cont)
                {
                    DataRow dfec = dt.NewRow();
                    dfec["FECHA"] = "-- SUBTOTAL --";
                    dfec["CANTIDAD"] = cantidad;
                    dt.Rows.Add(dfec);
                    DataRow drLine = dt.NewRow();
                    dt.Rows.Add(drLine);
                }
                DataRow dtot = dt.NewRow();
                dtot["FECHA"] = "-- TOTAL --";
                dtot["REFERENCIA"] = cont;
                dtot["CANTIDAD"] = total;
                dtot["CAPITAL"] = capital;
                dtot["INTERES"] = interes;
                dtot["RECARGOS"] = deposito;
                dtot["BANCO"] = garantia;
                dt.Rows.Add(dtot);
                ds.Tables.Add(dt);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return "";
            }

            xml = ds.GetXml();
        }
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE PAGOS NO IDENTIFICADOS
    [WebMethod]
    public string getRepPDI(string fecIni, string fecFin, int noIden, int iden)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryEstatus = string.Empty;

        try
        {
            if (noIden == 1)
                queryEstatus = "'RE'";
            if (iden == 1)
                queryEstatus += (queryEstatus != "" ? "," : "") + "'IP','IG'";


            string query = "SELECT TO_CHAR(FDEPOSITO,'DD/MM/YYYY') FECHA " +
                           ",PDI.REFERENCIA " +
                           ",PDI.CANTIDAD " +
                           ",IB.NOMBRE BANCO " +
                           ",PDI.CDGCB " +
                           ",CB.NUMERO CUENTA " +
                           //"PDI.DESCRIPCION, " +
                           ",REPLACE(PDI.DESCRIPCION, 'Resultado de la validación: ', '') DESCRIPCION " +
                           ",PDI.SECUENCIA " +
                           ",PDI.CDGCLNS " +
                           ",(CASE WHEN PDI.CDGCLNS IS NOT NULL THEN " +
                                     "(SELECT NS.NOMBRE " +
                                        "FROM NS " +
                                       "WHERE NS.CDGEM = PDI.CDGEM " +
                                         "AND NS.CODIGO = PDI.CDGCLNS) " +
                                 "ELSE '' END) NOMCLNS " +
                           ",PDI.CICLO " +
                           ",PDI.CDGPE_IDEN " +
                           ",(CASE WHEN PDI.CDGPE_IDEN IS NOT NULL THEN " +
                                     "(SELECT NOMBREC(NULL,NULL,NULL,'A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) " +
                                        "FROM PE " +
                                       "WHERE PE.CDGEM = PDI.CDGEM " +
                                         "AND PE.CODIGO = PDI.CDGPE_IDEN) " +
                                 "ELSE '' END) NOMPE_IDEN " +
                           ",TO_CHAR(PDI.FECHA_IDEN,'DD/MM/YYYY') FECHAIDEN " +
                           "FROM PDI, CB, IB " +
                           "WHERE PDI.CDGEM = '" + empresa + "' " +
                           "AND PDI.ESTATUS IN (" + queryEstatus + ") " +
                           "AND PDI.CDGCB <> '12' " +
                           "AND PDI.FDEPOSITO BETWEEN TO_DATE('" + fecIni + "', 'DD/MM/YYYY') AND TO_DATE('" + fecFin + "', 'DD/MM/YYYY') " +
                           "AND PDI.CDGEM = CB.CDGEM " +
                           "AND PDI.CDGCB = CB.CODIGO " +
                           "AND CB.CDGEM = IB.CDGEM " +
                           "AND CB.CDGIB = IB.CODIGO " +
                           "ORDER BY FDEPOSITO";

            int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

            if (dref.Tables[0].Rows.Count > 0)
            {
                DataRow dtot = dref.Tables[0].NewRow();
                dtot["FECHA"] = "-- TOTAL --";
                dtot["REFERENCIA"] = Convert.ToDecimal(dref.Tables[0].Compute("Count(CANTIDAD)", ""));
                dtot["CANTIDAD"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(CANTIDAD)", ""));
                dref.Tables[0].Rows.Add(dtot);
            }

            if (res == 1)
                xml = dref.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE PREFONDEO
    [WebMethod]
    public string getRepPrefondeoAgrup(string fecha)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string sucAct = string.Empty;
        string sucSig = string.Empty;
        string bancoAct = string.Empty;
        string bancoSig = string.Empty;
        Boolean band = true;
        decimal cantSolic;
        decimal cantAutor;
        decimal cantSolicBanco;
        decimal cantAutorBanco;
        decimal totalSolic;
        decimal totalAutor;
        int cont;
        int i;

        string query = "SELECT SN.CDGNS CDGCLNS " +
                       ",NS.NOMBRE NOMCLNS " +
                       ",SN.CICLO " +
                       ",'GRUPAL' CLNS " +
                       ",TO_CHAR(SN.INICIO, 'DD/MM/YYYY') INICIO " +
                       ",FNASESORCTABANCO('C', SN.CDGEM, SN.CDGOCPE, SN.CDGDO) CDGCB " +
                       ",FNASESORCTABANCO('N', SN.CDGEM, SN.CDGOCPE, SN.CDGDO) NUMCUENTA " +
                       ",FNASESORCTABANCO('B', SN.CDGEM, SN.CDGOCPE, SN.CDGDO) BANCO " +
                       ",(CASE WHEN CDGDOF = 'C' THEN 'CHEQUE' " +
                             "WHEN CDGDOF = 'O' THEN 'ORDEN DE PAGO' " +
                       "END) DESEMBOLSO " +
                       ",(CASE WHEN SN.SITUACION = 'S' THEN 'Solicitado' " +
                             "WHEN SN.SITUACION = 'A' THEN DECODE ((SELECT SITUACION " +
                                                                     "FROM PRN " +
                                                                    "WHERE PRN.CDGEM = SN.CDGEM " +
                                                                    "AND PRN.CDGNS = SN.CDGNS " +
                                                                    "AND PRN.CICLO = SN.CICLO), 'A', 'Aut. Cartera', " +
                                                                                               "'T', 'Aut. Tesoreria', " +
                                                                                               "'E', 'Entregado') " +
                       "END) SITUA " +
                       ",SN.CANTSOLIC " +
                       ",SN.CANTAUTOR - (SELECT NVL(SUM(CANTIDAD),0) " +
                                        "FROM MP " +
                                        "WHERE CDGEM = PRC.CDGEM " +
                                        "AND CDGCLNS = PRC.CDGCLNS " +
                                        "AND CICLO = PRC.CICLO " +
                                        "AND CLNS = PRC.CLNS " +
                                        "AND TIPOCARGO = 'IC' " +
                                        "AND TIPO IN ('SV','CM')) CANTAUTORDESC " +
                       ",SN.CDGCO " +
                       ",CO.NOMBRE COORD " +
                       "FROM SN, NS, CO " +
                       "WHERE SN.CDGEM = '" + empresa + "' " +
                       "AND SN.INICIO = '" + fecha + "' " +
                       "AND SN.SITUACION <> 'R' " +
                       "AND (SELECT COUNT (*) " +
                            "FROM PRN " +
                            "WHERE PRN.CDGEM = SN.CDGEM " +
                            "AND PRN.CDGNS = SN.CDGNS " +
                            "AND PRN.CICLO = SN.CICLO " +
                            "AND SITUACION IN ('D')) = 0 " +
                       "AND NS.CDGEM = SN.CDGEM " +
                       "AND NS.CODIGO = SN.CDGNS " +
                       "AND CO.CDGEM = SN.CDGEM " +
                       "AND CO.CODIGO = SN.CDGCO " +
                       "UNION " +
                       "SELECT PGS.CDGCLNS CDGCLNS " +
                       ",NS.NOMBRE NOMCLNS " +
                       ",PGS.CICLO " +
                       ",'GRUPAL' CLNS " +
                       ",TO_CHAR(PGS.FEXPCHEQUE, 'DD/MM/YYYY') INICIO " +
                       ",PGS.CDGCB " +
                       ",(SELECT CB.NUMERO " +
                        "FROM CB " +
                        "WHERE CB.CDGEM = PGS.CDGEM  " +
                        "AND CB.CODIGO = PGS.CDGCB) NUMCUENTA " +
                       ",(SELECT IB.NOMBRE " +
                         "FROM IB, CB " +
                         "WHERE CB.CDGEM = PGS.CDGEM " +
                         "AND CB.CODIGO = PGS.CDGCB " +
                         "AND IB.CDGEM = CB.CDGEM " +
                         "AND IB.CODIGO = CB.CDGIB) BANCO " +
                       ",'CHEQUE' DESEMBOLSO " +
                       ",'DEV GARANTIA' SITUA " +
                       ",ABS(PGS.CANTIDAD) CANTSOLIC " +
                       ",ABS(PGS.CANTIDAD) CANTAUTOR " +
                       ",NS.CDGCO " +
                       ",CO.NOMBRE COORD " +
                       "FROM PAG_GAR_SIM PGS, " +
                       "CAT_MOVS_GAR CMG, " +
                       "NS, " +
                       "CO " +
                       "WHERE PGS.CDGEM = '" + empresa + "' " +
                       "AND PGS.FPAGO = '" + fecha + "' " +
                       "AND PGS.CLNS = 'G' " +
                       "AND PGS.ESTATUS <> 'CA' " +
                       "AND CMG.CODIGO = PGS.ESTATUS " +
                       "AND CMG.TIPO = 'D' " +
                       "AND NS.CDGEM = PGS.CDGEM " +
                       "AND NS.CODIGO = PGS.CDGCLNS " +
                       "AND CO.CDGEM = NS.CDGEM " +
                       "AND CO.CODIGO = NS.CDGCO " +
                       "UNION " +
                       "SELECT SC.CDGCL CDGCLNS " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMCLNS " +
                       ",SC.CICLO " +
                       ",'INDIVIDUAL' CLNS " +
                       ",TO_CHAR (SC.INICIO, 'DD/MM/YYYY') INICIO " +
                       ",FNASESORCTABANCO ('C', SC.CDGEM, SC.CDGOCPE, SC.CDGDO) CDGCB " +
                       ",FNASESORCTABANCO ('N', SC.CDGEM, SC.CDGOCPE, SC.CDGDO) NUMCUENTA " +
                       ",FNASESORCTABANCO ('B', SC.CDGEM, SC.CDGOCPE, SC.CDGDO) BANCO " +
                       ",(CASE WHEN SC.CDGDOF = 'C' THEN 'CHEQUE' " +
                              "WHEN SC.CDGDOF = 'O' THEN 'ORDEN DE PAGO' END) DESEMBOLSO " +
                       ",(CASE WHEN SC.SITUACION = 'S' THEN 'Solicitado' " +
                              "WHEN SC.SITUACION = 'A' THEN DECODE ((SELECT PRC.SITUACION " +
                                                                      "FROM PRC " +
                                                                     "WHERE PRC.CDGEM = SC.CDGEM " +
                                                                       "AND PRC.CDGCL = SC.CDGCL " +
                                                                       "AND PRC.CICLO = SC.CICLO " +
                                                                       "AND PRC.CLNS = SC.CLNS), 'A', 'Aut. Cartera', " +
                                                                                                "'T', 'Aut. Tesoreria', " +
                                                                                                "'E', 'Entregado') " +
                       "END) SITUA " +
                       ",SC.CANTSOLIC " +
                       ",SC.CANTAUTOR - (SELECT NVL(SUM(CANTIDAD),0) " +
                                        "FROM MP " +
                                        "WHERE CDGEM = PRC.CDGEM " +
                                        "AND CDGCLNS = PRC.CDGCLNS " +
                                        "AND CICLO = PRC.CICLO " +
                                        "AND CLNS = PRC.CLNS " +
                                        "AND TIPOCARGO = 'IC' " +
                                        "AND TIPO IN ('SV','CM')) CANTAUTORDESC " +
                       ",SC.CDGCO " +
                       ",CO.NOMBRE COORD " +
                       "FROM SC, CL, CO " +
                       "WHERE SC.CDGEM = '" + empresa + "' " +
                       "AND SC.INICIO = '" + fecha + "' " +
                       "AND SC.SITUACION <> 'R' " +
                       "AND SC.CLNS = 'I' " +
                       "AND (SELECT COUNT (*) " +
                            "FROM PRC " +
                            "WHERE PRC.CDGEM = SC.CDGEM " +
                            "AND PRC.CDGCL = SC.CDGCL " +
                            "AND PRC.CICLO = SC.CICLO " +
                            "AND PRC.CLNS = SC.CLNS " +
                            "AND SITUACION IN ('D')) = 0 " +
                       "AND CL.CDGEM = SC.CDGEM " +
                       "AND CL.CODIGO = SC.CDGCL " +
                       "AND CO.CDGEM = SC.CDGEM " +
                       "AND CO.CODIGO = SC.CDGCO " +
                       "UNION " +
                       "SELECT PGS.CDGCLNS " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I','N',NULL,NULL,NULL,NULL) NOMCLNS " +
                       ",PGS.CICLO " +
                       ",'INDIVIDUAL' CLNS " +
                       ",TO_CHAR (PGS.FEXPCHEQUE, 'DD/MM/YYYY') INICIO " +
                       ",PGS.CDGCB " +
                       ",(SELECT CB.NUMERO " +
                          "FROM CB " +
                          "WHERE CB.CDGEM = PGS.CDGEM " +
                          "AND CB.CODIGO = PGS.CDGCB) NUMCUENTA " +
                       ",(SELECT IB.NOMBRE " +
                          "FROM IB, CB " +
                          "WHERE CB.CDGEM = PGS.CDGEM " +
                          "AND CB.CODIGO = PGS.CDGCB " +
                          "AND IB.CDGEM = CB.CDGEM " +
                          "AND IB.CODIGO = CB.CDGIB) BANCO " +
                       ",'CHEQUE' DESEMBOLSO " +
                       ",'DEV GARANTIA' SITUA " +
                       ",ABS(PGS.CANTIDAD) CANTSOLIC " +
                       ",ABS(PGS.CANTIDAD) CANTAUTOR " +
                       ",CL.CDGCO " +
                       ",CO.NOMBRE COORD " +
                       "FROM PAG_GAR_SIM PGS, CAT_MOVS_GAR CMG, CL, CO " +
                       "WHERE PGS.CDGEM = '" + empresa + "' " +
                       "AND PGS.FPAGO = '" + fecha + "' " +
                       "AND PGS.CLNS = 'I' " +
                       "AND PGS.ESTATUS <> 'CA' " +
                       "AND CMG.CODIGO = PGS.ESTATUS " +
                       "AND CMG.TIPO = 'D' " +
                       "AND CL.CDGEM = PGS.CDGEM " +
                       "AND CL.CODIGO = PGS.CDGCLNS " +
                       "AND CO.CDGEM = CL.CDGEM " +
                       "AND CO.CODIGO = CL.CDGCO " +
                       "ORDER BY  CDGCO, CDGCB, CDGCLNS";

        int res = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (res == 1)
        {
            cont = dref.Tables[0].Rows.Count;
            dsRepPrefondeo.dtPrefondeoDataTable dt = new dsRepPrefondeo.dtPrefondeoDataTable();
            try
            {
                cantSolic = 0;
                cantAutor = 0;
                cantSolicBanco = 0;
                cantAutorBanco = 0;
                totalSolic = 0;
                totalAutor = 0;

                if (cont > 0)
                {
                    for (i = 0; i < cont; i++)
                    {
                        band = true;
                        DataRow dr = dt.NewRow();
                        dr["CDGCLNS"] = dref.Tables[0].Rows[i]["CDGCLNS"].ToString();
                        dr["NOMCLNS"] = dref.Tables[0].Rows[i]["NOMCLNS"].ToString();
                        dr["CICLO"] = dref.Tables[0].Rows[i]["CICLO"].ToString();
                        dr["INICIO"] = dref.Tables[0].Rows[i]["INICIO"].ToString();
                        dr["CLNS"] = dref.Tables[0].Rows[i]["CLNS"].ToString();
                        dr["CDGCB"] = dref.Tables[0].Rows[i]["CDGCB"].ToString();
                        dr["NUMCUENTA"] = dref.Tables[0].Rows[i]["NUMCUENTA"].ToString();
                        dr["BANCO"] = dref.Tables[0].Rows[i]["BANCO"].ToString();
                        dr["DESEMBOLSO"] = dref.Tables[0].Rows[i]["DESEMBOLSO"].ToString();
                        dr["SITUA"] = dref.Tables[0].Rows[i]["SITUA"].ToString();
                        dr["CANTSOLIC"] = dref.Tables[0].Rows[i]["CANTSOLIC"].ToString();
                        dr["CANTAUTOR"] = dref.Tables[0].Rows[i]["CANTAUTOR"].ToString();
                        dr["CDGCO"] = dref.Tables[0].Rows[i]["CDGCO"].ToString();
                        dr["COORD"] = dref.Tables[0].Rows[i]["COORD"].ToString();

                        cantSolic += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTSOLIC"].ToString());
                        cantAutor += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTAUTOR"].ToString());
                        cantSolicBanco += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTSOLIC"].ToString());
                        cantAutorBanco += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTAUTOR"].ToString());
                        totalSolic += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTSOLIC"].ToString());
                        totalAutor += Convert.ToDecimal(dref.Tables[0].Rows[i]["CANTAUTOR"].ToString());

                        dt.Rows.Add(dr);

                        if (i + 1 < cont)
                        {
                            sucSig = dref.Tables[0].Rows[i + 1]["CDGCO"].ToString();
                        }
                        sucAct = dref.Tables[0].Rows[i]["CDGCO"].ToString();

                        if (i + 1 < cont)
                        {
                            bancoSig = dref.Tables[0].Rows[i + 1]["CDGCB"].ToString();
                        }
                        bancoAct = dref.Tables[0].Rows[i]["CDGCB"].ToString();

                        if (bancoSig != bancoAct)
                        {
                            DataRow dfec = dt.NewRow();
                            dfec["CDGCLNS"] = "-- SUBTOTAL BANCO --";
                            dfec["CANTSOLIC"] = cantSolicBanco;
                            dfec["CANTAUTOR"] = cantAutorBanco;
                            dt.Rows.Add(dfec);
                            cantSolicBanco = 0;
                            cantAutorBanco = 0;
                        }

                        if (sucSig != sucAct)
                        {
                            //Agrega el registro de subtotal de la Sucursal antes de cambiar 
                            DataRow dfec = dt.NewRow();
                            dfec["CDGCLNS"] = "-- SUBTOTAL SUCURSAL --";
                            dfec["CANTSOLIC"] = cantSolic;
                            dfec["CANTAUTOR"] = cantAutor;
                            dt.Rows.Add(dfec);
                            DataRow drLine = dt.NewRow();
                            dt.Rows.Add(drLine);
                            cantSolic = 0;
                            cantAutor = 0;
                            band = false;
                        }
                    }

                    if (i == cont && band == true)
                    {
                        //Agrega el ultimo registro de subtotal de Cuenta antes del ultimo subtotal de sucursal
                        DataRow dCta = dt.NewRow();
                        dCta["CDGCLNS"] = "-- SUBTOTAL BANCO --";
                        dCta["CANTSOLIC"] = cantSolicBanco;
                        dCta["CANTAUTOR"] = cantAutorBanco;
                        dt.Rows.Add(dCta);

                        //Agrega el ultimo registro de subtotal de Sucursal
                        DataRow dfec = dt.NewRow();
                        dfec["CDGCLNS"] = "-- SUBTOTAL SUCURSAL --";
                        dfec["CANTSOLIC"] = cantSolic;
                        dfec["CANTAUTOR"] = cantAutor;
                        dt.Rows.Add(dfec);
                        DataRow drLine = dt.NewRow();
                        dt.Rows.Add(drLine);
                    }
                    //Agrega el registro de totales del reporte
                    DataRow dtot = dt.NewRow();
                    dtot["CDGCLNS"] = "-- TOTAL --";
                    dtot["NOMCLNS"] = cont;
                    dtot["CANTSOLIC"] = totalSolic;
                    dtot["CANTAUTOR"] = totalAutor;
                    dt.Rows.Add(dtot);
                    ds.Tables.Add(dt);
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return "";
            }

            xml = ds.GetXml();
        }
        return xml;
    }

    //METODO QUE EXTRAE LA INFORMACION QUE SE DESPLEGARA EN EL REPORTE DE PRESTAMOS
    [WebMethod]
    public string getRepPrestamos(int prestamos, int ciclos, string fecIniDesde,
                                  string fecIniHasta, string fecFinDesde, string fecFinHasta,
                                  string fecPagos, int sitCart, int sitTes, int sitSaldo,
                                  int sitLiq, int sitDev, string tipoCart, string usuario,
                                  string nomUsuario, string region, string coord, string asesor)
    {
        DataSet dref = new DataSet();
        DataSet ds = new DataSet();

        dsRepPrestamos.dtPrestamosDataTable dt = new dsRepPrestamos.dtPrestamosDataTable();

        string empresa = cdgEmpresa;
        string xml = "";
        int i;
        int contFilas;
        int iRes;
        try
        {
            iRes = oE.myExecuteNonQuery("SP_REP_PRESTAMOS", CommandType.StoredProcedure,
                     oP.ParamsPrestamos(empresa, fecIniDesde, fecIniHasta, usuario, region, coord, asesor, fecPagos,
                                        Convert.ToInt32(tipoCart), sitSaldo, sitLiq, sitCart, sitTes, sitDev, ciclos,
                                        fecFinDesde, fecFinHasta));

            string query = "SELECT RS.* " +
                           ",TO_CHAR(SYSDATE,'DD/MM/YYYY') FECHAIMP " +
                           ",TO_CHAR(SYSDATE,'HH24:MI:SS') HORAIMP " +
                           "FROM REP_PRESTAMOS RS " +
                           "WHERE RS.CDGEM = '" + empresa + "' " +
                           "AND RS.CDGPE = '" + usuario + "' " +
                           "ORDER BY RS.INICIO";

            iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

            contFilas = dref.Tables[0].Rows.Count;

            for (i = 0; i < contFilas; i++)
            {
                DataRow drPrn = dt.NewRow();
                drPrn["COD_GRUPO"] = dref.Tables[0].Rows[i]["CDGCLNS"];
                drPrn["GRUPO"] = dref.Tables[0].Rows[i]["NOMCLNS"];
                drPrn["CICLO"] = dref.Tables[0].Rows[i]["CICLO"];
                drPrn["INICIO"] = Convert.ToDateTime(dref.Tables[0].Rows[i]["INICIO"]).ToString("dd/MM/yyyy");
                drPrn["PLAZO"] = dref.Tables[0].Rows[i]["PLAZO"];
                drPrn["PERIODICIDAD"] = dref.Tables[0].Rows[i]["PERIODICIDAD"];
                drPrn["FIN"] = Convert.ToDateTime(dref.Tables[0].Rows[i]["FIN"]).ToString("dd/MM/yyyy");
                drPrn["TASA"] = dref.Tables[0].Rows[i]["TASA"];
                drPrn["PARCIALIDAD"] = dref.Tables[0].Rows[i]["PARCIALIDAD"];
                drPrn["SITUACION"] = dref.Tables[0].Rows[i]["SITUACION"];
                drPrn["MONEDA"] = dref.Tables[0].Rows[i]["MONEDA"];
                drPrn["CANT_AUTOR"] = dref.Tables[0].Rows[i]["CANTAUTOR"];
                drPrn["CANT_ENTRE"] = dref.Tables[0].Rows[i]["CANTENTRE"];
                drPrn["CANT_TOTAL"] = dref.Tables[0].Rows[i]["TOTALPAGAR"];
                drPrn["PAGOS_COMP"] = dref.Tables[0].Rows[i]["PAGOSCOMP"];
                drPrn["CARGOS"] = dref.Tables[0].Rows[i]["CARGOS"];
                drPrn["ABONOS"] = dref.Tables[0].Rows[i]["ABONOS"];
                drPrn["PAGADO_CAPITAL"] = dref.Tables[0].Rows[i]["PAGADOCAP"];
                drPrn["PAGADO_INTERES"] = dref.Tables[0].Rows[i]["PAGADOINT"];
                drPrn["PAGADO_RECARGOS"] = dref.Tables[0].Rows[i]["PAGADOREC"];
                drPrn["SDO_CAPITAL"] = dref.Tables[0].Rows[i]["SALDOCAP"];
                drPrn["FEC_ULT_PAGO"] = dref.Tables[0].Rows[i]["ULTIMOPAGFEC"].ToString() != "" ? Convert.ToDateTime(dref.Tables[0].Rows[i]["ULTIMOPAGFEC"]).ToString("dd/MM/yyyy") : "";
                drPrn["ULT_PAGO"] = dref.Tables[0].Rows[i]["ULTIMOPAGCANT"];
                drPrn["SDO_TOTAL"] = dref.Tables[0].Rows[i]["SALDOTOTAL"];
                drPrn["COD_ASESOR"] = dref.Tables[0].Rows[i]["CDGOCPE"];
                drPrn["ASESOR"] = dref.Tables[0].Rows[i]["NOMPE"];
                drPrn["COD_REGION"] = dref.Tables[0].Rows[i]["CDGRG"];
                drPrn["REGION"] = dref.Tables[0].Rows[i]["NOMRG"];
                drPrn["COD_SUCURSAL"] = dref.Tables[0].Rows[i]["CDGCO"];
                drPrn["SUCURSAL"] = dref.Tables[0].Rows[i]["NOMCO"];
                drPrn["COD_COORD"] = dref.Tables[0].Rows[i]["CDGPECO"];
                drPrn["COORDINADOR"] = dref.Tables[0].Rows[i]["NOMPECO"];
                drPrn["MUJERES"] = dref.Tables[0].Rows[i]["MUJERES"];
                drPrn["HOMBRES"] = dref.Tables[0].Rows[i]["HOMBRES"];
                drPrn["REFERENCIA"] = dref.Tables[0].Rows[i]["REFPAG"];
                drPrn["REFERENCIAGL"] = dref.Tables[0].Rows[i]["REFGAR"];
                drPrn["SDO_GL"] = dref.Tables[0].Rows[i]["SALDOGL"];
                drPrn["MORA_TOTAL"] = dref.Tables[0].Rows[i]["MORATOTAL"];
                drPrn["MORA_CAPITAL"] = dref.Tables[0].Rows[i]["MORACAP"];
                drPrn["MORA_INTERES"] = dref.Tables[0].Rows[i]["MORAINT"];
                drPrn["DIAS_MORA"] = dref.Tables[0].Rows[i]["DIAS_MORA"];
                drPrn["RECARGOS"] = dref.Tables[0].Rows[i]["MORATORIOS"];
                drPrn["FECHA_REP"] = Convert.ToDateTime(dref.Tables[0].Rows[i]["FECHA_REP"]).ToString("dd/MM/yyyy");
                drPrn["NOMTPC"] = dref.Tables[0].Rows[i]["NOMTPC"];
                drPrn["NOMPCR"] = dref.Tables[0].Rows[i]["NOMPCR"];
                dt.Rows.Add(drPrn);
            }

            if (dref.Tables[0].Rows.Count > 0)
            {
                DataRow dtot = dt.NewRow();
                dtot["COD_GRUPO"] = "-- TOTAL --";
                dtot["CANT_AUTOR"] = Convert.ToDecimal(dt.Compute("Count(CANT_ENTRE)", ""));
                dtot["CANT_ENTRE"] = Convert.ToDecimal(dt.Compute("Sum(CANT_ENTRE)", ""));
                dt.Rows.Add(dtot);
            }

            ds.Tables.Add(dt);
            xml = ds.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }

    //METODO QUE CONSULTA LAS CAUSAS DE RECHAZO DE CREDITO EN UN PERIODO DE TIEMPO
    [WebMethod]
    public string getRepRechazoCredito(string fechaIni, string fechaFin)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TO_CHAR(RE.FECHARECHAZO, 'DD/MM/YYYY') FECHA_RECH " +
                       ",TO_CHAR(SN.INICIO, 'DD/MM/YYYY') FECHA_INICIO " +
                       ",RE.CDGCL COD_ACRED " +
                       ",NOMBREC(NULL,NULL,NULL,'A',CL.NOMBRE1,CL.NOMBRE2,CL.PRIMAPE,CL.SEGAPE) NOMBRE_CL " +
                       ",RE.CDGNS COD_GRUPO " +
                       ",NS.NOMBRE GRUPO " +
                       ",RE.CICLO " +
                       ",SC.CANTSOLIC " +
                       ",CR.DESCRIPCION CAUSA_RECH " +
                       "FROM SC_RECHAZO RE, CAT_CAUSA_RECHAZO CR, CL, NS, SN, SC " +
                       "WHERE RE.CDGEM = '" + empresa + "' " +
                       "AND TRUNC(RE.FECHARECHAZO) BETWEEN '" + fechaIni + "' AND '" + fechaFin + "' " +
                       "AND CR.CODIGO = RE.CDGRECH " +
                       "AND NS.CDGEM = RE.CDGEM " +
                       "AND NS.CODIGO = RE.CDGNS " +
                       "AND CL.CDGEM = RE.CDGEM " +
                       "AND CL.CODIGO = RE.CDGCL " +
                       "AND SN.CDGEM = RE.CDGEM " +
                       "AND SN.CDGNS = RE.CDGNS " +
                       "AND SN.CICLO = RE.CICLO " +
                       "AND SC.CDGEM = RE.CDGEM " +
                       "AND SC.CDGNS = RE.CDGNS " +
                       "AND SC.CICLO = RE.CICLO " +
                       "AND SC.CDGCL = RE.CDGCL " +
                       "ORDER BY FECHARECHAZO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LOS SALDOS AL CIERRE DEL DIA 
    [WebMethod]
    public string getRepSaldoCierre(string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT DISTINCT CD.REGION " +
                       ",CD.COD_SUCURSAL " +
                       ",CD.NOM_SUCURSAL " +
                       ",CD.COD_ASESOR " +
                       ",CD.NOM_ASESOR " +
                       ",CD.CDGCLNS COD_GPO " +
                       ",CD.NOMBRE NOM_GPO " +
                       ",CD.CICLO " +
                       ",CD.INICIO " +
                       ",TO_CHAR(CD.INICIO,'DD/MM/YYYY') FINICIO " +
                       ",TO_CHAR(CD.FIN,'DD/MM/YYYY') FFIN " +
                       ",TO_CHAR(CD.FECHA_LIQUIDA,'DD/MM/YYYY') FLIQUIDA " +
                       ",CD.MONTO_ENTREGADO,CD.TASA,CD.PLAZO " +
                       ",ROUND(CD.SDO_CAPITAL,2) SDOCAPITAL " +
                       ",ROUND(CD.SDO_INTERES,2) SDOINTERES " +
                       ",ROUND(CD.SDO_RECARGOS,2) SDORECARGOS " +
                       ",ROUND(CD.SDO_TOTAL,2) SDOTOTAL  " +
                       ",ROUND(CD.MORA_CAPITAL,2) MORACAP " +
                       ",ROUND(CD.MORA_INTERES,2) MORAINT " +
                       ",ROUND(CD.MORA_TOTAL,2) MORATOTAL " +
                       ",((SELECT NVL(SUM(DEV_DIARIO),0) FROM DEVENGO_DIARIO WHERE CDGEM = CD.CDGEM AND CDGNS = CD.CDGNS AND CICLO = CD.CICLO AND FECHA_CALC <= '" + fecha + "') - CD.INTERES_PAGADO) SDO_INT_DEV_NO_COB " +
                       ",(ABS(CD.INTERES_GLOBAL) - (SELECT NVL(SUM(DEV_DIARIO),0) FROM DEVENGO_DIARIO WHERE CDGEM = CD.CDGEM AND CDGNS = CD.CDGNS AND CICLO = CD.CICLO AND FECHA_CALC <= '" + fecha + "')) SDO_INT_POR_DEV " +
                       ",NVL(DIAS_MORA,0) DIAS_MORA " +
                       ",CD.PERIODO " +
                       ",(SELECT DISTINCT LC.DESCRIPCION " +
                       "FROM PRN, PRC, LC " +
                       "WHERE PRN.CDGEM = CD.CDGEM " +
                       "AND PRN.CDGNS = CD.CDGNS " +
                       "AND (PRN.CICLO = CD.CICLO OR PRN.CICLOD = CD.CICLO) " +
                       "AND PRC.CDGEM = PRN.CDGEM " +
                       "AND PRC.CDGNS = PRN.CDGNS " +
                       "AND PRC.CICLO = PRN.CICLO " +
                       "AND PRC.CDGEM = LC.CDGEM " +
                       "AND PRC.CDGORF = LC.CDGORF " +
                       "AND PRC.CDGLC = LC.CODIGO " +
                       ") FUENTE_FONDEO " +
                       ",PRC.CDGMO MONEDA " +
                       ",DECODE(PRC.NATURALEZA, 'A', 'ACTIVO', 'P', 'PASIVO') NATURALEZA " +
                       "FROM TBL_CIERRE_DIA CD, DEVENGO_DIARIO DD, PRC " +
                       "WHERE DD.CDGEM(+) = CD.CDGEM " +
                       "AND DD.CDGNS(+) = CD.CDGNS " +
                       "AND DD.CICLO(+) = CD.CICLO " +
                       "AND DD.FECHA_CALC(+) = CD.FECHA_CALC " +
                       "AND CD.CDGEM = '" + empresa + "' " +
                       "AND CD.FECHA_CALC = '" + fecha + "' " +
                       "AND CD.FECHA_LIQUIDA IS NULL " +
                       "AND PRC.CDGEM = CD.CDGEM " +
                       "AND PRC.CDGCLNS = CD.CDGCLNS " +
                       "AND PRC.CICLO = CD.CICLO " +
                       "AND PRC.CLNS = CD.CLNS " +
                       "ORDER BY CD.INICIO, COD_GPO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        /*if (dref.Tables[0].Rows.Count > 0)
        {
            DataRow dtot = dref.Tables[0].NewRow();
            dtot["REGION"] = "-- TOTAL --";
            dtot["COD_SUCURSAL"] = Convert.ToDecimal(dref.Tables[0].Compute("Count(PLAZO)", ""));
            dtot["MONTO_ENTREGADO"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(MONTO_ENTREGADO)", ""));
            dtot["SDOCAPITAL"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SDOCAPITAL)", ""));
            dtot["SDOINTERES"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SDOINTERES)", ""));
            dtot["SDORECARGOS"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SDORECARGOS)", ""));
            dtot["SDOTOTAL"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SDOTOTAL)", ""));
            dtot["SDO_INT_DEV_NO_COB"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SDO_INT_DEV_NO_COB)", ""));
            dtot["SDO_INT_POR_DEV"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SDO_INT_POR_DEV)", ""));
            dref.Tables[0].Rows.Add(dtot);
        }*/
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE CONSULTA EL SALDO DE CAPITAL E INTERES DEL GRUPO EN DETERMINADO CICLO
    [WebMethod]
    public string getSaldoGrupo(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SALDOCAPITALPRN(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, PRN.CANTENTRE, PRN.TASA, PRN.PLAZO, PRN.PERIODICIDAD, PRN.CDGMCI, PRN.INICIO, PRN.DIAJUNTA, PRN.MULTPER, PRN.PERIGRCAP, PRN.PERIGRINT, PRN.DESFASEPAGO, PRN.CDGTI, PRN.MODOAPLIRECA, TRUNC(SYSDATE), NULL, 'N') CAPITAL " +
                       ",FNSDOINTERES(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, TRUNC(SYSDATE)) INTERES " +
                       "FROM PRN " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE OBTIENE DIFERENTES PROMEDIOS DURANTE EL MES INDICADO
    [WebMethod]
    public string getRepSaldoPromMens(string mes, string anio)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TCD.REGION " +
                       ",TCD.NOM_SUCURSAL " +
                       ",TCD.COD_ASESOR " +
                       ",TCD.NOM_ASESOR " +
                       ",ROUND((SUM(TCD.MONTO_ENTREGADO)/TO_CHAR(LAST_DAY('01/' || LPAD(" + mes + ",2,'0') || '/' || " + anio + "),'DD')),2) CANTENTRE " +
                       ",ROUND((SUM(TCD.SDO_CAPITAL)/TO_CHAR(LAST_DAY('01/' || LPAD(" + mes + ",2,'0') || '/' || " + anio + "),'DD')),2) SDOCAPITAL " +
                       ",ROUND((SUM(TCD.SDO_TOTAL)/TO_CHAR(LAST_DAY('01/' || LPAD(" + mes + ",2,'0') || '/' || " + anio + "),'DD')),2) SDOTOTAL " +
                       ",ROUND((SUM(TCD.MORA_TOTAL)/TO_CHAR(LAST_DAY('01/' || LPAD(" + mes + ",2,'0') || '/' || " + anio + "),'DD')),2) MORA " +
                       ",ROUND((COUNT(TCD.CDGNS)/TO_CHAR(LAST_DAY('01/' || LPAD(" + mes + ",2,'0') || '/' || " + anio + "),'DD')),2) GRUPOS " +
                       ",ROUND((SUM(TCD.NO_CLIENTES)/TO_CHAR(LAST_DAY('01/' || LPAD(" + mes + ",2,'0') || '/' || " + anio + "),'DD')),2) CLIENTES " +
                       "FROM TBL_CIERRE_DIA TCD " +
                       "WHERE TCD.CDGEM = '" + empresa + "' " +
                       "AND TO_NUMBER(TO_CHAR(TCD.FECHA_CALC,'MM')) = " + mes + " " +
                       "AND TO_NUMBER(TO_CHAR(TCD.FECHA_CALC,'YYYY')) = " + anio + " " +
                       "GROUP BY TCD.REGION " +
                       ",TCD.NOM_SUCURSAL " +
                       ",TCD.COD_ASESOR " +
                       ",TCD.NOM_ASESOR";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE OBTIENE DIFERENTES PROMEDIOS DURANTE EL MES INDICADO
    [WebMethod]
    public string getRepSolicTrans(string fecha, string secuencia, string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CO.NOMBRE CONVENIO " +
                       ",TO_CHAR(CD.FECHA,'DD/MM/YYYY') FECHA " +
                       ",PRC.CDGCL CODIGO " +
                       ",PRC.CICLO " +
                       ",PRC.CDGCL || PRC.CICLO CREDITO " +
                       ",TO_CHAR(PRC.INICIO, 'DD/MM/YYYY') INICIO " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMBRE " +
                       ",CB.NOMBRE BANCO " +
                       ",CD.CUENTA CLABE " +
                       ",CD.MONTO " +
                       "FROM CL_DISPERSION CD, PRC, CL, CO, CAT_BANCO CB " +
                       "WHERE CD.CDGEM = '" + empresa + "' " +
                       "AND CD.FECHA = '" + fecha + "' " +
                       "AND CD.SECUENCIA = '" + secuencia + "' " +
                       "AND CD.REPORTADOPE = '" + usuario + "' " +
                       "AND PRC.CDGEM = CD.CDGEM " +
                       "AND PRC.CDGCLNS = CD.CDGCL " +
                       "AND PRC.CICLO = CD.CICLO " +
                       "AND PRC.CLNS = CD.CLNS " +
                       "AND CL.CDGEM = PRC.CDGEM " +
                       "AND CL.CODIGO = PRC.CDGCL " +
                       "AND CO.CDGEM = PRC.CDGEM " +
                       "AND CO.CODIGO = PRC.CDGCO " +
                       "AND CB.CODIGO = CD.CDGBANCO " +
                       "ORDER BY PRC.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (dref.Tables[0].Rows.Count > 0)
        {
            DataRow dtot = dref.Tables[0].NewRow();
            dtot["CONVENIO"] = "-- TOTAL --";
            dtot["MONTO"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(MONTO)", ""));
            dref.Tables[0].Rows.Add(dtot);
        }

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE OBTIENE EL REPORTE DE SEGUIMIENTO DE MOVIMIENTOS SOLICITADO PARA PLD
    [WebMethod]
    public string getRepSeguimientoMovs(string codigo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = string.Empty;
        string empresa = cdgEmpresa;

        string query = "SELECT CDGCLNS " +
                       ",CASE WHEN CLNS = 'I' THEN " +
                            "(SELECT NOMBREC(CL.CDGEM,CL.CODIGO,'I','N',NULL,NULL,NULL,NULL) FROM CL WHERE CDGEM = MP.CDGEM AND CODIGO = MP.CDGCLNS) " +
                       "WHEN CLNS = 'G' THEN " +
                            "(SELECT NOMBRE FROM NS WHERE CDGEM = MP.CDGEM AND CODIGO = MP.CDGCLNS) " +
                       "END NOMCLNS " +
                       ",CICLO " +
                       ",TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA " +
                       ",TRUNC(CANTIDAD,2) MONTO " +
                       ",TRUNC(PAGADOCAP,2) CAPITAL " +
                       ",TRUNC(PAGADOINT,2) INTERES " +
                       ",TRUNC(PAGADOREC,2) RECARGOS " + 
                       ",CDGCB " +
                       "FROM MP " +
                       "WHERE CDGEM = '" + cdgEmpresa + "' " +
                       "AND CDGCLNS = '" + codigo + "' " +
                       "AND CICLO = '" + ciclo + "' " +
                       "AND TIPO = 'PD' " +
                       "ORDER BY FREALDEP";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    #endregion
}