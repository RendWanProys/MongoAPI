using MongoAPI.Models;
using MongoAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDB"));
builder.Services.AddSingleton<MongoDBService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

var dbService = app.Services.GetRequiredService<MongoDBService>();

// Проверяем, пустая ли база (чтобы не дублировать данные при перезапусках)
var checkData = await dbService.GetPassengersByFlightAsync("SU-101");
if (checkData == null || checkData.Count == 0)
{
    var baggages = new List<Baggage>
    {
        new Baggage { FlightNumber = "SU-101", AllowedWeight = 20, PricePerKg = 500 },
        new Baggage { FlightNumber = "SU-102", AllowedWeight = 23, PricePerKg = 600 },
        new Baggage { FlightNumber = "SU-103", AllowedWeight = 15, PricePerKg = 400 },
        new Baggage { FlightNumber = "SU-104", AllowedWeight = 30, PricePerKg = 700 },
        new Baggage { FlightNumber = "SU-105", AllowedWeight = 25, PricePerKg = 550 },
        new Baggage { FlightNumber = "SU-106", AllowedWeight = 20, PricePerKg = 500 },
        new Baggage { FlightNumber = "SU-107", AllowedWeight = 10, PricePerKg = 300 }
    };
    foreach (var b in baggages)
        await dbService.CreateBaggageAsync(b);

    var registrations = new List<Registration>
    {
        new Registration { PassengerName = "Габитов Р. Т.", FlightNumber = "SU-101", PricePerKg = 500, TotalWeight = 25.5, TotalPayment = 12750 },
        new Registration { PassengerName = "Ярмолюк И. И.", FlightNumber = "SU-101", PricePerKg = 500, TotalWeight = 15.0, TotalPayment = 7500 },
        new Registration { PassengerName = "Петров П. П.", FlightNumber = "SU-102", PricePerKg = 600, TotalWeight = 22.0, TotalPayment = 13200 },
        new Registration { PassengerName = "Майоров С. С.", FlightNumber = "SU-102", PricePerKg = 600, TotalWeight = 10.5, TotalPayment = 6300 },
        new Registration { PassengerName = "Шальковская А. А.", FlightNumber = "SU-103", PricePerKg = 400, TotalWeight = 18.0, TotalPayment = 7200 },
        new Registration { PassengerName = "Карпов В. В.", FlightNumber = "SU-104", PricePerKg = 700, TotalWeight = 30.0, TotalPayment = 21000 },
        new Registration { PassengerName = "Хроменов Е. Е.", FlightNumber = "SU-105", PricePerKg = 550, TotalWeight = 12.0, TotalPayment = 6600 },
        new Registration { PassengerName = "Габитов Р. Т.", FlightNumber = "SU-106", PricePerKg = 500, TotalWeight = 20.0, TotalPayment = 10000 },
        new Registration { PassengerName = "Ярмолюк И. И.", FlightNumber = "SU-107", PricePerKg = 300, TotalWeight = 8.5, TotalPayment = 2550 },
        new Registration { PassengerName = "Петров П. П.", FlightNumber = "SU-101", PricePerKg = 500, TotalWeight = 26.0, TotalPayment = 13000 },
        new Registration { PassengerName = "Майоров С. С.", FlightNumber = "SU-102", PricePerKg = 600, TotalWeight = 15.0, TotalPayment = 9000 },
        new Registration { PassengerName = "Шальковская А. А.", FlightNumber = "SU-103", PricePerKg = 400, TotalWeight = 19.5, TotalPayment = 7800 },
        new Registration { PassengerName = "Карпов В. В.", FlightNumber = "SU-104", PricePerKg = 700, TotalWeight = 31.0, TotalPayment = 21700 },
        new Registration { PassengerName = "Хроменов Е. Е.", FlightNumber = "SU-105", PricePerKg = 550, TotalWeight = 15.0, TotalPayment = 8250 },
        new Registration { PassengerName = "Габитов Р. Т.", FlightNumber = "SU-107", PricePerKg = 300, TotalWeight = 10.5, TotalPayment = 3150 }
    };
    foreach (var r in registrations)
        await dbService.CreateRegistrationAsync(r);

    Console.WriteLine("База данных успешно заполнена тестовыми данными!");
}


app.MapControllers();
app.UseDefaultFiles();
app.UseStaticFiles();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.Run();