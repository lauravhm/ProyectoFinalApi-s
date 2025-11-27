using System;
using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models
{
    public class AuditBase
    {
        [Key] //Id como clave primaria
        public virtual int Id { get; set; }

        // Se asigna automáticamente cuando se crea un registro
        public virtual DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Fecha de modificación opcional (puede ser null)
        public virtual DateTime? ModifiedDate { get; set; }
    }
}

