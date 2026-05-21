using System;
using System.Collections.Generic;
using System.Text;

namespace Heimdall.Shared
{
    public sealed class CriticalPorts
    {
        public int Id { get; set; }

        public int PortNumber { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}
