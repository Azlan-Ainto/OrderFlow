namespace OrderFlow.Core;

public record Adresse(string Strasse, string Postleitzahl, string Ort)
{
    public override string ToString() =>
        $"{Strasse}, {Postleitzahl} {Ort}";
}
