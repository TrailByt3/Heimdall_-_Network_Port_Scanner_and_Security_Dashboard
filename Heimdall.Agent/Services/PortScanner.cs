using System.Net.Sockets;

namespace Heimdall.Agent.Services
{
    // Diese Klasse macht das eigentliche Scannen. Sie versucht einfach eine TCP-Verbindung aufzubauen.
    // TCP ist das Protokoll das z.B. auch Browser nutzen wenn sie eine Webseite laden.
    public static class PortScanner
    {
        // Diese Methode prüft ob ein bestimmter Port an einer IP-Adresse offen ist.
        // Sie gibt true zurück wenn die Verbindung klappt, sonst false.
        public static async Task<bool> CheckPortAsync(string ip, int port, CancellationToken ct)
        {
            using var tcpClient = new TcpClient();
            // 2 Sekunden Timeout pro Port – verhindert dass langsame Ports den Scan blockieren
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(2));
            try
            {
                await tcpClient.ConnectAsync(ip, port, timeoutCts.Token);
                return true;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                // Der gesamte Scan wurde abgebrochen – weitergeben
                throw;
            }
            catch
            {
                // Timeout oder Verbindung abgelehnt → Port ist zu oder gefiltert
                return false;
            }
        }
    }
}
