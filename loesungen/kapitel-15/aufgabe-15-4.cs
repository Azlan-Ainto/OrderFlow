// Aufgabe 15.4: Nicht ewig warten
Console.WriteLine(await FrageMitFristAsync(antwortNach: 100));
Console.WriteLine(await FrageMitFristAsync(antwortNach: 5000));

async Task<string> FrageMitFristAsync(int antwortNach)
{
    // Nach 500 Millisekunden bittet die Quelle selbst um Abbruch.
    using CancellationTokenSource frist = new(millisecondsDelay: 500);
    try
    {
        return await FrageLieferantAsync(antwortNach, frist.Token);
    }
    catch (OperationCanceledException)
    {
        return "keine Antwort, weiter ohne Angebot";
    }
}

// Das Token wird weitergereicht. Ohne das liefe Task.Delay einfach zu
// Ende, und die Frist bliebe wirkungslos.
async Task<string> FrageLieferantAsync(int ms, CancellationToken abbruch)
{
    await Task.Delay(ms, abbruch);
    return "27,50 €";
}
