namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()=>InitializeComponent();
	

	void OnOrdenar(object sender,EventArgs e)
	{
		string tamano="Mediana";
		int total=120;
		string nombre = txtNombre.Text;

		if(rdbChica.IsChecked)
		{
			tamano="Chica";
			total=80;
		}
		else if(rdbMediana.IsChecked)
		{
			tamano="Mediana";
			total=150;
		}
		else
		{
			tamano="Grande";
			total=200;
		}

		var extras = new List<string>();

    if(chkJamon.IsChecked) extras.Add("Jamon");
    if(chkPepperoni.IsChecked) extras.Add("Pepperoni");
    if(chkChampinones.IsChecked) extras.Add("Champiñones");
	if(chkQueso.IsChecked) extras.Add("Queso");
	if(chkPina.IsChecked) extras.Add("Piña");
	if(chkJalapeno.IsChecked) extras.Add("Jalapeño");
	string ingredientes = string.Join(", ", extras);

    total += extras.Count * 10;

    string entrega = pckEntrega.SelectedItem?.ToString() ?? "";

    if(entrega == "Domicilio")
    {
        total += 30;
    }

    lblResumen.Text = $"Cliente: {nombre}\n" +
                  $"Orden: Pizza {tamano}\n" +
                  $"Ingredientes: {ingredientes}\n" +
                  $"Entrega: {entrega}\n" +
                  $"Total: ${total}";
}
void OnLimpiar(object sender, EventArgs e)
	{
		txtNombre.Text="";

		rdbChica.IsChecked = false;
		rdbMediana.IsChecked=false;
		rdbGrande.IsChecked=false;
		
		chkJamon.IsChecked=false;
		chkPepperoni.IsChecked=false;
		chkChampinones.IsChecked=false;
		chkQueso.IsChecked=false;
		chkPina.IsChecked=false;
		chkJalapeno.IsChecked=false;

		pckEntrega.SelectedItem=null;

		lblResumen.Text="";
	}
	}
