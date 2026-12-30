using System.Security.Claims;
using DotnetAuthenticationDemo.AuthenticationHandlers;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "HH:mm:ss ";
    options.SingleLine = true;
});

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();

builder.Services.AddAuthentication(options => 
{
    // Configure authentication options here
}).AddCustomAuthentication(
    authenticationScheme: "myAuth",
    displayName: "My Custom Authentication",
    configureOptions: options => 
    {
        // Configure custom authentication options here
    }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// CORS

// Authentication
/*
app.Use(async (context, next) =>
{
    // ClaimsPrincipal represents the current user and their claims
    List<Claim> claims = [
            new Claim("sub", "Developer"),
            new Claim("name", "John Doe"),
            new Claim("email", "john.doe@example.com"),
            new Claim("role", "Developer"),
            new Claim("role", "Admin"),
            new Claim("role", "Sales"),
        ];

    ClaimsIdentity myIdentity = new(
        claims: claims,
        authenticationType: "pwd",
        nameType: "name",
        roleType: "role");

    ClaimsPrincipal myPrincipal = new(myIdentity);

    context.User = myPrincipal;

    await next(context);
});
*/
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
