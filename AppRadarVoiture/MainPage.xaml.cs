using RadarLib;

namespace AppRadarVoiture;

public partial class MainPage : ContentPage
{
    private readonly Dataservice _dataService = new Dataservice();

    // Variable pour stocker l'ID en cours de modification (0 = Mode Ajout)
    private int _idEnEdition = 0;

    public MainPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        var list = _dataService.GetImmatriculations();
        CollectionImmat.ItemsSource = list.OrderByDescending(x => x.Date).ToList();
    }

    // C'est maintenant une méthode intelligente : Ajout OU Modification
    private void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntNumero.Text))
        {
            DisplayAlert("Erreur", "Veuillez entrer un numéro", "OK");
            return;
        }

        if (!int.TryParse(EntType.Text, out int typeVal)) typeVal = 1;

        if (_idEnEdition == 0)
        {
            // === MODE AJOUT ===
            _dataService.AddImmatriculations(EntNumero.Text, typeVal, PickDate.Date);
        }
        else
        {
            // === MODE MODIFICATION ===
            _dataService.UpdateImmatriculation(_idEnEdition, EntNumero.Text, typeVal, PickDate.Date);

            // On remet l'interface en mode "Ajout"
            _idEnEdition = 0;
            BtnAction.Text = "Ajouter";
            BtnAction.BackgroundColor = Color.FromArgb("#2563EB"); // Bleu
        }

        // Nettoyage
        EntNumero.Text = string.Empty;
        EntType.Text = string.Empty;
        PickDate.Date = DateTime.Now;

        // Rechargement
        LoadData();
    }

    // Nouvelle méthode : Quand on swipe sur "Modifier"
    private void OnEditInvoked(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        if (swipeItem?.CommandParameter is int idToEdit)
        {
            // 1. On récupère l'objet en base
            // Note: On utilise GetImmatriculations() et on filtre (ou ajoutez une méthode GetById dans le service)
            var item = _dataService.GetImmatriculations().FirstOrDefault(x => x.Id == idToEdit);

            if (item != null)
            {
                // 2. On remplit le formulaire du haut
                EntNumero.Text = item.Numero;
                EntType.Text = item.Type.ToString();
                PickDate.Date = item.Date;

                // 3. On passe en mode "Edition"
                _idEnEdition = item.Id;
                BtnAction.Text = "Mettre à jour";
                BtnAction.BackgroundColor = Color.FromArgb("#F59E0B"); // Orange pour signaler la modif
            }
        }
    }

    private void OnDeleteInvoked(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        if (swipeItem?.CommandParameter is int idToDelete)
        {
            // Si on supprime l'élément qu'on était en train de modifier, on reset le formulaire
            if (_idEnEdition == idToDelete)
            {
                _idEnEdition = 0;
                BtnAction.Text = "Ajouter";
                EntNumero.Text = "";
                EntType.Text = "";
            }

            _dataService.DeleteImmatriculation(idToDelete);
            LoadData();
        }
    }
}