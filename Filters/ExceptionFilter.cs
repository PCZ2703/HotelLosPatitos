using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace HotelLosPatitos.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<ExceptionFilter> _logger;
        private readonly ITempDataDictionaryFactory _tempDataDictionaryFactory;

        public ExceptionFilter(ILogger<ExceptionFilter> logger, ITempDataDictionaryFactory tempDataDictionaryFactory)
        {
            _logger = logger;
            _tempDataDictionaryFactory = tempDataDictionaryFactory;
        }

        public void OnException(ExceptionContext context)
        {
            var controlador = context.RouteData.Values["controller"];
            var accion = context.RouteData.Values["action"];

            _logger.LogError(context.Exception, "Error no controlado en {Controlador}.{Accion}", controlador, accion);

            var tempData = _tempDataDictionaryFactory.GetTempData(context.HttpContext);
            tempData["ErrorMessage"] = "Ocurrió un error inesperado. Por favor intente nuevamente.";

            context.Result = new RedirectToActionResult("Index", "Home", null);
            context.ExceptionHandled = true;
        }
    }
}
