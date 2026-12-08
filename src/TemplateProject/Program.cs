using TemplateProject;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new HealthResponse("ok")));

app.Run();

/// <summary>供集成测试引用宿主程序集的标记类型（测试程序集经 InternalsVisibleTo 可见）。</summary>
internal partial class Program;
