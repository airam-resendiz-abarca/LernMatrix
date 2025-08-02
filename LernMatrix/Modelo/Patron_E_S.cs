using LernMatrix.Vista;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LernMatrix
{
    class Patron_E_S
    {

        private int[,] matriz_Pesos;
        private List<Patron_XY> patrones;

        public int X_Size {
            get {
                if(patrones.Count > 0)
                {
                    return patrones[0].Vector_x.Vector.Length;
                }
                else
                {
                    return 0;
                }
            }
        }
        public int Y_Size{
            get {
                if (patrones.Count > 0)
                {
                    return patrones[0].Vector_y.Vector.Length;
                }
                else
                {
                    return 0;
                }
            }
            }

        public List<Patron_XY> Patrones
        {
            get { return patrones; }
            set { patrones = value; }
        }

        private int eps;

        public Patron_E_S()
        {
            patrones = new List<Patron_XY>();
            eps = 1;
        }

        public Patron_E_S(List<Patron_XY> patrones_in)
        {
            patrones = patrones_in;
            eps = 1;
        }

        public void calc_MTRX()
        {
            int x = patrones[0].Vector_x.Size;
            int y = patrones[0].Vector_y.Size;

            matriz_Pesos = new int[x,y];
            clear_MTRX();
            foreach(Patron_XY patron in patrones)
            {
                for(int i = 0; i< x; i++)
                {
                    for(int j = 0; j < y; j++)
                    {
                        if (patron.Vector_y.Vector[j])
                        {
                            if (patron.Vector_x.Vector[i])
                            {
                                matriz_Pesos[i, j] += eps;
                            }
                            else
                            {
                                matriz_Pesos[i, j] -= eps;
                            }
                        }
                        
                        
                    }
                }
            }
        }

        private void clear_MTRX()
        {
            int x = X_Size;
            int y = Y_Size;

            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    matriz_Pesos[i, j] = 0;
                }
            }
        }

        public void Erase()
        {
            patrones.Clear();
        }

        public override string  ToString()
        {
            int x = X_Size;
            int y = Y_Size;

            string matrx = "";

            for (int i = 0; i < y; i++)
            {
                for (int j = 0; j < x; j++)
                {
                    matrx += "\t";
                    matrx += matriz_Pesos[j, i].ToString();
                }
                matrx += "\n";
            }

            return matrx;
        } 

        public bool[] get_Patron(bool[] patron)
        {
            int[] patron_sal = new int[this.Y_Size];
            if (patron.Length == this.X_Size)
            {
                for(int i = 0; i < Y_Size; i++)
                {
                    int aux = 0;
                    for(int j = 0; j < X_Size; j++)
                    {
                        if (patron[j])
                        {
                            aux += matriz_Pesos[j, i];
                        }
                        
                    }
                    patron_sal[i] = aux;
                }
            }

            return to_Bool(patron_sal);
        }

        private bool[] to_Bool(int[] patron)
        {
            int max = get_Max(patron);
            
            bool[] boleano = new bool[patron.Length];

            for(int  i = 0; i < patron.Length; i++)
            {
                if (patron[i] == max)
                {
                    boleano[i] = true;
                }
                else
                {
                    boleano[i] = false;
                }
            }

            return boleano;

        }

        private int get_Max(int[] patron)
        {
            int max = 0;

            for (int i = 0; i < patron.Length; i++)
            {
                if (patron[i] > max)
                {
                    max = patron[i];
                }
            }

            return max;
        }

    }

    
}
