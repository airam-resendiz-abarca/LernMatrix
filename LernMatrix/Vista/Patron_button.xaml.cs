namespace LernMatrix.Vista;

public partial class Patron_button : ContentView
{
    public delegate void Patron_pass(Patron_XY patron);
    public Patron_pass pass_new_patron;

	public Patron_button()
	{
		InitializeComponent();
	}
	

    private void text_Edit(object sender, TextChangedEventArgs e)
    {
        
        Size_x.TextChanged -= text_Edit;
        Size_y.TextChanged -= text_Edit;

        if (sender == Size_x)
        {
            int size;
            try
            {
                if (Size_x.Text.Replace(" ", "") != "")
                {
                    size = int.Parse(Size_x.Text);
                    Patron_set.Vector_x.Size = size;
                }
            }
            catch
            {
                Size_x.Text = Patron_set.Vector_x.Size.ToString();
            }
        }
        else
        {
            int size;
            try
            {
                if (Size_y.Text.Replace(" ", "") != "")
                {
                    size = int.Parse(Size_y.Text);
                    Patron_set.Vector_y.Size = size;
                }
            }
            catch
            {
                Size_y.Text = Patron_set.Vector_y.Size.ToString();
            }
        }

        Size_x.TextChanged += text_Edit;
        Size_y.TextChanged += text_Edit;
    }

    void pasar_Patron(object sender, EventArgs e)
    {
        if(pass_new_patron.Target != null)
        {
            
            pass_new_patron.Invoke(Patron_set);
        }
    }

    public void allow_Entrys()
    {
        Size_x.IsReadOnly = false;
        Size_y.IsReadOnly = false;
    }

    public void block_Entrys()
    {
        Size_x.IsReadOnly = true;
        Size_y.IsReadOnly = true;
    }



}