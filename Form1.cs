using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JKJsouzou
{
   
    public partial class Form1 : Form
    {
        Label[,] lblpuzzle = new Label[8, 8];
        int[,] puzzle = new int[8,8];
        int[,] color = new int[8, 8];

        bool clickcheck = false;
        
        public Form1()
        {
            InitializeComponent();
            Random rand = new Random();
            int score = 0;

            for(int i = 0; i < color.GetLength(0); i++)
            {
                for(int j = 0; j < color.GetLength(1); j++)
                {
                    color[i, j] = rand.Next(5);
                }
            }

            for(int i = 0; i < lblpuzzle.GetLength(0); i++)
            {
                for(int j = 0; j < lblpuzzle.GetLength(1); j++)
                {
                    lblpuzzle[i, j] = new Label();
                    lblpuzzle[i, j].Left = 60 + 60 * j;
                    lblpuzzle[i, j].Top = 60 + 60 * i;
                    lblpuzzle[i, j].Width = 60;
                    lblpuzzle[i, j].Height = 60;
                    lblpuzzle[i, j].BorderStyle = BorderStyle.FixedSingle;
                    
                    lblpuzzle[i, j].TextAlign = ContentAlignment.MiddleCenter;

                    if(color[i,j] == 0)
                    {
                        lblpuzzle[i, j].BackColor = Color.Red;
                    }
                    else if (color[i, j] == 1)
                    {
                        lblpuzzle[i, j].BackColor = Color.Blue;
                    }
                    else if (color[i, j] == 2)
                    {
                        lblpuzzle[i, j].BackColor = Color.Green;
                    }
                    else if (color[i, j] == 3)
                    {
                        lblpuzzle[i, j].BackColor = Color.Yellow;
                    }
                    else if (color[i, j] == 4)
                    {
                        lblpuzzle[i, j].BackColor = Color.Violet;
                    }
                    lblpuzzle[i, j].Click += lblpuzzle_Click;
                    Controls.Add(lblpuzzle[i, j]);
                }
            }
            
        }

        private void lblpuzzle_Click(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
            for (int i = 0; i < lblpuzzle.GetLength(0); i++)
            {
                for (int j = 0; j < lblpuzzle.GetLength(1); j++)
                {
                    if (sender.Equals(lblpuzzle[i, j]) && (i != 7 && j!=7))
                    {

                        Color UL = lblpuzzle[i,j].BackColor;
                        Color UR = lblpuzzle[i, j+1].BackColor;
                        Color DL = lblpuzzle[i+1, j].BackColor;
                        Color DR = lblpuzzle[i+1, j+1].BackColor;


                        lblpuzzle[i, j].BackColor = DL;
                        lblpuzzle[i, j+1].BackColor = UL;
                        lblpuzzle[i+1, j+1].BackColor = UR;
                        lblpuzzle[i+1, j].BackColor = DR;

                        clickcheck = true;
                        ColorExchange(i, j);

                    }
                }
            }
        }

        void ColorExchange(int i,int j)
        {
            int colorUL = color[i, j];
            int colorUR = color[i, j + 1];
            int colorDR = color[i + 1, j + 1];
            int colorDL = color[i + 1, j];

            color[i, j] = colorDL;
            color[i, j+1] = colorUL;
            color[i+1, j+1] = colorUR;
            color[i+1, j] = colorDR;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for(int i = 0; i < color.GetLength(0); i++)
            {
                for(int j = 0; j < 6; j++)
                {
                    if((color[i,j] == color[i, j + 1]) && (color[i,j+1] == color[i,j+2]))
                    {
                        lblpuzzle[i, j].Dispose();
                        lblpuzzle[i, j+1].Dispose();
                        lblpuzzle[i, j + 2].Dispose();
                    }
                }
            }

            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < color.GetLength(0); j++)
                {
                    if ((color[i, j] == color[i+1, j]) && (color[i+1, j] == color[i+2, j]) && clickcheck == true)
                    {
                        lblpuzzle[i, j].Dispose();
                        lblpuzzle[i+1, j].Dispose();
                        lblpuzzle[i+2, j].Dispose();
                    }
                }
            }
        }
    }
}
