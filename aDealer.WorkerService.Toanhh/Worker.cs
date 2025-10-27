using aDealerEDVMS.Service.ToanHH;
using Azure.Core;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace aDealer.WorkerService.Toanhh
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceProviders _serviceProviders;
        public Worker(ILogger<Worker> logger, IServiceProviders serviceProviders)
        {
            _logger = logger;
            _serviceProviders = serviceProviders;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                //if (_logger.IsEnabled(LogLevel.Information))
                //{
                //    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                //}
                await this.WriteLogFile();
                await Task.Delay(1000, stoppingToken);
            }
        }
        private async Task WriteLogFile()
        {
            try
            {
                var items = await _serviceProviders.DealersHhtService.GetAllAsync();
                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
                var content = System.Text.Json.JsonSerializer.Serialize(items, opt);
                var logFilePath = @"D:\WorkSpace\Ki7\PRN222\FA25_PRN222_SE1834_ASM3_ToanHHQE180078\datalog.txt";
                using(var file = File.Open(logFilePath, FileMode.Append, FileAccess.Write))
                {
                    using (var writer = new StreamWriter(file))
                    {
                        await writer.WriteLineAsync(DateTimeOffset.Now.ToString() + ": " + content);
                        await writer.FlushAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in TestServiceProvider", ex);
            }
        }
    }
}

////sc create "ToanHH_WorkerService" BinPath= "D:\WorkSpace\Ki7\PRN222\FA25_PRN222_SE1834_ASM3_ToanHHQE180078\aDealer.WorkerService.Toanhh\bin\Debug\net8.0\aDealer.WorkerService.Toanhh.exe"