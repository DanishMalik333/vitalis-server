using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Vitalis.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Inside Program.cs
builder.Services.AddAuthentication(options => {
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "Fitbit";
})
.AddCookie(options => {
    options.Cookie.Name = "VitalisAuth";
    options.LoginPath = "/api/auth/login-fitbit"; // Redirect here if [Authorize] fails
})
.AddFitbit(options => {
    options.ClientId = builder.Configuration["Authentication:Fitbit:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Fitbit:ClientSecret"];

    // THE FIX: Explicitly add scopes required by Fitbit
    options.Scope.Add("activity");
    options.Scope.Add("heartrate");
    options.Scope.Add("profile");
    options.Scope.Add("sleep");
    options.Scope.Add("weight");

    options.SaveTokens = true; // IMPORTANT: This saves the access_token in the cookie
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("VitalisPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddHttpClient<AiService>();
builder.Services.AddScoped<AiService>();
var app = builder.Build();

// Configure middleware pipeline
app.UseRouting();
app.UseCors("VitalisPolicy");
app.UseAuthentication();
app.UseAuthorization();

// Now register endpoints (clearer ordering)
app.MapGet("/", () => Results.Ok(new { status = "running", service = "Vitalis.Server" }));

//app.MapGet("/api/auth/login-fitbit", () => {
//    // Generate the properties for the Fitbit challenge
//    var properties = new AuthenticationProperties { RedirectUri = "http://localhost:4200" };

//    // Construct the Fitbit authorization URL with the configured client id
//    var loginUrl = $"https://www.fitbit.com/oauth2/authorize?response_type=code&client_id={builder.Configuration["Authentication:Fitbit:ClientId"]}";

//    return Results.Ok(new { url = loginUrl });
//});

app.MapControllers();
app.Run();