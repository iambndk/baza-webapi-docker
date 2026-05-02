using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BAZA.Models
{
    /// <summary>
    /// Сущность: Хакерская атака
    /// </summary>
    public class Attack
    {
        // === Первичный ключ ===
        [Key]
        public int Id { get; set; }

        // === Data Annotations ===
        [Required]  // Обязательное поле
        [Column("TargetSystemName")]  // Имя колонки в БД
        public string TargetSystem { get; set; }

        [Required]  // Обязательное поле
        [StringLength(15)]  // Максимум 15 символов (для IP)
        public string IpAddress { get; set; }

        // Дата атаки (автоматически)
        public DateTime AttackDate { get; set; } = DateTime.Now;

        // Успешна ли атака?
        public bool IsSuccess { get; set; }

        // === Внешний ключ ===
        public int ThreatId { get; set; }  // ID угрозы

        [ForeignKey("ThreatId")]  // Связь с таблицей Threats
        public virtual Threat Threat { get; set; }
    }
}