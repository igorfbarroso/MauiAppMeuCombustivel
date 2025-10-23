 namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(Etanol.Text);
                double gasolina = Convert.ToDouble(Gasolina.Text);

                string msg = "";
                if (etanol <= (gasolina * 0.7))
                {
                    msg = "O etanol está compensando";
                }
                else
                {
                    msg = "A gasolina está compensando";
                }

                DisplayAlert("Calculado", msg, "Ok");
                
            }
            catch (Exception ex)
            {
                DisplayAlert("Ops!", ex.Message, "Fechar");
            }
        }
    }
}
