using System.Drawing;
using System.Windows.Forms;

public class ColorCommand : ICommand
{
    Color oldColor, newColor;
    Button button;

    public ColorCommand(Button button, Color color)
    {
        this.button = button;
        oldColor = button.BackColor;
        newColor = color;
    }

    public void Execute()
    {
        button.BackColor = newColor;
    }

    public void Undo()
    {
        button.BackColor = oldColor;
    }
}