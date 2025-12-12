using MiddlewareExample.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//Middleware 1
app.Use(async (context, next) =>
{
    Console.WriteLine("Before M1");
    await next();
    Console.WriteLine("After M1");
});

//Middleware 2
app.Use(async (context, next) =>
{
    Console.WriteLine("Before M2");
    await next();
    Console.WriteLine("After M2");
});

//app.UseHttpsRedirection();

app.UseMiddleware<IpRateLimitingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
