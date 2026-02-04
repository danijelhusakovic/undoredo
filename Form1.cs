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
        Color color;
        Stack<ICommand> undoStack = new Stack<ICommand>();
        Stack<ICommand> redoStack = new Stack<ICommand>();

        public Form1()
        {
            color = Color.Blue;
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
                button.BackColor = Color.White;

                x += 50;
                this.Controls.Add(button);
            }
        }

        public void HendlajKlik(object sender, EventArgs e)
        {
            Button button = sender as Button;
            ColorCommand colorCommand = new ColorCommand(button, color);
            colorCommand.Execute();
            undoStack.Push(colorCommand);
            redoStack.Clear();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            ICommand command = null;
            if (undoStack.Count > 0)
            { 
                command = undoStack.Pop();
            }

            if(command != null)
            {
                command.Undo();
                redoStack.Push(command);
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (redoStack.Count <= 0) return;

            ICommand redoCommand = redoStack.Pop();
            if (redoCommand == null) return;

            redoCommand.Execute();
            undoStack.Push(redoCommand);
        }

        private void btnColorPicker_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            DialogResult dialogResult = colorDialog.ShowDialog();
            if(dialogResult == DialogResult.OK)
            {
                color = colorDialog.Color;
            }
        }
    }
}
