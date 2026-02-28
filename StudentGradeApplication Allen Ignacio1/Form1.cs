using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentGradeApplication_Allen_Ignacio1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            English.KeyPress += AllowDecimalOnly;
            Math.KeyPress += AllowDecimalOnly;
            Science.KeyPress += AllowDecimalOnly;
            Filipino.KeyPress += AllowDecimalOnly;
            History.KeyPress += AllowDecimalOnly;
        }
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void AllowDecimalOnly(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && !txt.Text.Contains("."))
                return;

            if (e.KeyChar == (char)Keys.Back)
                return;

            e.Handled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

        }
        private void Button1_Click(object sender, EventArgs e)
        {

            string Name = Namebox.Text;

            double english = Convert.ToDouble(English.Text);
            double math = Convert.ToDouble(Math.Text);
            double science = Convert.ToDouble(Science.Text);
            double filipino = Convert.ToDouble(Filipino.Text);
            double history = Convert.ToDouble(History.Text);

            double average = (english + math + science + filipino + history) / 5;

            string status = (average >= 75) ? "passed" : "failed";

            Output.Text = $"              The student {status}.\nThe general average of {Name} is {average:F1}.";
        }

    }

}
