using System.Globalization;

namespace HotelApp.Views;

public partial class CalculoDiariaPage : ContentPage
{
    private int _adults = 1;
    private int _children = 0;
    private List<SuiteOption> _suites = new();

    public CalculoDiariaPage()
    {
        InitializeComponent();
        InitializeData();
        HookEvents();
        UpdateUI();
    }

    private void InitializeData()
    {
        // Exemplos de suítes com preços base por diária
        _suites = new List<SuiteOption>
        {
            new SuiteOption("Standard", 200m, maxAdults: 2, maxChildren: 2),
            new SuiteOption("Luxo", 350m, maxAdults: 3, maxChildren: 3),
            new SuiteOption("Master", 500m, maxAdults: 4, maxChildren: 4)
        };

        SuitePicker.ItemsSource = _suites;
        SuitePicker.ItemDisplayBinding = new Binding(nameof(SuiteOption.Name));

        // Datas padrão
        CheckInPicker.Date = DateTime.Today;
        CheckOutPicker.Date = DateTime.Today.AddDays(1);
    }

    private void HookEvents()
    {
        SuitePicker.SelectedIndexChanged += (_, __) => Recalculate();
        CheckInPicker.DateSelected += (_, __) => Recalculate();
        CheckOutPicker.DateSelected += (_, __) => Recalculate();
    }

    private void UpdateUI()
    {
        AdultsValueLabel.Text = _adults.ToString();
        ChildrenValueLabel.Text = _children.ToString();
        Recalculate();
    }

    private void OnAdultsPlus(object sender, EventArgs e)
    {
        _adults = Math.Min(_adults + 1, 10);
        UpdateUI();
    }

    private void OnAdultsMinus(object sender, EventArgs e)
    {
        _adults = Math.Max(_adults - 1, 1);
        UpdateUI();
    }

    private void OnChildrenPlus(object sender, EventArgs e)
    {
        _children = Math.Min(_children + 1, 10);
        UpdateUI();
    }

    private void OnChildrenMinus(object sender, EventArgs e)
    {
        _children = Math.Max(_children - 1, 0);
        UpdateUI();
    }

    private void Recalculate()
    {
        var nights = Math.Max(1, (CheckOutPicker.Date - CheckInPicker.Date).Days);
        var culture = new CultureInfo("pt-BR");

        if (SuitePicker.SelectedItem is not SuiteOption suite)
        {
            SummaryLabel.Text = $"Adultos: {_adults} | Crianças: {_children} | Diárias: {nights}\nSelecione uma suíte.";
            TotalLabel.Text = "Total: R$ 0,00";
            ReserveButton.IsEnabled = false;
            return;
        }

        // Regras de capacidade simples (ajuste conforme sua política)
        var capacityOk = _adults <= suite.MaxAdults && _children <= suite.MaxChildren;
        if (!capacityOk)
        {
            SummaryLabel.Text =
                $"Adultos: {_adults} | Crianças: {_children} | Diárias: {nights}\n" +
                $"Capacidade excedida para a suíte {suite.Name} (até {suite.MaxAdults} adultos e {suite.MaxChildren} crianças).";
            TotalLabel.Text = "Total: R$ 0,00";
            ReserveButton.IsEnabled = false;
            return;
        }

        // Política de preços exemplo:
        // - Base: suite.BaseRate por diária
        // - Crianças: 50% da diária por criança
        // - Adultos extras acima de 2: +20% da diária por adulto extra
        var daily = suite.BaseRate;
        var childrenCharge = daily * 0.5m * _children;
        var extraAdults = Math.Max(0, _adults - 2);
        var extraAdultsCharge = daily * 0.2m * extraAdults;

        var dailyTotal = daily + childrenCharge + extraAdultsCharge;
        var total = dailyTotal * nights;

        SummaryLabel.Text =
            $"Suíte: {suite.Name}\n" +
            $"Adultos: {_adults} | Crianças: {_children} | Diárias: {nights}\n" +
            $"Diária base: {daily.ToString("C", culture)} | " +
            $"Adicional crianças: {(childrenCharge).ToString("C", culture)} | " +
            $"Adicional adultos: {(extraAdultsCharge).ToString("C", culture)}";

        TotalLabel.Text = $"Total: {total.ToString("C", culture)}";
        ReserveButton.IsEnabled = true;
    }

    private async void OnReserve(object sender, EventArgs e)
    {
        await DisplayAlert("Reserva", "Sua reserva foi registrada (exemplo).", "OK");
    }
}

public class SuiteOption
{
    public string Name { get; }
    public decimal BaseRate { get; }
    public int MaxAdults { get; }
    public int MaxChildren { get; }

    public SuiteOption(string name, decimal baseRate, int maxAdults, int maxChildren)
    {
        Name = name;
        BaseRate = baseRate;
        MaxAdults = maxAdults;
        MaxChildren = maxChildren;
    }

    public override string ToString() => Name;
}
