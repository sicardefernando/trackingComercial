using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.IO;
using TrackingComercial.Models;

namespace TrackingComercial.Controllers
{
    public class FacturaController : Controller
    {
        public ActionResult UploadExcel()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GuardarFacturas()
        {
            string path = Server.MapPath("~/App_Data/facturas.json");

            try
            {
                Request.InputStream.Position = 0;

                using (var reader = new StreamReader(Request.InputStream))
                {
                    var body = reader.ReadToEnd();

                    var facturas = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FacturaDTO>>(body);

                    if (facturas == null || facturas.Count == 0)
                        return new HttpStatusCodeResult(400, "No se recibieron datos o el JSON está mal formado.");

                    var json = Newtonsoft.Json.JsonConvert.SerializeObject(facturas, Newtonsoft.Json.Formatting.Indented);
                    System.IO.File.WriteAllText(path, json);

                    return Content($"Archivo JSON guardado correctamente en {path}. Total: {facturas.Count} registros.");
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error al guardar el JSON: " + ex.Message);
            }
        }
    }
}
