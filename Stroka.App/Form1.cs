using Stroka.Core;

namespace Stroka.App;

public partial class Form1 : Form
{
    public Form1() => InitializeComponent();

    private void btnCount_Click(object sender, EventArgs e)
    {
        if (txtChar.Text.Length != 1)
        {
            MessageBox.Show("Введите ровно один символ.");
            return;
        }
        var s = new Core.Stroka(txtInput.Text);
        lblResult.Text = $"Символ встречается: {s.CountChar(txtChar.Text[0])} раз";
    }

    private void btnReverse_Click(object sender, EventArgs e)
    {
        try
        {
            var s = new Core.Stroka(txtInput.Text);
            lblResult.Text = s.ReverseParts((int)numBorder.Value);
        }
        catch (ArgumentOutOfRangeException)
        {
            MessageBox.Show("Граница вне допустимого диапазона.");
        }
    }

    private void btnVowels_Click(object sender, EventArgs e)
    {
        var s = new Core.Stroka(txtInput.Text);
        lblResult.Text = $"Гласных букв: {s.CountVowels()}";
    }
}