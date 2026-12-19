using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Book.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// אימות באמצעות JWT: כל בקשה נושאות Authorization: Bearer <token> נבדקת מול אותו מפתח חתימה.
// אימות מראש של Microsoft (MapInboundClaims) גרם לזריקת שם ה-Claim ל-"id",
// ולכן מבטלים אותו כדי ששם הטוקן יישמר כמו שהוא ("Id")
JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = TokenService.GetTokenValidationParameters();
    });

builder.Services.AddAuthorization();

// המשתמש הפעיל (ActiveUser) — שלוף מ-Claims של הטוקן
builder.Services.AddActiveUser();

// רישום השירות של הספרים ב-DI, כך שהקונטרולר יקבל אותו בקונסטרקטור
builder.Services.AddSingleton<Book.Interfaces.IBookServices, Book.Services.BookServices>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// הגשת קבצים סטטיים מהתיקייה wwwroot.
// קובץ ברירת המחדל הוא Fronted/1index.html (עמוד טעינת המשתמשים), כך שקריאה ל-"/" תגיש אותו
// במקום לחפש wwwroot/index.html
var defaultFilesOptions = new DefaultFilesOptions();
defaultFilesOptions.DefaultFileNames.Clear();
defaultFilesOptions.DefaultFileNames.Add("Fronted/1index.html");
app.UseDefaultFiles(defaultFilesOptions);

// בזמן פיתוח: אוסר על הדפדפן לשמור קבצים סטטיים במטמון,
// כדי שכל רענון יציג את הגרסה העדכנית של ה-HTML/CSS/JS
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (app.Environment.IsDevelopment())
        {
            ctx.Context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            ctx.Context.Response.Headers.Pragma = "no-cache";
            ctx.Context.Response.Headers.Expires = "0";
        }
    }
});

// חייב להיות אחרי UseRouting (ומופעל אוטומטית) ולפני UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
