using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Oracle.DataAccess.Client;

/// <summary>
/// Summary description for Parameters
/// </summary>
public class Parameters
{
    public Parameters()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    
    #region ORACLE_PARAMETERS

    public OracleParameter[] ParamsAgregaAcred(string empresa, string grupo, string acred, DateTime fecha)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECALTA", OracleDbType.Date),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaConsulta(string empresa, string instCred, string acred, string folioOtor, string folioCons, 
                                                string cadCons, string cadResp, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFOLIOOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pFOLIOCONS", OracleDbType.Varchar2),
                                               new OracleParameter("pCADCONS", OracleDbType.Clob),
                                               new OracleParameter("pCADRESP", OracleDbType.Clob),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = folioOtor;
        OracleParameters[4].Value = folioCons;
        OracleParameters[5].Value = cadCons;
        OracleParameters[6].Value = cadResp;
        OracleParameters[7].Value = usuario;
        OracleParameters[8].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegConsulta(string empresa, string instCred, string acred, string fecConsulta, string idBuro, string cveOtorga,
                                                   string nomOtorga, string telOtorga, string tipoContrato, string cveMoneda, decimal importe, 
                                                   string tipoRespons, string consNuevo, string resFinal)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECCONS", OracleDbType.Varchar2),
                                               new OracleParameter("pIDBURO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pTELOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOCONT", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("pIMPORTE", OracleDbType.Decimal),
                                               new OracleParameter("pTIPORESP", OracleDbType.Varchar2),
                                               new OracleParameter("pCONSNUEVO", OracleDbType.Varchar2),
                                               new OracleParameter("pRESFINAL", OracleDbType.Varchar2),
                                               
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecConsulta;
        OracleParameters[4].Value = idBuro;
        OracleParameters[5].Value = cveOtorga;
        OracleParameters[6].Value = nomOtorga;
        OracleParameters[7].Value = telOtorga;
        OracleParameters[8].Value = tipoContrato;
        OracleParameters[9].Value = cveMoneda;
        OracleParameters[10].Value = importe;
        OracleParameters[11].Value = tipoRespons;
        OracleParameters[12].Value = consNuevo;
        OracleParameters[13].Value = resFinal;
        
        OracleParameters[14].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegCuenta(string empresa, string instCred, string acred, string fecAct, string regImp, string cveOtorga,
                                                 string nomOtorga, string idSIC, string cuenta, string tipoRespons, string tipoCuenta, 
                                                 string tipoContrato, string cveMoneda, decimal valorActivo, int numPagos, string frecPagos, 
                                                 decimal montoPagar, string fecCuenta, string fecUltPago, string fecUltCompra,
                                                 string fecCierreCta, string fecRep, string modoRep, string fecCtaCero, string garantia, 
                                                 decimal credMax, decimal saldoAct, decimal limCred, decimal saldoVenc, decimal pagosVenc, 
                                                 string formaPago, string histPago, string fecRecHistPago, string fecAntHistPago, 
                                                 string cveObs, int totalPagos, int totalPagosMOP02, int totalPagosMOP03, int totalPagosMOP04, 
                                                 int totalPagosMOP05, decimal impSaldoMora, string fecSaldoMora, string MOPHistorico, 
                                                 string fecRestruc, string anio1, string anio2, string anio3, string mes1, string mes2, string mes3,
                                                 string segMes1, string segMes2, string segMes3)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECACT", OracleDbType.Varchar2),
                                               new OracleParameter("pREGIMP", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMOTOR", OracleDbType.Varchar2),
                                               new OracleParameter("pSIC", OracleDbType.Varchar2),
                                               new OracleParameter("pCUENTA", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPORESP", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOCTA", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOCONT", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGMO", OracleDbType.Varchar2),
                                               new OracleParameter("pVALORACT", OracleDbType.Decimal),
                                               new OracleParameter("pNUMPAGOS", OracleDbType.Int32),
                                               new OracleParameter("pFRECPAGOS", OracleDbType.Varchar2),
                                               new OracleParameter("pMONTO", OracleDbType.Decimal),
                                               new OracleParameter("pFECCTA", OracleDbType.Varchar2),
                                               new OracleParameter("pFECULTPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECULTCOMP", OracleDbType.Varchar2),
                                               new OracleParameter("pFECFINCTA", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREP", OracleDbType.Varchar2),
                                               new OracleParameter("pMODOREP", OracleDbType.Varchar2),
                                               new OracleParameter("pFECCTACERO", OracleDbType.Varchar2),
                                               new OracleParameter("pGARANTIA", OracleDbType.Varchar2),
                                               new OracleParameter("pCREDMAX", OracleDbType.Decimal),
                                               new OracleParameter("pSALDOACT", OracleDbType.Decimal),
                                               new OracleParameter("pLIMCRED", OracleDbType.Decimal),
                                               new OracleParameter("pSALDOVENC", OracleDbType.Decimal),
                                               new OracleParameter("pPAGOSVENC", OracleDbType.Decimal),
                                               new OracleParameter("pFORMAPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pHISTPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECRECHPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pFECANTHPAGO", OracleDbType.Varchar2),
                                               new OracleParameter("pCVEOBS", OracleDbType.Varchar2),
                                               new OracleParameter("pTOTALPAGOS", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP02", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP03", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP04", OracleDbType.Int32),
                                               new OracleParameter("pPAGOSMOP05", OracleDbType.Int32),
                                               new OracleParameter("pIMPSALDOMORA", OracleDbType.Decimal),
                                               new OracleParameter("pFECSALDOMORA", OracleDbType.Varchar2),
                                               new OracleParameter("pMOPHIST", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREST", OracleDbType.Varchar2),

                                               new OracleParameter("pANIO1", OracleDbType.Varchar2),
                                               new OracleParameter("pANIO2", OracleDbType.Varchar2),
                                               new OracleParameter("pANIO3", OracleDbType.Varchar2),
                                               new OracleParameter("pMES1", OracleDbType.Varchar2),
                                               new OracleParameter("pMES2", OracleDbType.Varchar2),
                                               new OracleParameter("pMES3", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGMES1", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGMES2", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGMES3", OracleDbType.Varchar2),

                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecAct;
        OracleParameters[4].Value = regImp;
        OracleParameters[5].Value = cveOtorga;
        OracleParameters[6].Value = nomOtorga;
        OracleParameters[7].Value = idSIC;
        OracleParameters[8].Value = cuenta;
        OracleParameters[9].Value = tipoRespons;
        OracleParameters[10].Value = tipoCuenta;
        OracleParameters[11].Value = tipoContrato;
        OracleParameters[12].Value = cveMoneda;
        OracleParameters[13].Value = valorActivo;
        OracleParameters[14].Value = numPagos;
        OracleParameters[15].Value = frecPagos;
        OracleParameters[16].Value = montoPagar;
        OracleParameters[17].Value = fecCuenta;
        OracleParameters[18].Value = fecUltPago;
        OracleParameters[19].Value = fecUltCompra;
        OracleParameters[20].Value = fecCierreCta;
        OracleParameters[21].Value = fecRep;
        OracleParameters[22].Value = modoRep;
        OracleParameters[23].Value = fecCtaCero;
        OracleParameters[24].Value = garantia;
        OracleParameters[25].Value = credMax;
        OracleParameters[26].Value = saldoAct;
        OracleParameters[27].Value = limCred;
        OracleParameters[28].Value = saldoVenc;
        OracleParameters[29].Value = pagosVenc;
        OracleParameters[30].Value = formaPago;
        OracleParameters[31].Value = histPago;
        OracleParameters[32].Value = fecRecHistPago;
        OracleParameters[33].Value = fecAntHistPago;
        OracleParameters[34].Value = cveObs;
        OracleParameters[35].Value = totalPagos;
        OracleParameters[36].Value = totalPagosMOP02;
        OracleParameters[37].Value = totalPagosMOP03;
        OracleParameters[38].Value = totalPagosMOP04;
        OracleParameters[39].Value = totalPagosMOP05;
        OracleParameters[40].Value = impSaldoMora;
        OracleParameters[41].Value = fecSaldoMora;
        OracleParameters[42].Value = MOPHistorico;
        OracleParameters[43].Value = fecRestruc;

        OracleParameters[44].Value = anio1;
        OracleParameters[45].Value = anio2;
        OracleParameters[46].Value = anio3;
        OracleParameters[47].Value = mes1;
        OracleParameters[48].Value = mes2;
        OracleParameters[49].Value = mes3;
        OracleParameters[50].Value = segMes1;
        OracleParameters[51].Value = segMes2;
        OracleParameters[52].Value = segMes3;

        OracleParameters[53].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegDireccion(string empresa, string instCred, string acred, string dir1, string dir2, string colonia, string municipio, 
                                                    string ciudad, string estado, string codPostal, string fecResid, string telefono, string ext, 
                                                    string fax, string tipoDom, string indEspDom, string fecRepDir)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2), 
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pDIR1", OracleDbType.Varchar2),
                                               new OracleParameter("pDIR2", OracleDbType.Varchar2),
                                               new OracleParameter("pCOLONIA", OracleDbType.Varchar2),
                                               new OracleParameter("pMUNIC", OracleDbType.Varchar2),
                                               new OracleParameter("pCIUDAD", OracleDbType.Varchar2),
                                               new OracleParameter("pESTADO", OracleDbType.Varchar2),
                                               new OracleParameter("pCODPOSTAL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECRESID", OracleDbType.Varchar2),
                                               new OracleParameter("pTELEFONO", OracleDbType.Varchar2), 
                                               new OracleParameter("pEXT", OracleDbType.Varchar2),
                                               new OracleParameter("pFAX", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPODOM", OracleDbType.Varchar2),
                                               new OracleParameter("pINDESPDOM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREPDIR", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = dir1;
        OracleParameters[4].Value = dir2;
        OracleParameters[5].Value = colonia;
        OracleParameters[6].Value = municipio;
        OracleParameters[7].Value = ciudad;
        OracleParameters[8].Value = estado;
        OracleParameters[9].Value = codPostal;
        OracleParameters[10].Value = fecResid;
        OracleParameters[11].Value = telefono;
        OracleParameters[12].Value = ext;
        OracleParameters[13].Value = fax;
        OracleParameters[14].Value = tipoDom;
        OracleParameters[15].Value = indEspDom;
        OracleParameters[16].Value = fecRepDir;
        OracleParameters[17].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegMensaje(string empresa, string instCred, string acred, string tipoMens, string leyenda)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPOMENS", OracleDbType.Varchar2),
                                               new OracleParameter("pLEYENDA", OracleDbType.Varchar2),
                                               
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = tipoMens;
        OracleParameters[4].Value = leyenda;
        OracleParameters[5].Direction = ParameterDirection.Output;
        
        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegNombre(string empresa, string instCred, string acred, string primape, string segape,
                                                 string opcape, string nombre1, string nombre2, string fecNac,
                                                 string rfc, string curp, string prefPers, string subfijo, string nac,
                                                 string resid, string licencia, string edoCivil, string sexo,
                                                 string cedula, string ife, string impOtroPai, string otroPai,
                                                 int depend, string edadDepend, string fecInfoDepend, string fecDefunc)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pPRIMAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pSEGAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pOPCAPE", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMBRE1", OracleDbType.Varchar2),
                                               new OracleParameter("pNOMBRE2", OracleDbType.Varchar2),
                                               new OracleParameter("pNACIMIENTO", OracleDbType.Varchar2),
                                               new OracleParameter("pRFC", OracleDbType.Varchar2),
                                               new OracleParameter("pCURP", OracleDbType.Varchar2),
                                               new OracleParameter("pPREFPERS", OracleDbType.Varchar2),
                                               new OracleParameter("pSUBFIJO", OracleDbType.Varchar2), 
                                               new OracleParameter("pNAC", OracleDbType.Varchar2),
                                               new OracleParameter("pRESID", OracleDbType.Varchar2),
                                               new OracleParameter("pLICENCIA", OracleDbType.Varchar2),
                                               new OracleParameter("pEDOCIVIL", OracleDbType.Varchar2),
                                               new OracleParameter("pSEXO", OracleDbType.Varchar2),
                                               new OracleParameter("pCEDULA", OracleDbType.Varchar2),
                                               new OracleParameter("pIFE", OracleDbType.Varchar2),
                                               new OracleParameter("pIMPOTROPAI", OracleDbType.Varchar2),
                                               new OracleParameter("pOTROPAI", OracleDbType.Varchar2),
                                               new OracleParameter("pDEPEND", OracleDbType.Int32),
                                               new OracleParameter("pEDADDEPEND", OracleDbType.Varchar2),
                                               new OracleParameter("pFECINFODEPEND", OracleDbType.Varchar2),
                                               new OracleParameter("pFECDEFUNC", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = primape;
        OracleParameters[4].Value = segape;
        OracleParameters[5].Value = opcape;
        OracleParameters[6].Value = nombre1;
        OracleParameters[7].Value = nombre2;
        OracleParameters[8].Value = fecNac;
        OracleParameters[9].Value = rfc;
        OracleParameters[10].Value = curp;
        OracleParameters[11].Value = prefPers;
        OracleParameters[12].Value = subfijo;
        OracleParameters[13].Value = nac;
        OracleParameters[14].Value = resid;
        OracleParameters[15].Value = licencia;
        OracleParameters[16].Value = edoCivil;
        OracleParameters[17].Value = sexo;
        OracleParameters[18].Value = cedula;
        OracleParameters[19].Value = ife;
        OracleParameters[20].Value = impOtroPai;
        OracleParameters[21].Value = otroPai;
        OracleParameters[22].Value = depend;
        OracleParameters[23].Value = edadDepend;
        OracleParameters[24].Value = fecInfoDepend;
        OracleParameters[25].Value = fecDefunc;
        OracleParameters[26].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAltaSegResumen(string empresa, string instCred, string acred, string fecRegBuro, int numMOP07, int numMOP06, 
                                                  int numMOP05, int numMOP04, int numMOP03, int numMOP02, int numMOP01, int numMOP00, 
                                                  int numMOPUR, int numCtas, int numCtasFijos, int numCtasRev, int numCtasCer, int numCtasNeg, 
                                                  int numCtasMOP, int numCtasDisp, int numSolic, string indNvaDir, string mensaje,
                                                  string indExistDec, string cveMoneda, decimal totCredMaxRev, decimal totLimCredRev,
                                                  decimal totSdoActRev, decimal totSdoVencRev, decimal totPagosRev, int porcLimCredRev,
                                                  decimal totCredMaxFijos, decimal totSdoActFijos, decimal totSdoVencFijos, decimal impTotPagFijos,
                                                  int numMOP96, int numMOP97, int numMOP99, string fecCtaAnt, string fecCtaRec, int numTotSolicRep,
                                                  string fecRecRep, int numTotCtasCob, string fecCtaRecCob, int numTotSolicCob, string fecSolicCob)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pINSTCRED", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pFECREGBURO", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMMOP07", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP06", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP05", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP04", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP03", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP02", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP01", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP00", OracleDbType.Int32), 
                                               new OracleParameter("pNUMMOPUR", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTAS", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASFIJOS", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASREV", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASCER", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASNEG", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASMOP", OracleDbType.Int32),
                                               new OracleParameter("pNUMCTASDISP", OracleDbType.Int32),
                                               new OracleParameter("pNUMSOLIC", OracleDbType.Int32),
                                               new OracleParameter("pINDNVADIR", OracleDbType.Varchar2),
                                               new OracleParameter("pMENSAJE", OracleDbType.Varchar2),
                                               new OracleParameter("pINDEXISTDEC", OracleDbType.Varchar2),
                                               new OracleParameter("pCVEMONEDA", OracleDbType.Varchar2),
                                               new OracleParameter("pTOTCREDMAXREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTLIMCREDREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOACTREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOVENCREV", OracleDbType.Decimal),
                                               new OracleParameter("pTOTPAGREV", OracleDbType.Decimal),
                                               new OracleParameter("pPORCLIMCREDREV", OracleDbType.Int32),
                                               new OracleParameter("pTOTCREDMAXFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOACTFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pTOTSDOVENCFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pIMPTOTPAGFIJOS", OracleDbType.Decimal),
                                               new OracleParameter("pNUMMOP96", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP97", OracleDbType.Int32),
                                               new OracleParameter("pNUMMOP99", OracleDbType.Int32),
                                               new OracleParameter("pFECCTAANT", OracleDbType.Varchar2),
                                               new OracleParameter("pFECCTAREC", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMTOTSOLICREP", OracleDbType.Int32),
                                               new OracleParameter("pFECRECREP", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMTOTCTASCOB", OracleDbType.Int32),
                                               new OracleParameter("pFECCTARECCOB", OracleDbType.Varchar2),
                                               new OracleParameter("pNUMTOTSOLICCOB", OracleDbType.Int32),
                                               new OracleParameter("pFECSOLICCOB", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = instCred;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = fecRegBuro;
        OracleParameters[4].Value = numMOP07;
        OracleParameters[5].Value = numMOP06;
        OracleParameters[6].Value = numMOP05;
        OracleParameters[7].Value = numMOP04;
        OracleParameters[8].Value = numMOP03;
        OracleParameters[9].Value = numMOP02;
        OracleParameters[10].Value = numMOP01;
        OracleParameters[11].Value = numMOP00;
        OracleParameters[12].Value = numMOPUR;
        OracleParameters[13].Value = numCtas;
        OracleParameters[14].Value = numCtasFijos;
        OracleParameters[15].Value = numCtasRev;
        OracleParameters[16].Value = numCtasCer;
        OracleParameters[17].Value = numCtasNeg;
        OracleParameters[18].Value = numCtasMOP;
        OracleParameters[19].Value = numCtasDisp;
        OracleParameters[20].Value = numSolic;
        OracleParameters[21].Value = indNvaDir;
        OracleParameters[22].Value = mensaje;
        OracleParameters[23].Value = indExistDec;
        OracleParameters[24].Value = cveMoneda;
        OracleParameters[25].Value = totCredMaxRev;
        OracleParameters[26].Value = totLimCredRev;
        OracleParameters[27].Value = totSdoActRev;
        OracleParameters[28].Value = totSdoVencRev;
        OracleParameters[29].Value = totPagosRev;
        OracleParameters[30].Value = porcLimCredRev;
        OracleParameters[31].Value = totCredMaxFijos;
        OracleParameters[32].Value = totSdoActFijos;
        OracleParameters[33].Value = totSdoVencFijos;
        OracleParameters[34].Value = impTotPagFijos;
        OracleParameters[35].Value = numMOP96;
        OracleParameters[36].Value = numMOP97;
        OracleParameters[37].Value = numMOP99;
        OracleParameters[38].Value = fecCtaAnt;
        OracleParameters[39].Value = fecCtaRec;
        OracleParameters[40].Value = numTotSolicRep;
        OracleParameters[41].Value = fecRecRep;
        OracleParameters[42].Value = numTotCtasCob;
        OracleParameters[43].Value = fecCtaRecCob;
        OracleParameters[44].Value = numTotSolicCob;
        OracleParameters[45].Value = fecSolicCob;
        OracleParameters[46].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAnalisisCobranza(string empresa, DateTime fecha, int tipoCart, string usuario,
                                                    string coord, string asesor, string supervisor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),                                        
                                               new OracleParameter("vSUPERVISOR", OracleDbType.Varchar2),
                                               new OracleParameter("vTIPOCART", OracleDbType.Varchar2) };

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = coord;
        OracleParameters[2].Value = asesor;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Value = supervisor;
        OracleParameters[6].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAsignaFondeo(string empresa, string orgFond, string lineaCred, string disp,
                                                int tipo, string info, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmDISP", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCADENA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = disp;
        OracleParameters[4].Value = tipo;
        OracleParameters[5].Value = info;
        OracleParameters[6].Value = usuario;
        OracleParameters[7].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsAsignaFondeoArchivo(string empresa, string[] orgFond, string[] lineaCred, string[] disp,
                                                       string[] fecSdo, string[] grupo, string[] ciclo, string[] acred, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGDISP", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_FECSDO", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmT_CDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[1].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[2].CollectionType = OracleCollectionType.PLSQLAssociativeArray; 
        OracleParameters[3].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[4].CollectionType = OracleCollectionType.PLSQLAssociativeArray; 
        OracleParameters[5].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[6].CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        OracleParameters[7].CollectionType = OracleCollectionType.PLSQLAssociativeArray;

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = disp;
        OracleParameters[4].Value = fecSdo;
        OracleParameters[5].Value = grupo;
        OracleParameters[6].Value = ciclo;
        OracleParameters[7].Value = acred;
        OracleParameters[8].Value = usuario;
        OracleParameters[9].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsBajaAcred(string empresa, DateTime fecha, string causa, string acred, string grupo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCAUSA", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pRES", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = causa;
        OracleParameters[3].Value = acred;
        OracleParameters[4].Value = grupo;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsBandas(string empresa, DateTime fecha, int tipoCart, string usuario, string region,
                                           string coord, string asesor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAPAGOS", OracleDbType.Date),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2), 
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vTIPOCAR", OracleDbType.Int32)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = region;
        OracleParameters[3].Value = coord;
        OracleParameters[4].Value = asesor;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCierreAcred(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmCDGEM", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCierreAsignaFondeo(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCifrasControl(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsCirculoCredito(string empresa, string fecIni, string fecFin, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECFIN", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecIni;
        OracleParameters[2].Value = fecFin;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsConciliacionGL(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsConciliacionPagos(string empresa, DateTime fecha, string coord, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2)};


        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = coord;
        OracleParameters[3].Value = usuario;

        return OracleParameters;
    }

    public OracleParameter[] ParamsChqImp(string empresa, string fechaIni, string fechaFin, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHAINI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHAFIN", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fechaIni;
        OracleParameters[2].Value = fechaFin;
        OracleParameters[3].Value = usuario;
        
        return OracleParameters;
    }

    public OracleParameter[] ParamsCodigoAcred(string empresa)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Direction = ParameterDirection.Output;
        
        return OracleParameters;
    }

    public OracleParameter[] ParamsControlSecuencia(string empresa, string cuenta, string usuario, string fecha, string tipo, string info)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("pTIPO", OracleDbType.Varchar2),
                                               new OracleParameter("pINFO", OracleDbType.Varchar2),
                                               new OracleParameter("pSEC", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cuenta;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Value = fecha;
        OracleParameters[4].Value = tipo;
        OracleParameters[5].Value = info;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsDevGarantia(string empresa, string devolucion, string grupo, string clns, string refer, 
                                               int secPago, string fecha, decimal monto, string cuenta, string cheque, 
                                               string codAcred, string acred, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOMOV", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmREFER", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmSECPAGO", OracleDbType.Int32),
                                               new OracleParameter("prmMONTO", OracleDbType.Decimal),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmNOMCL", OracleDbType.Varchar2),
                                               new OracleParameter("prmCHEQUE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("vMENSAJE", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = devolucion;
        OracleParameters[2].Value = grupo;
        OracleParameters[3].Value = refer;
        OracleParameters[4].Value = clns;
        OracleParameters[5].Value = secPago;
        OracleParameters[6].Value = monto;
        OracleParameters[7].Value = cuenta;
        OracleParameters[8].Value = fecha;
        OracleParameters[9].Value = codAcred;
        OracleParameters[10].Value = acred;
        OracleParameters[11].Value = cheque;
        OracleParameters[12].Value = usuario;    
        OracleParameters[13].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimAcred(string empresa, DateTime fecha, string acred, string grupo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("pCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("pFECHA", OracleDbType.Date),
                                               new OracleParameter("pCDGCL", OracleDbType.Varchar2),
                                               new OracleParameter("pCDGNS", OracleDbType.Varchar2),
                                               new OracleParameter("pRES", OracleDbType.Varchar2, 200)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = acred;
        OracleParameters[3].Value = grupo;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimGrupo(string empresa, string grupo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmGRUPO", OracleDbType.Varchar2),
                                               new OracleParameter("prmRES", OracleDbType.Varchar2, 500)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimProdCred(string empresa, string tipoProd, string prodCred)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPCR", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 500)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipoProd;
        OracleParameters[2].Value = prodCred;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsElimSolic(string empresa, string grupo, string ciclo, string clns, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSER", OracleDbType.Varchar2), 
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 500)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Value = ciclo;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsImpDocumento(string empresa, string cdgclns, string ciclo, string clns, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 500)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;
        OracleParameters[4].Value = usuario;
        OracleParameters[5].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsGraficas(string empresa, int tipo, string asesor, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32), 
                                               new OracleParameter("prmASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 500)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = tipo;
        OracleParameters[2].Value = asesor;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsImpDocumento(string empresa, string cdgclns, string ciclo, string clns, string tipoProd, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGTPC", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 500)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;
        OracleParameters[4].Value = tipoProd;
        OracleParameters[5].Value = usuario;
        OracleParameters[6].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsInfoGrupo(string empresa, string grupo, string ciclo, string clns)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2), 
                                               new OracleParameter("prmCICLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = ciclo;
        OracleParameters[3].Value = clns;

        return OracleParameters;
    }

    public OracleParameter[] ParamsInfoFondeo(string empresa, int tipo, string orgFond, string lineaCred, string disp,
                                              decimal importe, decimal montoMax, string fecIni, string fecFin, string sexo,
                                              string region, string coord, string entFed, string munic, string localidad, 
                                              string usuario, string fecSaldo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGORF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLC", OracleDbType.Varchar2),
                                               new OracleParameter("prmDISP", OracleDbType.Varchar2),
                                               new OracleParameter("prmIMPORTE", OracleDbType.Decimal),
                                               new OracleParameter("prmMONTOMAX", OracleDbType.Decimal),
                                               new OracleParameter("prmFECHAINI", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHAFIN", OracleDbType.Varchar2),
                                               new OracleParameter("prmSEXO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGRG", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGEF", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGMU", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGLO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Int32),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECSDO", OracleDbType.Varchar2), 
                                               new OracleParameter("vMensaje", OracleDbType.Varchar2, 5000)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = orgFond;
        OracleParameters[2].Value = lineaCred;
        OracleParameters[3].Value = disp;
        OracleParameters[4].Value = importe;
        OracleParameters[5].Value = montoMax;
        OracleParameters[6].Value = fecIni;
        OracleParameters[7].Value = fecFin;
        OracleParameters[8].Value = sexo;
        OracleParameters[9].Value = region;
        OracleParameters[10].Value = coord;
        OracleParameters[11].Value = entFed;
        OracleParameters[12].Value = munic;
        OracleParameters[13].Value = localidad;
        OracleParameters[14].Value = tipo;
        OracleParameters[15].Value = usuario;
        OracleParameters[16].Value = fecSaldo;
        OracleParameters[17].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsMora(string empresa, DateTime fecha, int nivel, int cartVig, int cartVenc, int cartRest, string usuario,
                                            string region, string sucursal, string asesor, string tipoProd, string nivelMora)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vNIVEL", OracleDbType.Int32),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("vCARTVIG", OracleDbType.Int32),
                                               new OracleParameter("vCARTVENC", OracleDbType.Int32),
                                               new OracleParameter("vCARTREST", OracleDbType.Int32),
                                               new OracleParameter("vTIPOPROD", OracleDbType.Varchar2), 
                                               new OracleParameter("vNIVMORA", OracleDbType.Varchar2) };

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = nivel;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = sucursal;
        OracleParameters[6].Value = asesor;
        OracleParameters[7].Value = cartVig;
        OracleParameters[8].Value = cartVenc;
        OracleParameters[9].Value = cartRest;
        OracleParameters[10].Value = tipoProd;
        OracleParameters[11].Value = nivelMora;

        return OracleParameters;
    }

    public OracleParameter[] ParamsNvoCiclo(string empresa, string cdgclns, string clns)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCICLO", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cdgclns;
        OracleParameters[2].Value = clns;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsPagos(string empresa, string grupo, string tipoGrupo, string cuenta, DateTime fecha, decimal monto, string usuario, string sucursal, string tipo)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmFDEPOSITO", OracleDbType.Date),
                                               new OracleParameter("prmCANTIDAD", OracleDbType.Decimal),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCO", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPO", OracleDbType.Varchar2) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Value = tipoGrupo;
        OracleParameters[3].Value = cuenta;
        OracleParameters[4].Value = fecha;
        OracleParameters[5].Value = monto;
        OracleParameters[6].Value = usuario;
        OracleParameters[7].Value = sucursal;
        OracleParameters[8].Value = tipo;

        return OracleParameters;
    }

    public OracleParameter[] ParamsPagosNoRecibidosDia(string empresa, DateTime fecha, int tipoCart, string usuario, string region,
                                                       string coord, string asesor)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("vCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("dFECHAHASTA", OracleDbType.Date),
                                               new OracleParameter("vUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("vREGION", OracleDbType.Varchar2),
                                               new OracleParameter("vSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("vASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("vTIPOCAR", OracleDbType.Int32) };
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Value = region;
        OracleParameters[4].Value = coord;
        OracleParameters[5].Value = asesor;
        OracleParameters[6].Value = tipoCart;

        return OracleParameters;
    }

    public OracleParameter[] ParamsPrestamos(string empresa, string fecIniDesde, string fecIniHasta, string usuario, string region,
                                             string coord, string asesor, string fecPagos, int tipoCart, int sitSaldo, int sitLiq,
                                             int sitCart, int sitTes, int sitDev, int ciclos, string fecFinDesde, string fecFinHasta)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIHASTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREGION", OracleDbType.Varchar2),
                                               new OracleParameter("prmSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECPAGOS", OracleDbType.Varchar2),
                                               new OracleParameter("prmTIPOCAR", OracleDbType.Int32),
                                               new OracleParameter("prmSITSALDO", OracleDbType.Int32),
                                               new OracleParameter("prmSITLIQ", OracleDbType.Int32),
                                               new OracleParameter("prmSITCART", OracleDbType.Int32),
                                               new OracleParameter("prmSITTES", OracleDbType.Int32),
                                               new OracleParameter("prmSITDEV", OracleDbType.Int32),
                                               new OracleParameter("prmCICLOS", OracleDbType.Int32),
                                               new OracleParameter("prmFECFINDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECFINHASTA", OracleDbType.Varchar2)};
        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecIniDesde;
        OracleParameters[2].Value = fecIniHasta;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = coord;
        OracleParameters[6].Value = asesor;
        OracleParameters[7].Value = fecPagos;
        OracleParameters[8].Value = tipoCart;
        OracleParameters[9].Value = sitSaldo;
        OracleParameters[10].Value = sitLiq;
        OracleParameters[11].Value = sitCart;
        OracleParameters[12].Value = sitTes;
        OracleParameters[13].Value = sitDev;
        OracleParameters[14].Value = ciclos;
        OracleParameters[15].Value = fecFinDesde;
        OracleParameters[16].Value = fecFinHasta;

        return OracleParameters;
    }

    public OracleParameter[] ParamsRespChequeras(string empresa, string cuenta, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGCB", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                               new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                               new OracleParameter("prmMENSAJE", OracleDbType.Varchar2, 200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = cuenta;
        OracleParameters[2].Value = fecha;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSaldosCierre(string empresa, string fecha, string usuario)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmFECHA", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGPE", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecha;
        OracleParameters[2].Value = usuario;
        OracleParameters[3].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSituacionGrupo(string empresa, string grupo)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmGRUPO", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSituacionSolic(string empresa, string grupo/*, string clns*/)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmGRUPO", OracleDbType.Varchar2),
                                                 //new OracleParameter("prmCLNS", OracleDbType.Varchar2),
                                                 new OracleParameter("prmMensaje", OracleDbType.Varchar2,200)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = grupo;
        //OracleParameters[2].Value = clns;
        OracleParameters[2].Direction = ParameterDirection.Output;

        return OracleParameters;
    }

    public OracleParameter[] ParamsSolicitudes(string empresa, string fecIniDesde, string fecIniHasta, string usuario, string region,
                                               string coord, string asesor, int sitSolic, int sitCart, int sitRech)
    {
        OracleParameter[] OracleParameters = { new OracleParameter("prmCDGEM", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIDESDE", OracleDbType.Varchar2),
                                               new OracleParameter("prmFECINIHASTA", OracleDbType.Varchar2),
                                               new OracleParameter("prmUSUARIO", OracleDbType.Varchar2),
                                               new OracleParameter("prmREGION", OracleDbType.Varchar2),
                                               new OracleParameter("prmSUCURSAL", OracleDbType.Varchar2),
                                               new OracleParameter("prmASESOR", OracleDbType.Varchar2),
                                               new OracleParameter("prmSITSOLIC", OracleDbType.Int32),
                                               new OracleParameter("prmSITCART", OracleDbType.Int32),
                                               new OracleParameter("prmSITRECH", OracleDbType.Int32)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = fecIniDesde;
        OracleParameters[2].Value = fecIniHasta;
        OracleParameters[3].Value = usuario;
        OracleParameters[4].Value = region;
        OracleParameters[5].Value = coord;
        OracleParameters[6].Value = asesor;
        OracleParameters[7].Value = sitSolic;
        OracleParameters[8].Value = sitCart;
        OracleParameters[9].Value = sitRech;
      
        return OracleParameters;
    }

    public OracleParameter[] ParamsTasaReal(string empresa, string mes, string anio, string usuario)
    {
        OracleParameter[] OracleParameters = {   new OracleParameter("prmEMPRESA", OracleDbType.Varchar2),   
                                                 new OracleParameter("prmMES", OracleDbType.Varchar2),
                                                 new OracleParameter("prmANIO", OracleDbType.Varchar2),
                                                 new OracleParameter("prmCDGPE", OracleDbType.Varchar2)};

        OracleParameters[0].Value = empresa;
        OracleParameters[1].Value = mes;
        OracleParameters[2].Value = anio;
        OracleParameters[3].Value = usuario;

        return OracleParameters;
    }

    #endregion

}
