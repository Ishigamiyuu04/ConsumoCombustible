using System.Globalization;
using System.Windows.Input;
using ConsumoCombustible.Models;

namespace ConsumoCombustible.ViewModels;

public class ConsumoViewModel : ViewModelBase
{
    private const NumberStyles EstiloNumerico =
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    private string _kilometros = string.Empty;
    private string _litros = string.Empty;
    private string _rendimiento = string.Empty;
    private string _nivel = string.Empty;
    private string _mensajeError = string.Empty;

    public ConsumoViewModel()
    {
        CalcularCommand = new Command(Calcular);
    }

    // ----- Entradas (texto, para poder validar vacío / no numérico) -----

    public string Kilometros
    {
        get => _kilometros;
        set { if (SetProperty(ref _kilometros, value)) LimpiarResultado(); }
    }

    public string Litros
    {
        get => _litros;
        set { if (SetProperty(ref _litros, value)) LimpiarResultado(); }
    }

    // ----- Salidas -----

    public string Rendimiento
    {
        get => _rendimiento;
        private set => SetProperty(ref _rendimiento, value);
    }

    public string Nivel
    {
        get => _nivel;
        private set
        {
            if (SetProperty(ref _nivel, value))
                OnPropertyChanged(nameof(TieneResultado));
        }
    }

    public string MensajeError
    {
        get => _mensajeError;
        private set
        {
            if (SetProperty(ref _mensajeError, value))
                OnPropertyChanged(nameof(TieneError));
        }
    }

    public bool TieneResultado => !string.IsNullOrEmpty(Nivel);
    public bool TieneError => !string.IsNullOrEmpty(MensajeError);

    public ICommand CalcularCommand { get; }

    // ----- Lógica -----

    private void Calcular()
    {
        // Evita mostrar un resultado anterior como si fuera el nuevo.
        LimpiarResultado();

        if (!TryLeerPositivo(Kilometros, "Los kilómetros", out var km, out var error) ||
            !TryLeerPositivo(Litros, "Los litros", out var litros, out error))
        {
            MensajeError = error;
            return;
        }

        try
        {
            var modelo = new RendimientoModel(km, litros);
            decimal rendimiento = modelo.CalcularRendimiento();

            // La categoría se decide con el resultado completo...
            Nivel = ObtenerNivel(rendimiento);

            // ...y los dos decimales se aplican solo al mostrarlo.
            Rendimiento = rendimiento.ToString("F2", CultureInfo.InvariantCulture);
        }
        catch (OverflowException)
        {
            // Solo ocurre con cantidades absurdamente grandes/pequeñas.
            LimpiarResultado();
            MensajeError = "Los valores son demasiado grandes o pequeños para calcular el rendimiento.";
        }
    }

    private static bool TryLeerPositivo(string texto, string nombre, out decimal valor, out string error)
    {
        valor = 0m;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(texto))
        {
            error = $"{nombre} están vacíos. Ingresa un número mayor que cero.";
            return false;
        }

        // Acepta tanto "20.5" como "20,5".
        string normalizado = texto.Trim().Replace(',', '.');

        if (!decimal.TryParse(normalizado, EstiloNumerico, CultureInfo.InvariantCulture, out valor))
        {
            error = $"{nombre} no son un número válido. Usa solo dígitos y punto decimal (ej. 20.5).";
            return false;
        }

        // Cubre negativos y cero (así nunca se divide entre cero).
        if (valor <= 0m)
        {
            error = $"{nombre} deben ser mayores que cero.";
            return false;
        }

        return true;
    }

    private static string ObtenerNivel(decimal rendimiento)
    {
        if (rendimiento < 10m) return "Bajo";
        if (rendimiento < 15m) return "Medio";
        return "Alto";
    }

    private void LimpiarResultado()
    {
        Rendimiento = string.Empty;
        Nivel = string.Empty;
        MensajeError = string.Empty;
    }
}
