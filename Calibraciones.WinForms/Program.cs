// Program.cs en Calibraciones.WinForms
using System;
using Calibraciones.Domain;
using Calibraciones.Services;
using Calibraciones.WinForms;
using Microsoft.Extensions.DependencyInjection;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var services = new ServiceCollection();

        // RF-6.2
        services.AddSingleton<IQueueInstrumentos, ColaInstrumentos>();
        services.AddSingleton<IDiccionarioInstrumentos, DiccionarioInstrumentos>();
        services.AddTransient<ServicioCalibracion>();

        services.AddTransient<Form1>();

        using var provider = services.BuildServiceProvider();

        ApplicationConfiguration.Initialize();
        Application.Run(provider.GetRequiredService<Form1>());
    }
}
