namespace Heimdall.Agent
{
    // Diese Klasse enthält alle Einstellungen für den Agent.
    // Die Werte kommen aus der appsettings.json und werden beim Start automatisch geladen.
    public sealed class AgentSettings
    {
        public string ServerUrl { get; set; } = string.Empty; // Die Adresse des Heimdall-Servers

        public int ScanIntervalMinutes { get; set; } = 5; // Wie oft gescannt wird (Standard: alle 5 Minuten)

        public string ApiKey { get; set; } = string.Empty; // Der geheime Schlüssel damit der Server weiß dass es wirklich der Agent ist
    }
}
