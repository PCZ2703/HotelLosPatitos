using HotelLosPatitos.Data;
using HotelLosPatitos.Models;
using HotelLosPatitos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelLosPatitos.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class ReservasAdministrativasController : Controller
    {
        private readonly HotelLosPatitosContext _context;

        public ReservasAdministrativasController(HotelLosPatitosContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? idHabitacion)
        {
            var query = _context.Reservaciones.AsQueryable();

            if (idHabitacion.HasValue)
            {
                query = query.Where(r => r.IdHabitacion == idHabitacion.Value);
            }

            var reservaciones = await query
                .OrderByDescending(r => r.FechaDeRegistro)
                .ToListAsync();

            var lista = reservaciones.Select(r => new ReservaHistoricoViewModel
            {
                NombreDeLaPersona = r.NombreDeLaPersona,
                Telefono = r.Telefono,
                Correo = r.Correo,
                Identificacion = r.Identificacion,
                MontoTotal = r.MontoTotal,
                FechaNacimiento = r.FechaNacimiento,
                FechaInicioReserva = r.FechaInicioReserva,
                FechaFinReserva = r.FechaFinReserva,
                FechaDeRegistro = r.FechaDeRegistro
            }).ToList();

            ViewBag.IdHabitacion = idHabitacion;

            return View(lista);
        }
    }
}