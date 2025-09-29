namespace ParcialCorte;

public partial class Maestro : ContentPage
{
	public Maestro()
	{
		InitializeComponent();
	}

    private void OnNavegarCalculadora(object sender, EventArgs e)
    {
        IrA(new Calculadora());
    }

    private void OnNavegarPaguemos(object sender, EventArgs e)
    {
        IrA(new Paguemos());
    }

    private void OnNavegarTematica(object sender, EventArgs e)
    {
        IrA(new Tematica());
    }

    private void OnNavegarMateriales(object sender, EventArgs e)
    {
        IrA(new Materiales());
    }
     private void IrA(Page page)
    {
        App._FlyoutPage.Detail.Navigation.PushAsync(page);
        App._FlyoutPage.IsPresented = false;
    }
}
