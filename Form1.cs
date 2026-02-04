using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Undo_Redo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int x = 0, y = 0;
            for(int i = 0; i < 100; i++)
            {
                if(i % 10 == 0 && i != 0)
                {
                    x = 0;
                    y += 50;
                }
                Button button = new Button();
                button.Text = "";
                button.Location = new Point(x, y);
                button.Size = new Size(50, 50);
                button.Click += HendlajKlik;
                button.Name = i.ToString(); ;

                x += 50;
                this.Controls.Add(button);
            }
        }

        public void HendlajKlik(object sender, EventArgs e)
        {
            Button button = sender as Button;
            MessageBox.Show("Kliknuo si " + button.Name + ". button.");
        }
    }
}
