using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ParcialCorte;

public partial class Materiales : ContentPage
{
    // Creamos una colección observable para los materiales y otra para los materiales filtrados
    public ObservableCollection<Material> Materiale { get; set; } = new();
    public ObservableCollection<Material> MaterialesFiltrados { get; set; } = new();

    public Materiales()
    {
        InitializeComponent();
        //Inicializamos la lista de materiales con algunos ejemplos
        InitializeMateriales();
        // Le decimos al BindingContext que use las propiedades de esta clase, sin esto no sabría donde buscar los datos
        BindingContext = this;
    }

    // Creamos un metodo vacío para inicializar la lista de materiales
    private void InitializeMateriales()
    {

        // Agregamos algunos materiales por defecto a la colleccion de ejemplo
        Materiale.Add(new Material { Tipo = "Áridos", Nombre = "Espuerta de Grava", Unidades = 5 });
        Materiale.Add(new Material { Tipo = "Cemento", Nombre = "Bolsa de Cemento 50kg", Unidades = 10 });
        Materiale.Add(new Material { Tipo = "Acero", Nombre = "Varilla #3", Unidades = 25 });

        ActualizarListaFiltrada();
    }

    private void OnAñadirMaterialClicked(object sender, EventArgs e)
    {
        // Validamos que los campos no estén vacíos y que Unidades sea un número positivo
        if (string.IsNullOrWhiteSpace(TipoEntry.Text) ||
           string.IsNullOrWhiteSpace(NombreEntry.Text) ||
           string.IsNullOrWhiteSpace(UnidadesEntry.Text))
        {
            DisplayAlert("Error", "Por favor completa todos los campos", "OK");
            return;
        }

        // Validar que Unidades sea un número positivo y controlar de que no sea texto(abc) 
        // Con el TryParse convertimos el texto a entero y lo establecemos en UnidadesEntry
        if (!int.TryParse(UnidadesEntry.Text, out int unidades) || unidades <= 0)
        {
            DisplayAlert("Error", "Por favor ingresa un número válido de unidades", "OK");
            return;
        }

        // Creamos un objeto tipo Material y lo asignamos a las propiedades del objeto(Tipo, Nombre, Unidades)
        var nuevoMaterial = new Material
        {
            Tipo = TipoEntry.Text.Trim(),  // Trim() elimina espacios en blanco al inicio y al final
            Nombre = NombreEntry.Text.Trim(),
            Unidades = unidades // Usamos las variables que validamos ya en el TryParse
        };

        Materiale.Add(nuevoMaterial); // Agregamos el nuevo material a la colección principal
        ActualizarListaFiltrada(); // Llamamos al método para actualizar la lista filtrada y refrescar la vista

        // Limpiar campos
        TipoEntry.Text = "";
        NombreEntry.Text = "";
        UnidadesEntry.Text = "";

        // Ocultar mensaje de sin materiales
        SinMaterialesLabel.IsVisible = false;

        DisplayAlert("Éxito", "Material agregado correctamente", "OK");

    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        
        ActualizarListaFiltrada();

    }

    // Usamos el async porque dentro usamos await DisplayAlert(...), que es asíncrono.
    private async void OnEliminarMaterialClicked(object sender, EventArgs e)
    {
        // Obtenemos el material asociado al botón que se presionó
        if (sender is Button button && button.CommandParameter is Material material)
        {
            //Confirmacion del usuario si desea eliminar el producto
            bool confirmar = await DisplayAlert("Confirmar", 
                $"¿Estás seguro de que quieres eliminar '{material.Nombre}'?",
                "Sí", "No");

            // Si la respuesta es si elimina el material seleccionado
            if (confirmar)
            {
                Materiale.Remove(material);
                ActualizarListaFiltrada();
            }
        }

    }

    // Metodo para actualizar la lista filtrada
    private void ActualizarListaFiltrada()
    {
        MaterialesFiltrados.Clear(); // Limpiamos la lista filtrada 

        // Obtenemos el texto de búsqueda y lo convertimos en minúsculas
        string searchText = MaterialSearchBar.Text?.ToLower() ?? "";

        //Validamos si el texto de busqueda está vacío y si lo esta mostramos todos los materiales
        if (string.IsNullOrWhiteSpace(searchText))
        {
            foreach (var material in Materiale)
            {
                MaterialesFiltrados.Add(material);
            }
        }
        else
        {
            // Si hay texto de búsqueda, filtramos la lista
            foreach (var material in Materiale)
            {
                if (material.Nombre.ToLower().Contains(searchText) ||
                    material.Tipo.ToLower().Contains(searchText))
                {
                    MaterialesFiltrados.Add(material);
                }
            }
        }

        // Mostrar/ocultar mensaje de sin materiales
        SinMaterialesLabel.IsVisible = MaterialesFiltrados.Count == 0;
    }

    // Clase interna para representar un material y le implementamos una interfaz interna de .NET
    // INotifyPropertyChanged para notificar a la interfaz de usuario cuando una propiedad cambia
    public class Material : INotifyPropertyChanged
    {
        private string _tipo = string.Empty; // El string.Empty declara el string como vacío
        private string _nombre = string.Empty;
        private int _unidades;


        // Creamos las propiedades públicas para Tipo, Nombre y Unidades
        // Cada vez que se establece una propiedad, se llama a OnPropertyChanged para notificar a la UI
        public string Tipo
        {
            get => _tipo;
            set
            {
                _tipo = value;
                OnPropertyChanged();
            }
        }

        public string Nombre
        {
            get => _nombre;
            set
            {
                _nombre = value;
                OnPropertyChanged();
            }
        }

        public int Unidades
        {
            get => _unidades;
            set
            {
                _unidades = value;
                OnPropertyChanged();
            }
        }

        // PropertyChanged es un evento que la interfaz INotifyPropertyChanged exige implementar.
        public event PropertyChangedEventHandler? PropertyChanged;

        // Este es el método se llama cada vez que una propiedad cambia.
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}