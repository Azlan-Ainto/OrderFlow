# Aufgabe 17.1: Nur knappe Artikel

In `ArtikellisteViewModel.cs` kommt eine zweite Eigenschaft dazu:

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(Treffer))]
public partial bool NurKnappe { get; set; }
```

und in `Treffer` eine zweite Bedingung:

```csharp
.Where(artikel => !NurKnappe
    || artikel is Lagerartikel { IstKnapp: true })
```

Der Test dazu in `ArtikellisteViewModelTests.cs`. Im Testlager liegt
Kabel mit Bestand 5, und die Montage hat gar keinen Bestand:

```csharp
[Fact]
public void Der_Schalter_zeigt_nur_knappe_Lagerware()
{
    Assert.PropertyChanged(liste, "Treffer",
        () => liste.NurKnappe = true);

    Assert.Equal(
        "Kabel", Assert.Single(liste.Treffer).Bezeichnung);
}
```

Auf der Seite genügt danach eine Zeile XAML:

```xml
<Switch IsToggled="{Binding NurKnappe}" />
```
