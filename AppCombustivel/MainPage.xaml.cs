namespace AppCombustivel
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
                double etanol = Convert.ToDouble(txt_gasolina.Text);
                double gasolina = Convert.ToDouble(txt_etanol.Text);

                string msg = "";

                if (etanol <= (gasolina * 0.7))
                {
                    msg = "Abasteça com Etanol";
                } else
                {
                    msg = "Abasteça com Gasolina";
                }
                DisplayAlertAsync("Resultado", msg, "OK");
            }
            
            catch (Exception ex)
            {
                DisplayAlertAsync("Ops", ex.Message, "Fechar" );
            }
        }
    }
}
