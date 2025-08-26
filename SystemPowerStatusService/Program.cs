using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SystemPowerStatusWorker;

TestUnmanaged.Run();

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddHostedService<SystemPowerStatusService>();
    })
    .Build();

host.Run();