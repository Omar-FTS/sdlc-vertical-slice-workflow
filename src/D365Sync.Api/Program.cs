using D365Sync.Api.Infrastructure.Http;
using D365Sync.Api.Setup;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = ProblemModelStateResponseFactory.Create;
});
builder.Services.AddOpenApi();

builder.Services.AddApiVersioningSetup();
builder.Services.AddApiAuth(builder.Configuration);
builder.Services.AddSqlInfrastructure();
builder.Services.AddTelemetry();
builder.Services.AddWorkers(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/healthz", () => Results.Ok(new { status = "healthy" }));

app.Run();
