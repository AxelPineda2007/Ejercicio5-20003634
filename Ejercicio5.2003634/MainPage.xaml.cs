namespace Ejercicio5._2003634
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularClicked(object sender, EventArgs e)
        {
            // Validar que se ingresen números válidos en ambos campos
            if (double.TryParse(txtBase.Text, out double baseRectangulo) &&
                double.TryParse(txtAltura.Text, out double alturaRectangulo))
            {
                // Validar que los valores sean mayores a cero
                if (baseRectangulo > 0 && alturaRectangulo > 0)
                {
                    double perimetro = 2 * (baseRectangulo + alturaRectangulo);
                    double superficie = baseRectangulo * alturaRectangulo;

                    lblResultado.Text = $"Perímetro: {perimetro:F2}\nSuperficie (Área): {superficie:F2}";
                }
                else
                {
                    lblResultado.Text = "La base y la altura deben ser valores mayores a cero.";
                }
            }
            else
            {
                lblResultado.Text = "Por favor, ingrese valores numéricos válidos.";
            }
        }
    }
}
