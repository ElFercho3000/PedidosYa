using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
        private readonly IPago _pago;
        private readonly IMapper _mapper;

        public PagoController(IPago pago, IMapper mapper)
        {
            _pago = pago;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create(PagoDTOs dto)
        {
            var entity = _mapper.Map<Pago>(dto);
            await _pago.Crear(entity);
            return Ok(dto);
        }
    }
}
