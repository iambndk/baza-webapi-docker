using System.Collections.Generic;
using System.Linq;
using BAZA.Models;
using BAZA.Services;

namespace BAZA.WebApi.Services
{
    public class DataService : IDataService
    {
        public List<object> FormatIncidents(List<Attack> incidents) 
        {
            // LINQ-запрос: трансформируем данные из БД в удобный для клиента вид
            return incidents.Select(i => (object)new
            {
                i.Id,
                i.TargetSystem,
                i.IpAddress,
                i.AttackDate,
                // Вычисляемое поле: статус инцидента
                Status = i.IsSuccess ? "Проникновение успешно" : "Инцидент заблокирован",
                // Подтягиваем данные из связанной сущности Threat
                ThreatType = i.Threat?.Name ?? "Не классифицировано",
                Severity = i.Threat?.Severity ?? 0
            }).ToList();
        }
        public List<string> GetThreatName(List<Attack> attacks)
        {
            // Используем LINQ для выбора только одного поля (например, TargetSystem)
            return attacks.Select(a => a.Threat.Name).ToList();
        }
    }
}