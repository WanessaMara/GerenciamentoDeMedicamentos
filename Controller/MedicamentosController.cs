using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciamentoDeMedicamentos.Data;
using GerenciamentoDeMedicamentos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeMedicamentos.Controller
{
    [Route("api/[medicamentos]")]
    [ApiController]
    public class MedicamentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MedicamentosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Medicamento>>> GetMedicamentos()
        {
            return await _context.Medicamentos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Medicamento>> GetMedidcamentosPorId(int id)
        {
            var medicamento = await _context.Medicamentos.FindAsync(id);
            if (medicamento == null) return NotFound("Medicamento não encontrado.");
            return medicamento;
        }

        [HttpPost]
        public async Task<ActionResult<Medicamento>> PostAdicionarMedicamento(Medicamento medicamento)
        {
            _context.Medicamentos.Add(medicamento);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMedicamentos), new { id = medicamento.Id }, medicamento);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Medicamento>> PutEditarMedicamento(Medicamento medicamento, int id)
        {
            return Ok();
        }
    }
}