using Gimnasio.API.Application.Interfaces.Mappings;
using Gimnasio.API.Domain.Entities;
using Gimnasio.API.Infrastructure.Persistence.Models;
using Riok.Mapperly.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Infrastructure.Mappers
{
    /// <summary>
    /// Mapeo entre la entidad de dominio y el modelo de persistencia.
    /// RequiredMapping.None: los miembros sin correspondencia (Version rowversion,
    /// PasswordHash, navegaciones, campos de auditoría) se dejan intencionalmente sin mapear;
    /// los campos de negocio comparten nombre en ambos lados y se mapean automáticamente.
    /// </summary>
    //[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    //public partial class UsuarioMapper
    //{
    //    public partial Persistence.Models.Usuario ToPersistence(Domain.Entities.UsuarioEntity usuario);

    //    public partial Domain.Entities.UsuarioEntity ToDomain(Persistence.Models.Usuario model);
    //}
    //[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    //public partial class UsuarioMapper : IEntityMapper<UsuarioEntity, Usuario>
    //{
    //    public partial Usuario ToPersistence(UsuarioEntity usuario);

    //    public partial UsuarioEntity ToDomain(Usuario model);
    //}
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.None)]
    public partial class UsuarioMapper : IEntityMapper<UsuarioEntity, Usuario>
    {
        [MapperIgnoreTarget(nameof(Usuario.AccesoSocios))]
        [MapperIgnoreTarget(nameof(Usuario.ActividadProgramada))]
        [MapperIgnoreTarget(nameof(Usuario.AsistenciaActividads))]
        [MapperIgnoreTarget(nameof(Usuario.AsistenciaClases))]
        [MapperIgnoreTarget(nameof(Usuario.CompraProveedors))]
        [MapperIgnoreTarget(nameof(Usuario.ComunicadoLecturas))]
        [MapperIgnoreTarget(nameof(Usuario.Comunicados))]
        [MapperIgnoreTarget(nameof(Usuario.ContratacionServicios))]
        [MapperIgnoreTarget(nameof(Usuario.CorteCajaUsuarioNavigations))]
        [MapperIgnoreTarget(nameof(Usuario.CorteCajaUsuarios))]
        [MapperIgnoreTarget(nameof(Usuario.DocumentoUsuarioNavigations))]
        [MapperIgnoreTarget(nameof(Usuario.DocumentoUsuarios))]
        [MapperIgnoreTarget(nameof(Usuario.EvaluacionFisicas))]
        [MapperIgnoreTarget(nameof(Usuario.Gimnasio))]
        [MapperIgnoreTarget(nameof(Usuario.HistorialMembresia))]
        [MapperIgnoreTarget(nameof(Usuario.IncidenciaOperativas))]
        [MapperIgnoreTarget(nameof(Usuario.Instructor))]
        [MapperIgnoreTarget(nameof(Usuario.MovimientoCajas))]
        [MapperIgnoreTarget(nameof(Usuario.MovimientoInventarios))]
        [MapperIgnoreTarget(nameof(Usuario.NotificacionLecturas))]
        [MapperIgnoreTarget(nameof(Usuario.Notificacions))]
        [MapperIgnoreTarget(nameof(Usuario.Pagos))]
        [MapperIgnoreTarget(nameof(Usuario.ReservacionServicios))]
        [MapperIgnoreTarget(nameof(Usuario.Rutinas))]
        [MapperIgnoreTarget(nameof(Usuario.SaldoSocios))]
        [MapperIgnoreTarget(nameof(Usuario.TraspasoInventarios))]
        [MapperIgnoreTarget(nameof(Usuario.UsuarioRols))]
        [MapperIgnoreTarget(nameof(Usuario.UsuarioSucursals))]
        [MapperIgnoreTarget(nameof(Usuario.Venta))]
        public partial Usuario ToPersistence(UsuarioEntity usuario);

        public partial UsuarioEntity ToDomain(Usuario model);
    }
}
