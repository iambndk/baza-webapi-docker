using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BAZA.Models
{
    /// <summary>
    /// Сущность: Угроза безопасности
    /// </summary>
    public class Threat
    {
        // === Первичный ключ ===
        [Key]
        public int Id { get; set; }

        // === Data Annotations ===
        [Required]  // Обязательное поле
        [StringLength(100, MinimumLength = 5)]  // Длина от 5 до 100 символов
        [Column("ThreatName")]  // Имя колонки в БД
        public string Name { get; set; }

        [Required]  // Обязательное поле
        public string Description { get; set; }

        [Column("SeverityLevel")]  // Имя колонки в БД
        public int Severity { get; set; }  // Уровень серьезности (1-5)

        // Дата создания (автоматически)
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // === Навигационное свойство (связь 1:N) ===
        // Одна угроза может иметь много атак
        public virtual ICollection<Attack> Attacks { get; set; }
    }
}