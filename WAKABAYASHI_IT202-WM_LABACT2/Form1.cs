using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WAKABAYASHI_IT202_WM_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            double number1, number2, number3, number4, number5;
            double.TryParse(textBox1.Text, out number1);
            double.TryParse(textBox2.Text, out number2);
            double.TryParse(textBox3.Text, out number3);
            double.TryParse(textBox4.Text, out number4);
            double.TryParse(textBox5.Text, out number5);

            double AbsoluteValue1 = Math.Abs(number1);
            double AbsoluteValue2 = Math.Abs(number2);
            double AbsoluteValue3 = Math.Abs(number3);
            double AbsoluteValue4 = Math.Abs(number4);
            double AbsoluteValue5 = Math.Abs(number5);

            double SqrtValue1 = Math.Round(Math.Sqrt(number1), 2);
            double SqrtValue2 = Math.Round(Math.Sqrt(number2), 2);
            double SqrtValue3 = Math.Round(Math.Sqrt(number3), 2);
            double SqrtValue4 = Math.Round(Math.Sqrt(number4), 2);
            double SqrtValue5 = Math.Round(Math.Sqrt(number5), 2);

            double FloorValue1 = Math.Floor(number1);
            double FloorValue2 = Math.Floor(number2);
            double FloorValue3 = Math.Floor(number3);
            double FloorValue4 = Math.Floor(number4);
            double FloorValue5 = Math.Floor(number5);

            double MaximumValue = Math.Max(Math.Max(Math.Max(Math.Max(number1, number2), number3), number4), number5);
            double MinimumValue = Math.Min(Math.Min(Math.Min(Math.Min(number1, number2), number3), number4), number5);

            lblResult.Text =
                "Absolute Value: " + AbsoluteValue1 + AbsoluteValue2 + AbsoluteValue3 + AbsoluteValue4 + AbsoluteValue5 +
                "\nSquare Root Value: " + SqrtValue1 + SqrtValue2 + SqrtValue3 + SqrtValue4 + SqrtValue5 +
                "\nFloor Value: " + FloorValue1 + FloorValue2 + FloorValue3 + FloorValue4 + FloorValue5 +
                "\nMaximum Value: " + MaximumValue +
                "\nMinimum Value: " + MinimumValue;
        }
        
        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
