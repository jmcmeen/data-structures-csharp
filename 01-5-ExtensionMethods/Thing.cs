
public class Thing
{
    public string Stuff { get; set; } = string.Empty;
    public byte Byte { get; set; }

    public override string ToString()
    {
        return $"{Stuff},{Byte}";
    }
}

