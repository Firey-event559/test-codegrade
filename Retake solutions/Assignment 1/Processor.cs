class Processor
{
    private readonly Queue<SignalPacket> _decryptionQueue = [];
    private readonly Queue<SignalPacket> _analysisQueue = [];

    private Intensity _highestIntensity = Intensity.Weak;

    public void AddIncomingPacket(SignalPacket packet)
    {
        _decryptionQueue.Enqueue(packet);
    }

    public void DecryptNextAndMoveToAnalysis()
    {
        if (_decryptionQueue.Count == 0)
        {
            Console.WriteLine("Nothing to decrypt");
            return;
        }

        SignalPacket packet = _decryptionQueue.Dequeue();
        packet.Status = Status.Decrypted;

        _analysisQueue.Enqueue(packet);
    }

    public void AnalyzeNext()
    {
        if (_analysisQueue.Count == 0)
        {
            Console.WriteLine("Nothing to analyze");
            return;
        }

        SignalPacket packet = _analysisQueue.Dequeue();

        if (packet.Intensity > _highestIntensity)
            _highestIntensity = packet.Intensity;
        
        packet.Status = Status.Analyzed;
        Console.WriteLine($"Analyzed: {packet}");
    }

    public int GetHighestIntensity() => (int)_highestIntensity;
}