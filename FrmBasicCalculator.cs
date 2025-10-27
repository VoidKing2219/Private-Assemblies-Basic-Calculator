using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    public partial class FrmBasicCalculator: Form
    {
        public FrmBasicCalculator()
        {
            InitializeComponent();
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            float num1 = float.Parse(txtNum1.Text);
            float num2 = float.Parse(txtNum2.Text);
            float percent = (num1 / num2) * 100f;
            lblTotal.Text = percent.ToString() + "%";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            lblTotal.Text = string.Empty;
            cmbOperator.SelectedIndex = -1;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            float num1 = float.Parse(txtNum1.Text);
            float num2 = float.Parse(txtNum2.Text);
            string op = cmbOperator.SelectedItem.ToString();
            float result;

            switch (op)
            {
                case "+":
                    result = BasicComputation.Addition(num1, num2);
                    lblTotal.Text = result.ToString();
                    break;
                case "-":
                    result = BasicComputation.Subtraction(num1, num2);
                    lblTotal.Text = result.ToString();
                    break;
                case "*":
                    result = BasicComputation.Multiplication(num1, num2);
                    lblTotal.Text = result.ToString();
                    break;
                case "/":
                    result = BasicComputation.Division(num1, num2);
                    lblTotal.Text = result.ToString();
                    break;
                default:
                    MessageBox.Show("Unknown operator selected.");
                    return;
            }
        }

        private void FrmBasicCalculator_Load(object sender, EventArgs e)
        {
            cmbOperator.Items.AddRange(new string[] { "+", "-", "*", "/" });
        }
    }
}
