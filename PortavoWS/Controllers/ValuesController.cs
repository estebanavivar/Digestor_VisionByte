using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace PortavoWS.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ValuesController : ApiController
    {
        [HttpGet]
        [Route("valorDispositivo")]
        public HttpResponseMessage ValorDispositivo(decimal denominador)
        {
            decimal resp = decimal.Divide(20, denominador);
            byte myByte = 5;
            return Request.CreateResponse(HttpStatusCode.OK, myByte);
        }

        [HttpGet]
        public HttpResponseMessage GetStatus()
        {
            return Request.CreateResponse(HttpStatusCode.OK, true);
        }

        [HttpGet]
        [Route("init")]
        public HttpResponseMessage Init(ushort to, byte trial)
        {
            try
            {
                Portavo.Init(to, trial);
                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpGet]
        [Route("detectSensors")]
        public HttpResponseMessage DetectSensors()
        {
            try
            {
                var sensors = Portavo.DetectSensors();
                return Request.CreateResponse(HttpStatusCode.OK, sensors);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpGet]
        [Route("detectSensors1")]
        public HttpResponseMessage DetectSensors1()
        {
            try
            {
                var sensors = Portavo.DetectSensors1();
                return Request.CreateResponse(HttpStatusCode.OK, sensors);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpGet]
        [Route("getNumDevices")]
        public HttpResponseMessage GetNumDevices()
        {
            try
            {
                var numDevices = Portavo.GetNumDevices();
                return Request.CreateResponse(HttpStatusCode.OK, numDevices);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpGet]
        [Route("connect")]
        public HttpResponseMessage Connect(string serialNumber)
        {
            try
            {
                var flag = Portavo.Connect(serialNumber);
                return Request.CreateResponse(HttpStatusCode.OK, flag);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpGet]
        [Route("disconnect")]
        public HttpResponseMessage Disconnect(byte handledev)
        {
            try
            {
                var resp = Portavo.Disconnect(handledev);
                return Request.CreateResponse(HttpStatusCode.OK, resp);
            }
            catch (Exception error)
            {
                Trace.TraceError($"Error al desconectar dispositivo: {error.Message}");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, -1);
            }
        }

        [HttpGet]
        [Route("readSensorPH")]
        public HttpResponseMessage ReadSensorPH(byte handledev)
        {
            try
            {
                var resp = Portavo.ReadSensorPH(handledev);
                return Request.CreateResponse(HttpStatusCode.OK, resp);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }

        [HttpGet]
        [Route("readSensorTemperature")]
        public HttpResponseMessage ReadSensorTemperature(byte handledev)
        {
            try
            {
                var resp = Portavo.ReadSensorTemperature(handledev);
                return Request.CreateResponse(HttpStatusCode.OK, resp);
            }
            catch (Exception error)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, error);
            }
        }
    }
}
