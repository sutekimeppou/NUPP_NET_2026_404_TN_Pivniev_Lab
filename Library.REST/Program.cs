using Library.Common.Interfaces;
using Library.Common.Models;
using Library.Infrastructure;
using Library.Infrastructure.Mapping;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite($"Data Source={LibraryDatabase.GetPath()}"));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IEntityMapper<Book, BookModel>, BookMapper>();
builder.Services.AddScoped<IEntityMapper<Member, MemberModel>, MemberMapper>();
builder.Services.AddScoped<ICrudServiceAsync<Book>, DatabaseCrudService<Book, BookModel>>();
builder.Services.AddScoped<ICrudServiceAsync<Member>, DatabaseCrudService<Member, MemberModel>>();

builder.Services.AddAuthorization();
builder.Services.AddDataProtection().SetApplicationName("LibraryLab05");
builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LibraryContext>();

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    LibraryContext context = scope.ServiceProvider.GetRequiredService<LibraryContext>();

    await context.Database.MigrateAsync();
    await LibrarySeed.InitializeAsync(context);

    await IdentitySeed.InitializeAsync(scope.ServiceProvider,
        app.Environment.IsDevelopment() ? builder.Configuration["DemoPassword"] : null);
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/auth").MapIdentityApi<AppUser>();
app.MapControllers();

app.Run();
