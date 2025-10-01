using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder();
var app = builder.Build();

const int secretNumber = 7;
const string secretKey = "letmein";

// Подключаем отображение index.html по умолчанию
app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "html")
    ),
    RequestPath = ""
});

// Подключаем раздачу статических файлов из папки "html"
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "html")
    ),
    RequestPath = ""
});

app.Run(async context =>
{
    var path = context.Request.Path;

    if (path != "/guess")
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Not Found");
        return;
    }

    if (!context.Request.Headers.TryGetValue("X-Secret-Key", out var key) || key != secretKey)
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized");
        return;
    }

    var guessValue = context.Request.Query["guess"].ToString();
    if (!int.TryParse(guessValue, out var guess))
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Invalid number");
        return;
    }

    if (guess == secretNumber)
    {
        context.Response.StatusCode = 200;
        await context.Response.WriteAsync("Correct!");
    }
    else
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Wrong number, try again!");
    }
});

app.Run();
