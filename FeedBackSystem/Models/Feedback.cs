using System;
using System.ComponentModel.DataAnnotations;

namespace FeedbackSystem.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        // ---- Campos NUEVOS que pediste ----
        [Required, StringLength(120)]
        public string Solicitante { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Area { get; set; } = string.Empty;

        // Sistema | Soporte
        [Required, StringLength(30)]
        public string TipoPrincipal { get; set; } = string.Empty;

        // Error/Bug/Sugerencia o Equipo/Problema/Duda
        [Required, StringLength(30)]
        public string TipoSecundario { get; set; } = string.Empty;

        // Bajo | Medio | Alto | Urgente
        public string? NivelUrgencia { get; set; }

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaSolicitud { get; set; } = DateTime.Now;
        public DateTime? FechaCompletado { get; set; }
        public bool Completado { get; set; } = false;

        // ---- Campos de COMPATIBILIDAD que usa tu admin.cshtml ----
        // (si no los necesitas después, podemos quitarlos y ajustar la vista)
        [StringLength(30)]
        public string? Tipo { get; set; }             // antes mostrabas “Tipo” en la tabla

        [StringLength(100)]
        public string? Pantalla { get; set; }         // pantalla/vista donde ocurrió

        [StringLength(100)]
        public string? Usuario { get; set; }          // quien reporta

        public DateTime Fecha { get; set; } = DateTime.Now;   // tu vista lo usa para la columna Fecha

        [StringLength(260)]
        public string? EvidenciaPath { get; set; }    // link para “Ver” evidencia

        public bool Revisado { get; set; } = false;   // “Nuevo / Revisado”
    }
}
