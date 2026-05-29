using System;
using System.Windows.Forms;

namespace A_11328318A_HW8
{
    public partial class Form1 : Form
    {
        
        int[] target = new int[4]; 
        int tries = 0;             

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            btnEnter.Enabled = false;
            btnAnswer.Enabled = false;
        }

        
        private void btnStart_Click(object sender, EventArgs e)
        {
            Random rd = new Random();
           
            for (int i = 0; i < 4; i++)
            {
                int temp = rd.Next(0, 10);
                bool exists = false;
                for (int j = 0; j < i; j++)
                {
                    if (target[j] == temp) exists = true;
                }
                if (exists) { i--; } 
                else { target[i] = temp; }
            }

           
            tries = 0;
            txtHistory.Clear();
            txtInput.Clear();
            btnEnter.Enabled = true;
            btnAnswer.Enabled = true;
            btnStart.Enabled = false; 
        }

        
        private void btnEnter_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            if (input.Length != 4) return; 

            tries++;
            int A = 0;
            int B = 0;

           
            int[] guess = new int[4];
            for (int i = 0; i < 4; i++)
            {
                guess[i] = input[i] - '0';
            }

            
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (guess[i] == target[j])
                    {
                        if (i == j) A++; 
                        else B++;        
                    }
                }
            }

            
            string resultLine = "The result of #" + tries + " try " + input + " is : " + A + "A" + B + "B\r\n";
            txtHistory.AppendText(resultLine);

            
            if (A == 4)
            {
                txtHistory.AppendText("Congratulations !! " + input + " is the Answer.\r\n");
                btnStart.Enabled = true;
                btnEnter.Enabled = false;
                btnAnswer.Enabled = false;
            }
            txtInput.Clear();
            txtInput.Focus();
        }

        
        private void btnAnswer_Click(object sender, EventArgs e)
        {
           
            DialogResult result = MessageBox.Show("Showing answer means you lose the game !!", "Warning", MessageBoxButtons.OKCancel);

            if (result == DialogResult.OK)
            {
                
                string secret = "";
                foreach (int n in target) secret += n.ToString();

               
                txtHistory.AppendText("The Answer is " + secret + "\r\n");

                
                btnStart.Enabled = true;
                btnEnter.Enabled = false;
                btnAnswer.Enabled = false;
            }
        }

        
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtOutput_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}