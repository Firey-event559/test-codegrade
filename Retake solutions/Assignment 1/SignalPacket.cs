// Do not modify this file
    
class SignalPacket
{
    public string Data { get; set; }
    public Status Status { get; set; } = Status.Incoming;
    public Intensity Intensity { get; set; }

    public SignalPacket(string data, Intensity intensity)
    {
        Data = data;
        Intensity = intensity;
    }

    public override string ToString()
    {
        return $"Data: {Data} - Status: {Status} - Intensity: {Intensity}";
    }
}