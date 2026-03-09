using WpfMaster.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Render: bind to 0.0.0.0 and use PORT from environment (default 10000)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddHttpClient();

// OpenAPI (built-in .NET 9)
builder.Services.AddOpenApi();

// CORS — מאפשר לאפליקציית WPF להתחבר
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Supabase Client
var supabaseUrl = builder.Configuration["Supabase:Url"] ?? "";
var supabaseKey = builder.Configuration["Supabase:AnonKey"] ?? "";
builder.Services.AddSingleton(_ => new Supabase.Client(supabaseUrl, supabaseKey));

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.UseCors();

// OpenAPI endpoint — http://localhost:5261/openapi/v1.json
app.MapOpenApi();

// Static files — שיעורי HTML
app.UseDefaultFiles();
app.UseStaticFiles();

// Health check endpoint
app.MapGet("/api/health", () => new { status = "ok", time = DateTime.Now.ToString("HH:mm:ss") });

app.UseAuthorization();
app.MapControllers();

app.Run();
