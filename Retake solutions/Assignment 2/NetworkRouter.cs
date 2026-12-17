class NetworkRouter : Machine
{
    public readonly string[,] Ports;
    private const int MaxConnectionsPerPort = 2;

    public NetworkRouter(string name, int numPorts) : base(name)
    {
        Ports = new string[numPorts, MaxConnectionsPerPort];
    }

    public (int, int) CheckWhereConnected(string ipAddress)
    {
        for (int i = 0; i < Ports.GetLength(0); i++)
        {
            for (int j = 0; j < Ports.GetLength(1); j++)
            {
                if (Ports[i, j] == ipAddress)
                {
                    return (i, j);
                }
            }
        }
        return (-1, -1);
    }

    public void ConnectDevice(int portRow, int connectionCol, string ipAddress)
    {
        if (Ports[portRow, connectionCol] != null)
        {
            AddIncident($"({portRow}, {connectionCol}) already in use");
            return;
        }

        if (CheckWhereConnected(ipAddress) != (-1, -1))
        {
            AddIncident($"IP {ipAddress} already connected");
            return;
        }

        Ports[portRow, connectionCol] = ipAddress;
    }
}