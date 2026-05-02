using BAZA.Data;
using BAZA.Models;
using BAZA.Services;
using BAZA.WebApi.Services;
using Microsoft.EntityFrameworkCore;

// 1. Создаём конструктор приложения. Он читает appsettings.json, настраивает логирование, хост и DI-контейнер.
var builder = WebApplication.CreateBuilder(args);

// ========================================================================
// РЕГИСТРАЦИЯ СЕРВИСОВ В КОНТЕЙНЕРЕ (Dependency Injection)
// ========================================================================

// Критерий 1.c + 5: Регистрируем DbContext.
// AddDbContext автоматически выбирает время жизни Scoped (один экземпляр на HTTP-запрос).
// builder.Configuration.GetConnectionString("DefaultConnection") читает строку из appsettings.json.
builder.Services.AddDbContext<BAZADbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Критерий 3.a + 3.b: Регистрируем наш сервис.
// Scoped означает: создаётся новый экземпляр DataService для каждого входящего запроса.
builder.Services.AddScoped<IDataService, DataService>();

// ========================================================================
// СБОРКА ПРИЛОЖЕНИЯ
// ========================================================================
var app = builder.Build();

// ========================================================================
// ИНИЦИАЛИЗАЦИЯ БД ПРИ ЗАПУСКЕ (Критерий 1.d)
// ========================================================================
using (var scope = app.Services.CreateScope())
{
    // Получаем контекст из DI-контейнера вручную, так как мы находимся вне запроса
    var db = scope.ServiceProvider.GetRequiredService<BAZADbContext>();

    // Создаёт таблицы SQLite, если их нет. Не использует миграции, но идеально для SQLite.
    db.Database.EnsureCreated();

    // Проверяем, пустая ли БД
    if (!db.Threats.Any())
    {
        Console.WriteLine("[Инициализация БД: добавляем тестовые инциденты...]");

        // Создаём типы угроз
        var threat1 = new Threat { Name = "Фишинг", Description = "Поддельные письма", Severity = 4 };
        var threat2 = new Threat { Name = "DDoS", Description = "Перегрузка сервера", Severity = 5 };
        var threat3 = new Threat { Name = "Вредоносное ПО", Description = "Трояны/Шифровальщики", Severity = 5 };

        db.Threats.AddRange(threat1, threat2, threat3);
        db.SaveChanges(); // Фиксируем, чтобы сгенерировались ID (1, 2, 3)

        // Создаём инциденты (атаки), привязывая их к угрозам через ThreatId
        db.Attacks.AddRange(
            new Attack { TargetSystem = "Почтовый сервер", IpAddress = "10.0.0.15", ThreatId = threat1.Id, IsSuccess = false },
            new Attack { TargetSystem = "Веб-портал", IpAddress = "10.0.0.22", ThreatId = threat2.Id, IsSuccess = false },
            new Attack { TargetSystem = "Файловое хранилище", IpAddress = "10.0.0.41", ThreatId = threat3.Id, IsSuccess = true }
        );
        db.SaveChanges();
        Console.WriteLine("[База данных готова!]");
    }
}
// ========================================================================
// ENDPOINTS (Маршруты API)
// ========================================================================

// Критерий 4.a + 4.b: GET /api/data
// Параметры метода (BAZADbContext db, IDataService dataService) автоматически внедряются контейнером DI.
app.MapGet("/api/data", async (BAZADbContext db, IDataService dataService) =>
{
    // 4.b.i: Получаем данные из БД
    // .Include(a => a.Threat) обязателен! Без него EF загрузит только Attack, а поле Threat будет null.
    var incidents = await db.Attacks
        .Include(a => a.Threat)
        .OrderByDescending(a => a.AttackDate)
        .ToListAsync();

    // 4.b.ii: Передаём сырые данные в сервис для обработки
    var formattedResponse = dataService.FormatIncidents(incidents);

    // 4.b.iii: Результаты.Ok() автоматически сериализует объект в JSON и устанавливает статус 200 OK
    return Results.Ok(formattedResponse);
});

// Бонусный endpoint (+0.5 балла): GET /api/config
// IConfiguration инжектится автоматически. Читаем настройки через индексатор ["Секция:Ключ"]
app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        AppName = config["AppSettings:AppName"],
        Version = config["AppSettings:Version"],
        MaxRecords = int.Parse(config["AppSettings:MaxIncidents"] ?? "0")
    });
});

app.MapGet("/api/attack", async (BAZADbContext db, IDataService dataService) =>
{
    var incidents = await db.Attacks
        .Include(a => a.Threat)
        .OrderByDescending(a => a.AttackDate)
        .ToListAsync();

    var formattedResponse = dataService.GetThreatName(incidents);

    return Results.Ok(formattedResponse);
});

// Запуск веб-сервера на порте по умолчанию (обычно 5197 или 5000)
Console.WriteLine("Сервис запущен. Откройте: http://localhost:<порт>/api/data");
app.Run();