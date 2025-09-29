using System.Globalization;

namespace ParcialCorte;

public partial class Calculadora : ContentPage
{
    // Creamos las variables para almacenar los números, la operación y el estado de la calculadora
    private double _firstNumber = 0;
    private double _secondNumber = 0;
    private string _operation = "";
    private bool _isOperationPressed = false;
    private bool _isNewNumber = true;
    public Calculadora()
	{
		InitializeComponent();
	}

    private void OnClearClicked(object sender, EventArgs e)
    {
        // Reiniciamos todos los valores y la pantalla a como estaban por defecto

        DisplayLabel.Text = "0";
        OperationLabel.Text = "";
        _firstNumber = 0;
        _secondNumber = 0;
        _operation = "";
        _isOperationPressed = false;
        _isNewNumber = true;
    }

    private void OnSignClicked(object sender, EventArgs e)
    {
        // Cambiamos el signo del número actual en pantalla
        if (DisplayLabel.Text != "0")
        {
            // Si el número es negativo, lo hacemos positivo y viceversa
            if (DisplayLabel.Text.StartsWith("-"))
                DisplayLabel.Text = DisplayLabel.Text.Substring(1);
            else
                DisplayLabel.Text = "-" + DisplayLabel.Text;
        }

    }

    private void OnPercentClicked(object sender, EventArgs e)
    {
        // Convertimos el número que se esta presentando en la pantalla(frame) a su valor porcentual
        var number = double.Parse(DisplayLabel.Text);
        DisplayLabel.Text = (number / 100).ToString("G", CultureInfo.InvariantCulture);

    }

    private void OnOperatorClicked(object sender, EventArgs e)
    {
        // Al presionar un operador, almacenamos el primer número y la operación
        var button = sender as Button;
        var operation = button?.Text ?? "";

        // Si ya se había presionado una operación antes, realizamos el cálculo previo
        if (!_isOperationPressed && !_isNewNumber)
        {
            // Si ya hay una operación pendiente, la ejecutamos primero
            if (!string.IsNullOrEmpty(_operation))
            {
                OnEqualsClicked(sender, e);
            }
            else
            {
                // Si no hay operación pendiente, simplemente almacenamos el primer número
                _firstNumber = double.Parse(DisplayLabel.Text);
            }
        }

        // Almacenamos la operación y preparamos para el siguiente número
        _operation = operation;
        OperationLabel.Text = $"{_firstNumber} {_operation}";
        _isOperationPressed = true;
        _isNewNumber = true;

    }

    private void OnNumberClicked(object sender, EventArgs e)
    {
        // Al presionar un número, lo agregamos a la pantalla

        var button = sender as Button;
        var number = button?.Text ?? "";

        // Si es un nuevo número, reemplazamos el contenido de la pantalla
        if (_isNewNumber)
        {
            DisplayLabel.Text = number;
            _isNewNumber = false;
        }
        else
        {
            // Si el número actual es 0, lo reemplazamos; de lo contrario, concatenamos
            if (DisplayLabel.Text == "0")
                DisplayLabel.Text = number;
            else
                DisplayLabel.Text += number;
        }

        _isOperationPressed = false;

    }

    private void OnDecimalClicked(object sender, EventArgs e)
    {
        // Agregamos un punto decimal al número actual si no lo tiene ya
        if (_isNewNumber)
        {
            DisplayLabel.Text = "0.";
            _isNewNumber = false;
        }
        else if (!DisplayLabel.Text.Contains("."))
        {
            DisplayLabel.Text += ".";
        }

    }

    private void OnEqualsClicked(object sender, EventArgs e)
    {
        // Realizamos el cálculo cuando se presiona el botón de igual
        if (string.IsNullOrEmpty(_operation) || _isNewNumber)
            return;

        // Almacenamos el segundo número y realizamos la operación
        _secondNumber = double.Parse(DisplayLabel.Text);
        var result = Calculate(_firstNumber, _secondNumber, _operation);

        // Mostramos el resultado y preparamos para una nueva operación
        DisplayLabel.Text = result.ToString("G", CultureInfo.InvariantCulture);
        OperationLabel.Text = $"{_firstNumber} {_operation} {_secondNumber} =";

        // El resultado se convierte en el primer número para posibles operaciones futuras
        _firstNumber = result;
        _operation = "";
        _isNewNumber = true;

    }

    private double Calculate(double first, double second, string operation)
    {
        // Realizamos la operación matemática según el operador seleccionado
        return operation switch
        {
            "+" => first + second,
            "−" => first - second,
            "×" => first * second,
            "÷" => second != 0 ? first / second : 0,
            _ => 0
        };
    }
}