using Microsoft.EntityFrameworkCore;
using PicPaySimplificado.Infrastructure;
using PicPaySimplificado.Infrastructure.Repository.Carteiras;
using PicPaySimplificado.Infrastructure.Repository.Transactions;
using PicPaySimplificado.Service;
using PicPaySimplificado.Service.Interface;
using PicPaySimplificado.Service.UseCase;
using Polly;
using Polly.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<INotificationService, NotificationService>()
    .AddPolicyHandler(GetRetryPolicy());

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();


builder.Services.AddScoped<ITransferService, TransferService>();


builder.Services.AddHttpClient<IAuthorizeService, AuthorizeService>();

builder.Services.AddScoped<TransferUseCase>();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
