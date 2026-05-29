using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using WebServiceBanca.Logs;
using WebServiceBanca.Services;

namespace WebServiceBanca
{
    /// <summary>
    /// Descripción breve de WsBanca
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class WsBanca : System.Web.Services.WebService
    {

        private LogService service = new LogService();

        [WebMethod]
        public List<LogEntry> ObtenerLogs()
        {
            return service.GetLogs();
        }

        [WebMethod]
        public string CrearLog(string usuario, string accion, string detalle)
        {
            return service.CreateLog(usuario, accion, detalle);
        }


    }
}
