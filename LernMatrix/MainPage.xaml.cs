using LernMatrix.Vista;

namespace LernMatrix
{
    public partial class MainPage : ContentPage
    {
        Patron_E_S LernMatrix;
        public MainPage()
        {
            InitializeComponent();
            Patron_set.pass_new_patron += add_New_Patron;
            
        }

        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            var situation = this.Handler.MauiContext.Services.GetService(typeof(Patron_E_S));

            if(situation != null)
            {
                this.LernMatrix = (Patron_E_S)situation;
            }
        }

       private void add_New_Patron(Patron_XY patron)
       {
            Patron_XY nuevo = new Patron_XY(patron);
            Patrones.Children.Add(nuevo);
            LernMatrix.Patrones.Add(nuevo);

            Patron_set.block_Entrys();
       }

        private void calcular(object sender, EventArgs e)
        {
            LernMatrix.calc_MTRX();
            Matriz.Text = LernMatrix.ToString();
        }

        private void reset_Patron(object sender, EventArgs e)
        {
            LernMatrix.Erase();
            Patron_set.allow_Entrys();

            Patrones.Children.Clear();

            Matriz.Text = "";
        }
    }

}
