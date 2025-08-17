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

/// <summary>
/// Descripción breve de ServiceTesoria
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class ServiceTesoreria : System.Web.Services.WebService {

    Parameters oP = new Parameters();
    Engine oE = new Engine();
    Funciones func = new Funciones();
    public string cdgEmpresa;

    public ServiceTesoreria () {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }
}

