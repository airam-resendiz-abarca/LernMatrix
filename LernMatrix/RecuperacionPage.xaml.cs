using LernMatrix.Vista;

namespace LernMatrix;

public partial class RecuperacionPage : ContentPage
{
    Patron_E_S LernMatrix;

    private Vector_Buttons patron_rec;
    private Vector_Buttons patron_fin;
    public RecuperacionPage()
	{
		InitializeComponent();

        patron_rec = new Vector_Buttons();
        patron_fin = new Vector_Buttons();
        
	}

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        var situation = this.Handler.MauiContext.Services.GetService(typeof(Patron_E_S));

        if (situation != null)
        {
            this.LernMatrix = (Patron_E_S)situation;

            patron_rec.Size = this.LernMatrix.X_Size;
            patron_fin.Size = this.LernMatrix.Y_Size;

            Matriz.Text = this.LernMatrix.ToString();

            frame_rec.Content = patron_rec;
            frame_fin.Content = patron_fin;

            foreach (Patron_XY vector_xy in this.LernMatrix.Patrones)
            {
                Patron_XY pat = new Patron_XY(vector_xy);
                Rec_Patr.Children.Add(pat.Vector_y);
            }
        }
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        var situation = this.Handler.MauiContext.Services.GetService(typeof(Patron_E_S));

        if (situation != null)
        {
            this.LernMatrix = (Patron_E_S)situation;

            patron_rec.Size = this.LernMatrix.X_Size;
            patron_fin.Size = this.LernMatrix.Y_Size;

            Matriz.Text = this.LernMatrix.ToString();

            frame_rec.Content = patron_rec;
            frame_fin.Content = patron_fin;
            patron_rec.Set_Patron += get_Patron;

        }
    }

    public void get_Patron()
    {
        patron_fin = new Vista.Vector_Buttons(
            this.LernMatrix.get_Patron(
                patron_rec.Vector
                ));

        frame_fin.Content = patron_fin;
    }
}