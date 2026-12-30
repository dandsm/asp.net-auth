using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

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

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
