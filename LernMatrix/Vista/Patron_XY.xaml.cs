namespace LernMatrix.Vista;

public partial class Patron_XY : ContentView
{
    private Vector_Buttons vector_x;
    private Vector_Buttons vector_y;
    public Vector_Buttons Vector_x
    {
        get { return vector_x; }
    }

    public Vector_Buttons Vector_y
    {
        get { return vector_y; }
    }


    public Patron_XY()
	{
		InitializeComponent();
        vector_x = new Vector_Buttons();
        vector_y = new Vector_Buttons();

        put_Vectors();
    }

    public Patron_XY(Patron_XY patron)
    {
        InitializeComponent();

        this.vector_x = new Vector_Buttons((bool[]) patron.Vector_x.Vector.Clone()); 
        this.vector_y = new Vector_Buttons((bool[]) patron.Vector_y.Vector.Clone());

        put_Vectors();
    }

    private void put_Vectors()
    {
        Center.Add(this.vector_x, 0, 1);
        Center.Add(this.vector_y, 1, 1);
    }
    
}