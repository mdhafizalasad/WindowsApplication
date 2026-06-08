namespace QueuePat
{
    public partial class Form1 : Form
    {
        Queue<int> serials = new Queue<int>();
        int counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnserial_Click(object sender, EventArgs e)
        {
            counter++;
            serials.Enqueue(counter);
            this.listBox1.DataSource = serials.ToList();
        }
        //DRY - Do not repeat yourself
        private void btncnt1_Click(object sender, EventArgs e)
        {
            Patientcall(txtcnt1,this.btncnt1.Text);

        }

        private void Patientcall(TextBox txt, string btntext)
        {
            if (serials.Count > 0)
            {
                int srno = serials.Peek();
                txt.Text = srno.ToString();
                serials.Dequeue();
                this.lblmsg.Text = $"{srno} go to counter {btntext}";
                this.listBox1.DataSource = serials.ToList();
            }
            else
            {
                this.lblmsg.Text = "No more patient today.";
            }
        }

        private void btnctn2_Click(object sender, EventArgs e)
        {
            //int srno = serials.Peek();
            //this.txtcnt2.Text = srno.ToString();
            //serials.Dequeue();
            //this.lblmsg.Text = $"{srno} go to counter 2";
            //this.listBox1.DataSource = serials.ToList();
            Patientcall(txtcnt2,this.btnctn2.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //int srno = serials.Peek();
            //this.txtcnt3.Text = srno.ToString();
            //serials.Dequeue();
            //this.lblmsg.Text = $"{srno} go to counter 3";
            //this.listBox1.DataSource = serials.ToList();
            Patientcall(txtcnt3, this.btncnt3.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //int srno = serials.Peek();
            //this.txtcnt4.Text = srno.ToString();
            //serials.Dequeue();
            //this.lblmsg.Text = $"{srno} go to counter 4";
            //this.listBox1.DataSource = serials.ToList();
            Patientcall(txtcnt4, this.btncnt4.Text);
        }
    }
}
