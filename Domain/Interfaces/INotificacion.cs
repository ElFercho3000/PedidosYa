using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface INotificacion
    {
        Task Crear(Notificacion notificacion);
        Task Enviar(Notificacion notificacion);
    }
}

