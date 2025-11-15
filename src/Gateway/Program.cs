using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddRateLimiter(options =>
//{
//    options.AddFixedWindowLimiter("CustomPolicy", opt =>
//    {
//        opt.PermitLimit = 5;
//        opt.Window = TimeSpan.FromSeconds(12);
//        opt.QueueLimit = 3;
//        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//    });
//});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//app.UseRateLimiter();
app.MapReverseProxy();

app.Run();
