using MDM.Services;
using Blazored.LocalStorage;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddBlazoredLocalStorage();

// Register HttpClient with API BaseAddress
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]
                          ?? "https://localhost:44311") // fallback for dev
});

// Register custom services
builder.Services.AddScoped<AuthService>();
builder.Services.AddSingleton<DistributorState>();



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});
var app = builder.Build();
app.UseCors("AllowAll");

// Error handling & security
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Blazor setup
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
