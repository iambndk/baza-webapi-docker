using BAZA.Models;

namespace BAZA.Services
{
    public interface IDataService
    {
        // Интерфейс описывает контракт: метод, который форматирует список инцидентов
        List<object> FormatIncidents(List<Attack> incidents);
        
        List<string> GetThreatName(List<Attack> attacks);
    }
}