namespace LernMatrix.Vista;

public partial class Vector_Buttons : ContentView
{
    private bool can_toogle;

    private bool[] vector;
    public bool[] Vector { get { return vector; } }

    private int size;
    public int Size
    {
        get { return size; }
        set
        {
            size = value;
            init_interface();
            vector = new bool[size];
        }
    }

    public delegate void set_Patron();
    public set_Patron Set_Patron { get; set; }

    public Vector_Buttons(bool[] vector)
	{
		InitializeComponent();

        Size = vector.Length;
        this.vector = vector;

        init_interface();

        fill_buttons();

        can_toogle = false;
    }

    public Vector_Buttons()
    {
        InitializeComponent();

        Size = 3;

        init_interface();

        can_toogle = true;
    }

    private void init_interface()
    {
        Patron.Children.Clear();
        for (int i = 0; i < size; i++)
        {
            Button new_Boton = new Button
            {
                BackgroundColor = Colors.Black,
                CommandParameter = 1,
                Margin = new Thickness(0, 5),
                HorizontalOptions = new LayoutOptions(LayoutAlignment.Center, false),
            };

            new_Boton.Clicked += toogleButtonState;
            Patron.Children.Add(new_Boton);
        }

    }

    private void toogleButtonState(object sender, EventArgs e)
    {
        if (!can_toogle) { return; }
        Button boton = (Button)sender;

        if (boton.BackgroundColor == Colors.Black)
        {
            boton.BackgroundColor = Colors.GreenYellow;
        }
        else
        {
            boton.BackgroundColor = Colors.Black;
        }

        fill_vector();

        if(Set_Patron != null)
        {
            Set_Patron.Invoke();
        }
    }

    private void fill_vector()
    {
        int aux = 0;
        foreach (Button boton in Patron)
        {
            if (boton.BackgroundColor == Colors.GreenYellow)
            {
                vector[aux] = true;
            }
            else
            {
                vector[aux] = false;
            }
            aux++;
        }
        
    }

    private void fill_buttons()
    {
        int aux = 0;
        foreach (Button boton in Patron)
        {
            if (vector[aux])
            {
                boton.BackgroundColor = Colors.GreenYellow;
            }
            aux++;
        }
        
    }


}