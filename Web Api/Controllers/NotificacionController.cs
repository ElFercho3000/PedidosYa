using Aplication.DTos;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionController : ControllerBase
    {
        private readonly INotificacion _noti;
        private readonly IMapper _mapper;

        public NotificacionController(INotificacion noti, IMapper mapper)
        {
            _noti = noti;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create(NotificacionDTOs dto)
        {
            var entity = _mapper.Map<Notificacion>(dto);
            await _noti.Crear(entity);
            return Ok(dto);
        }
    }
}
