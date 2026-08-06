using HotelLosPatitos.Data;
using HotelLosPatitos.Models;
using HotelLosPatitos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelLosPatitos.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class HabitacionesController : Controller
    {
        private readonly HotelLosPatitosContext _context;

        public HabitacionesController(HotelLosPatitosContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var habitaciones = await _context.Habitaciones
                .OrderBy(h => h.CodigoDeHabitacion)
                .ToListAsync();

            var lista = habitaciones.Select(h => new HabitacionListItemViewModel
            {
                Habitacion = h,
                TipoDeHabitacionTexto = TipoDeHabitacionTexto(h.TipoDeHabitacion),
                EstadoTexto = (h.Estado ?? false) ? "Activo" : "Inactivo"
            }).ToList();

            return View(lista);
        }

        public IActionResult Create()
        {
            return View(new Habitacion());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Habitacion habitacion)
        {
            if (!ModelState.IsValid)
            {
                return View(habitacion);
            }

            habitacion.FechaDeRegistro = DateTime.Now;
            habitacion.FechaDeModificacion = null;

            _context.Add(habitacion);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Habitación registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var habitacion = await _context.Habitaciones.FindAsync(id);
            if (habitacion is null)
            {
                return NotFound();
            }

            return View(habitacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Habitacion habitacion)
        {
            if (id != habitacion.Id)
            {
                return NotFound();
            }

            var habitacionDb = await _context.Habitaciones.FindAsync(id);
            if (habitacionDb is null)
            {
                return NotFound();
            }

            
            ModelState.Remove(nameof(Habitacion.CodigoDeHabitacion));
            ModelState.Remove(nameof(Habitacion.NombreDeHabitacion));
            ModelState.Remove(nameof(Habitacion.Ubicacion));
            ModelState.Remove(nameof(Habitacion.CantidadDeBanos));
            ModelState.Remove(nameof(Habitacion.FechaDeRegistro));

            if (habitacion.CantidadDeHuespedesPermitidos <= 0)
            {
                ModelState.AddModelError(nameof(Habitacion.CantidadDeHuespedesPermitidos), "Debe ser mayor a 0.");
            }

            if (habitacion.CostoDeLimpieza <= 0)
            {
                ModelState.AddModelError(nameof(Habitacion.CostoDeLimpieza), "Debe ser mayor a 0.");
            }

            if (habitacion.CostoDeReserva <= 0)
            {
                ModelState.AddModelError(nameof(Habitacion.CostoDeReserva), "Debe ser mayor a 0.");
            }

            if (!ModelState.IsValid)
            {
                habitacion.CodigoDeHabitacion = habitacionDb.CodigoDeHabitacion;
                habitacion.NombreDeHabitacion = habitacionDb.NombreDeHabitacion;
                habitacion.Ubicacion = habitacionDb.Ubicacion;
                habitacion.CantidadDeBanos = habitacionDb.CantidadDeBanos;
                habitacion.FechaDeRegistro = habitacionDb.FechaDeRegistro;
                return View(habitacion);
            }

            habitacionDb.CantidadDeHuespedesPermitidos = habitacion.CantidadDeHuespedesPermitidos;
            habitacionDb.CantidadDeCamas = habitacion.CantidadDeCamas;
            habitacionDb.EncargadoDeLimpieza = habitacion.EncargadoDeLimpieza;
            habitacionDb.TipoDeHabitacion = habitacion.TipoDeHabitacion;
            habitacionDb.CostoDeLimpieza = habitacion.CostoDeLimpieza;
            habitacionDb.CostoDeReserva = habitacion.CostoDeReserva;
            habitacionDb.Estado = habitacion.Estado;
            habitacionDb.FechaDeModificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Habitación actualizada correctamente.";
            return RedirectToAction(nameof(Index));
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