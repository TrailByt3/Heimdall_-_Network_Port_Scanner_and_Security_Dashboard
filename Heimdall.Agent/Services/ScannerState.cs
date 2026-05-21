namespace Heimdall.Agent.Services
{
    // Diese Klasse merkt sich ob der Scanner gerade aktiv ist oder pausiert wurde.
    // Sie wird zwischen dem ScannerService und dem SignalR-Handler geteilt.
    public sealed class ScannerState
    {
        // volatile bedeutet: verschiedene Threads lesen immer den aktuellen Wert
        // ohne volatile könnte ein Thread einen veralteten Wert aus dem Cache lesen
        private volatile bool _isEnabled = true;

        public bool IsEnabled
        {
            get => _isEnabled;
            set => _isEnabled = value;
        }
    }
}
