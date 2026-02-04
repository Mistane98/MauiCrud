

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CRUD.Data;
using CRUD.Models;
using System.Collections.ObjectModel;

namespace CRUD.ViewModels;

public partial class EleveViewModel : ObservableObject
{
    private readonly AppDatabase _database;

    public ObservableCollection<Eleve> Eleves { get; } = new();

    [ObservableProperty]
    private string nom = string.Empty;

    [ObservableProperty]
    private string prenom = string.Empty;


    private Eleve selectedEleve;

    public Eleve SelectedEleve
    {
        get => selectedEleve;
        set
        {
            SetProperty(ref selectedEleve, value);
            if (value != null)
            {
                Nom = value.Nom;
                Prenom = value.Prenom;
            }
        }
    }

    public EleveViewModel(AppDatabase database)
    {
        _database = database;
        LoadEleves();
    }

    async void LoadEleves()
    {
        Eleves.Clear();
        var eleves = await _database.GetElevesAsync();
        foreach (var e in eleves)
            Eleves.Add(e);
        Eleves.Add(new Eleve { Nom = "Test", Prenom = "Élève" });

    }

    [RelayCommand]
    async Task Save()
    {
        var eleve = SelectedEleve ?? new Eleve();
        eleve.Nom = Nom;
        eleve.Prenom = Prenom;

        await _database.SaveEleveAsync(eleve);
        SelectedEleve = null;
        Nom = Prenom = string.Empty;
        LoadEleves();
    }

    [RelayCommand]
    async Task Delete(Eleve eleve)
    {
        await _database.DeleteEleveAsync(eleve);
        LoadEleves();
    }
}
