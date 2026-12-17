static class CodeTester
{
    static void Main(string[] args)
    {
        switch (args[0])
        {
            case "Type2D": Test2DArray(); return;
            case "Create": TestCreate(); return;
            case "Search": TestCheckWhereConnected(); return;
            case "Place": TestConnectDevice(); return;
            default: throw new ArgumentOutOfRangeException($"{args[0]}", $"Unexpected args value: {args[1]}");
        }
    }

    public static void Test2DArray()
    {
        string fieldName = "Ports";
        TestUtils.PrintIsReadOnlyField<NetworkRouter>(fieldName);
        TestUtils.PrintFieldType<NetworkRouter>(fieldName);

        Console.WriteLine("\nYou may only add 1 field:");
        TestUtils.PrintFieldCount<NetworkRouter>();
        TestUtils.PrintPropertyCount<NetworkRouter>();
    }

    public static void TestCreate()
    {
        // Helper method
        static void PrintNetworkRouters(List<NetworkRouter> nwrs)
        {
            nwrs.ForEach(nwr => Console.WriteLine($"NetworkRouter {nwr.Name} has Ports with dimensions: {nwr.Ports.GetLength(0)} x {nwr.Ports.GetLength(1)}"));
        }

        List<NetworkRouter>[] nwrsBatches =
        [
            [
                new("Cantine router", 2),
                new("Office router", 3),
                new("Auditorium router", 4),
            ],
            [
                new("Ground floor router", 2),
                new("1st floor router", 3),
                new("2nd floor router", 4),
            ],
            [
                new("Cantine router", 3),
                new("Office #1 router", 4),
                new("Office #2 router", 5),
                new("Auditorium router", 3),
            ]
        ];

        foreach (List<NetworkRouter> nwrs in nwrsBatches)
        {
            PrintNetworkRouters(nwrs);
            Console.WriteLine();
        }
    }

    public static void TestCheckWhereConnected()
    {
        List<NetworkRouter> nwrs = [
            new("Cantine router", 3),
            new("Office router", 3),
        ];

        List<string> ips = [
            "23.73.2.68",
            "23.73.2.69",
            "23.73.2.70",
            "23.73.2.71",
            "23.73.2.72",
            "23.73.2.73",
        ];

        Console.WriteLine("====== Test 1 ======");

        nwrs[0].Ports[0, 1] = ips[1];
        nwrs[0].Ports[1, 0] = ips[2];
        nwrs[0].Ports[1, 1] = ips[3];
        nwrs[1].Ports[1, 0] = ips[2];
        nwrs[1].Ports[1, 1] = ips[3];
        nwrs[1].Ports[2, 0] = ips[4];

        PrintAllConnections(nwrs, ips);

        Console.WriteLine("====== Test 2: additional IPs ======");

        nwrs[0].Ports[0, 0] = ips[0];
        nwrs[0].Ports[2, 1] = ips[5];
        nwrs[1].Ports[0, 0] = ips[0];

        PrintAllConnections(nwrs, ips);
    }

    private static void PrintAllConnections(List<NetworkRouter> nwrs, List<string> ipsToCheck)
    {
        foreach (NetworkRouter nwr in nwrs)
        {
            Console.WriteLine($"Router: {nwr.Name}");
            foreach (string ip in ipsToCheck)
            {
                var (row, col) = nwr.CheckWhereConnected(ip);
                if (row != -1 && col != -1)
                    Console.WriteLine($" - Device with IP {ip} is connected at Port[{row},{col}]");
                else
                    Console.WriteLine($" - Device with IP {ip} is not connected");
            }
        }
        Console.WriteLine();
    }

    public static void TestConnectDevice()
    {
        Console.WriteLine("====== Happy path ======");

        List<NetworkRouter> nwrs = [
            new("Cantine router", 2),
            new("Office router", 3),
        ];

        nwrs[0].ConnectDevice(0, 1, "23.73.2.68");
        nwrs[0].ConnectDevice(1, 0, "23.73.2.69");
        nwrs[1].ConnectDevice(1, 1, "23.73.2.70");
        nwrs[1].ConnectDevice(0, 1, "23.73.2.71");

        PrintConnectionsAndIncidents(nwrs);

        Console.WriteLine("\n====== Sad path: port already in use ======");

        nwrs = [
            new("Cantine router", 2),
        ]; 
        
        nwrs[0].ConnectDevice(0, 0, "23.73.2.68");
        nwrs[0].ConnectDevice(0, 0, "23.73.2.69");
        nwrs[0].ConnectDevice(0, 1, "23.73.2.70");
        nwrs[0].ConnectDevice(0, 1, "23.73.2.71");

        PrintConnectionsAndIncidents(nwrs);

        Console.WriteLine("\n====== Sad path: IP already connected ======");

        nwrs = [
            new("Cantine router", 2),
        ];

        nwrs[0].ConnectDevice(0, 0, "23.73.2.68");
        nwrs[0].ConnectDevice(0, 1, "23.73.2.68");
        nwrs[0].ConnectDevice(1, 0, "23.73.2.69");
        nwrs[0].ConnectDevice(1, 1, "23.73.2.69");

        PrintConnectionsAndIncidents(nwrs);
    }

    private static void PrintConnectionsAndIncidents(List<NetworkRouter> nwrs)
    {
        PrintConnections(nwrs);
        PrintIncidents(nwrs);
    }

    private static void PrintConnections(List<NetworkRouter> nwrs)
    {
        Console.WriteLine("\n=== Connections ===");
        foreach (NetworkRouter nwr in nwrs)
        {
            if (nwr.Ports.Cast<string>().All(string.IsNullOrEmpty))
                Console.WriteLine($"Router: {nwr.Name}, no connections");
            else
            {
                Console.WriteLine($"Router: {nwr.Name}");
                for (int i = 0; i < nwr.Ports.GetLength(0); i++)
                {
                    for (int j = 0; j < nwr.Ports.GetLength(1); j++)
                    {
                        string device = nwr.Ports[i, j];
                        if (!string.IsNullOrEmpty(device))
                            Console.WriteLine($" - Port[{i},{j}] -> {device}");
                    }
                }
            }
        }
    }

    private static void PrintIncidents(List<NetworkRouter> nwrs)
    {
        Console.WriteLine("\n=== Incidents ===");
        foreach (NetworkRouter nwr in nwrs)
        {
            if (nwr.Incidents.Count == 0)
                Console.WriteLine($"Router: {nwr.Name}, no incidents");
            else
            {
                Console.WriteLine($"Router: {nwr.Name}");
                foreach (string incident in nwr.Incidents)
                {
                    Console.WriteLine($" - {incident}");
                }
            }
        }
    }
}