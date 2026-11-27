using System;
using System.Windows.Forms;

namespace Encryption_Project
{
    public partial class Form1 : Form
    {
        string captleLitters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string smallLitters = "abcdefghijklmnopqrstuvwxyz";
        string Plain = "";
        int key;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cBox.SelectedIndex = 0;
        }
        private void txtplainText_TextChanged(object sender, EventArgs e)
        {

            Plain = txtplainText.Text;
            key = int.Parse(txtKey.Text);
            txtcipherText.Text = "";

            if (cBox.SelectedIndex == 0)
            {
                caeserFunction();

            }
            else if (cBox.SelectedIndex == 1)
            {
                ROTfunction();
                txtKey.Visible = false;
            }
            else
            {
                attbashFunction();
            }
        }

        private void cBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtplainText.Text = "";
            txtcipherText.Text = "";

            if (cBox.SelectedIndex == 0)
            {
                txtKey.Visible = true;
                label3.Visible = true;

            }
            else
            {
                txtKey.Visible = false;
                label3.Visible = false;
            }
        }

        private void txtplainText_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !(e.KeyChar == (char)Keys.Space))
            {
                e.Handled = true;
            }
        }
        void caeserFunction()
        {
            foreach (char item in Plain)
            {
                int asciiCode = (int)item;
                if (asciiCode >= 65 && asciiCode <= 90)
                    txtcipherText.Text += captleLitters[(captleLitters.IndexOf((char)item) + key) % 26];
                else if (asciiCode >= 97 && asciiCode <= 122)
                    txtcipherText.Text += smallLitters[(smallLitters.IndexOf((char)item) + key) % 26];
                else
                    txtcipherText.Text += " ";

            }
        }
        void ROTfunction()
        {
            foreach (char item in Plain)
            {
                int asciiCode = (int)item;
                if (asciiCode >= 65 && asciiCode <= 90)
                    txtcipherText.Text += captleLitters[(captleLitters.IndexOf((char)item) + 13) % 26];
                else if (asciiCode >= 97 && asciiCode <= 122)
                    txtcipherText.Text += smallLitters[(smallLitters.IndexOf((char)item) + 13) % 26];
                else
                    txtcipherText.Text += " ";
            }
        }
        void attbashFunction()
        {
            foreach (char item in Plain)
            {
                int asciiCode = (int)item;
                if (asciiCode >= 65 && asciiCode <= 90)
                    txtcipherText.Text += captleLitters[(25 - captleLitters.IndexOf((char)item))];
                else if (asciiCode >= 97 && asciiCode <= 122)
                    txtcipherText.Text += smallLitters[(25 - smallLitters.IndexOf((char)item))];
                else
                    txtcipherText.Text += " ";
            }
        }

        private void txtKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
