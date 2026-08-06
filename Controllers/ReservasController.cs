using HotelLosPatitos.Data;
using HotelLosPatitos.Models;
using HotelLosPatitos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelLosPatitos.Controllers
{
    [Authorize(Roles = Roles.Cliente)]
    public class ReservasController : Controller
    {
        private readonly HotelLosPatitosContext _context;

        public ReservasController(HotelLosPatitosContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var habitaciones = await _context.Habitaciones
                .Where(h => h.Estado == true)
                .OrderBy(h => h.CodigoDeHabitacion)
                .ToListAsync();

            var lista = habitaciones.Select(h => new HabitacionDisponibleViewModel
            {
                Id = h.Id,
                NombreDeHabitacion = h.NombreDeHabitacion,
                CantidadDeHuespedesPermitidos = h.CantidadDeHuespedesPermitidos,
                CantidadDeCamas = h.CantidadDeCamas,
                CantidadDeBanos = h.CantidadDeBanos,
                Ubicacion = h.Ubicacion,
                CostoDeReserva = h.CostoDeReserva,
                TipoDeHabitacionTexto = TipoDeHabitacionTexto(h.TipoDeHabitacion)
            }).ToList();

            return View(lista);
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(int idReservacion)
        {
            var detalle = await ObtenerDetalleReservaAsync(idReservacion);

            if (detalle is null)
            {
                TempData["ErrorMessage"] = "Estimado usuario, no se ha encontrado la reserva, favor realice una.";
                return RedirectToAction(nameof(Index));
            }

            return View(detalle);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarParcial(int idReservacion)
        {
            var detalle = await ObtenerDetalleReservaAsync(idReservacion);

            if (detalle is null)
            {
                return NotFound();
            }

            return PartialView("_DetalleReservaPartial", detalle);
        }

        private async Task<DetalleReservaViewModel?> ObtenerDetalleReservaAsync(int idReservacion)
        {
            var reservacion = await _context.Reservaciones
                .FirstOrDefaultAsync(r => r.Id == idReservacion);

            if (reservacion is null)
            {
                return null;
            }

            var habitacion = await _context.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == reservacion.IdHabitacion);

            return new DetalleReservaViewModel
            {
                Id = reservacion.Id,
                NombreDeLaPersona = reservacion.NombreDeLaPersona,
                Telefono = reservacion.Telefono,
                Correo = reservacion.Correo,
                Identificacion = reservacion.Identificacion,
                FechaNacimiento = reservacion.FechaNacimiento,
                Direccion = reservacion.Direccion,
                CodigoDeHabitacion = habitacion?.CodigoDeHabitacion ?? string.Empty,
                TipoDeHabitacionTexto = habitacion is null ? string.Empty : TipoDeHabitacionTexto(habitacion.TipoDeHabitacion),
                CantidadDeHuespedesPermitidos = habitacion?.CantidadDeHuespedesPermitidos ?? 0,
                MontoTotal = reservacion.MontoTotal,
                FechaInicioReserva = reservacion.FechaInicioReserva,
                FechaFinReserva = reservacion.FechaFinReserva,
                FechaDeRegistro = reservacion.FechaDeRegistro
            };
        }

        public async Task<IActionResult> Reservar(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);
            if (habitacion is null || habitacion.Estado != true)
            {
                return NotFound();
            }

            var modelo = new ReservaFormViewModel
            {
                IdHabitacion = habitacion.Id,
                CodigoDeHabitacion = habitacion.CodigoDeHabitacion,
                NombreDeHabitacion = habitacion.NombreDeHabitacion,
                CostoDeReserva = habitacion.CostoDeReserva,
                CostoDeLimpieza = habitacion.CostoDeLimpieza
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(ReservaFormViewModel modelo)
        {
            var habitacion = await _context.Habitaciones.FindAsync(modelo.IdHabitacion);
            if (habitacion is null || habitacion.Estado != true)
            {
                return NotFound();
            }

            if (modelo.FechaFinReserva <= modelo.FechaInicioReserva)
            {
                ModelState.AddModelError(nameof(modelo.FechaFinReserva), "La fecha de fin debe ser posterior a la fecha de inicio.");
            }

            if (!ModelState.IsValid)
            {
                modelo.CodigoDeHabitacion = habitacion.CodigoDeHabitacion;
                modelo.NombreDeHabitacion = habitacion.NombreDeHabitacion;
                modelo.CostoDeReserva = habitacion.CostoDeReserva;
                modelo.CostoDeLimpieza = habitacion.CostoDeLimpieza;
                return View(modelo);
            }

            var cantidadDiasReserva = (modelo.FechaFinReserva.Date - modelo.FechaInicioReserva.Date).Days;
            var montoTotal = (cantidadDiasReserva * habitacion.CostoDeReserva) + habitacion.CostoDeLimpieza;

            var reservacion = new Reservacion
            {
                NombreDeLaPersona = modelo.NombreDeLaPersona,
                Identificacion = modelo.Identificacion,
                Telefono = modelo.Telefono,
                Correo = modelo.Correo,
                FechaNacimiento = modelo.FechaNacimiento,
                Direccion = modelo.Direccion,
                MontoTotal = montoTotal,
                FechaInicioReserva = modelo.FechaInicioReserva,
                FechaFinReserva = modelo.FechaFinReserva,
                FechaDeRegistro = DateTime.Now,
                IdHabitacion = habitacion.Id
            };

            _context.Add(reservacion);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reservación registrada correctamente.";
            return RedirectToAction(nameof(Buscar), new { idReservacion = reservacion.Id });
        }

        private static string TipoDeHabitacionTexto(int tipo)
        {
            return tipo switch
            {
                1 => "Junior",
                2 => "Superior",
                3 => "Suite",
                _ => "Desconocido"
            };
        }
    }
}