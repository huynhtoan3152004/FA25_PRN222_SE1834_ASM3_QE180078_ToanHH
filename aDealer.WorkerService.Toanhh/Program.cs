using aDealer.WorkerService.Toanhh;
using aDealerEDVMS.Service.ToanHH;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "ToanHH_WorkerService";
});
builder.Services.AddSingleton<IServiceProviders, ServiceProviders>();
builder.Services.AddHostedService<Worker>();
var host = builder.Build();
host.Run();
