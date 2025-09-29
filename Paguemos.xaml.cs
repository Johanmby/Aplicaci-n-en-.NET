namespace ParcialCorte;

public partial class Paguemos : ContentPage
{
    private double _montoTotal = 0; // Establecemos el monto total en 0 por defecto
    private int _numeroPersonas = 0; // Aqui estaba definido como 1 por defecto lo cual la condicion no servia asi que lo defini como 0
    private double _porcentajePropina = 15; // Se define como 15% por defecto para que el slider inicie en 15
    public Paguemos()
	{
		InitializeComponent();
	}

    private void OnMontoChanged(object sender, TextChangedEventArgs e)
    {
        // Validar que el monto total sea un número válido mayor o igual a 0
        if (double.TryParse(e.NewTextValue, out double monto))
        {
            _montoTotal = monto;
        }
        else
        {
            _montoTotal = 0;
        }

    }

    private void OnPersonasChanged(object sender, TextChangedEventArgs e)
    {
        // Validar que el número de personas sea un entero mayor a 0
        if (int.TryParse(e.NewTextValue, out int personas) && personas > 0)
        {
            _numeroPersonas = personas;
        }
        else
        {
            _numeroPersonas = 0; // Aqui era 1 por defecto lo cual la condicion no servia asi que lo defini como 0
        }

    }

    private void OnPropinaChanged(object sender, ValueChangedEventArgs e)
    {
        // Actualizamos el porcentaje de propina con respecto al valor del slider que coloque el usuario
        _porcentajePropina = e.NewValue;
        PropinaLabel.Text = $"{_porcentajePropina:F0}%";

    }

    private async void OnCalcularClicked(object sender, EventArgs e)
    {
        // Validar el monto a pagar que sea mayor a 0
        if (_montoTotal == 0)
        {
            await DisplayAlert("Error", "Por favor ingresa un monto válido", "OK");
            return;
        }
        // Validar el número de personas que sea mayor a 0
        if (_numeroPersonas == 0)
        {
            await DisplayAlert("Error", "El número de personas debe ser mayor a 0", "OK");
            return;
        }



        // Calcular propina
        double propinaTotal = _montoTotal * (_porcentajePropina / 100);
        double propinaPorPersona = propinaTotal / _numeroPersonas;
        double totalConPropina = _montoTotal + propinaTotal;
        double totalPorPersona = totalConPropina / _numeroPersonas;

        // Mostrar resultados
        PropinaTotalLabel.Text = $"${propinaTotal:F2}";
        PropinaPersonaLabel.Text = $"${propinaPorPersona:F2}";
        TotalConPropinaLabel.Text = $"${totalConPropina:F2}";
        TotalPersonaLabel.Text = $"${totalPorPersona:F2}";

        // Mostrar la sección de resultados
        ResultadosFrame.IsVisible = true;

        // Scroll hacia los resultados
        await MainScrollView.ScrollToAsync(ResultadosFrame, ScrollToPosition.MakeVisible, true);

    }


    private void OnNuevoCalculoClicked(object sender, EventArgs e)
    {
        // Limpiar campos
        MontoEntry.Text = "";
        PersonasEntry.Text = "";
        PropinaSlider.Value = 15;
        PropinaLabel.Text = "15%";

        // Ocultar resultados
        ResultadosFrame.IsVisible = false;

        // Resetear valores y volvemos a establecer los valores por defecto
        _montoTotal = 0;
        _numeroPersonas = 0;
        _porcentajePropina = 15;
    }

}