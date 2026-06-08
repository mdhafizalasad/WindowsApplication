namespace PatientStack
{
    public partial class Form1 : Form
    {
        Stack<string> Patients = new Stack<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text))
            {
                Patients.Push(txtName.Text);

                listBox1.DataSource = null;
                listBox1.DataSource = Patients.ToList();

                txtName.Clear();
                txtName.Focus();
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (Patients.Count > 0)
            {
                string patient = Patients.Pop();

                lblPatient.Text = "Current Patient: " + patient;

                listBox1.DataSource = null;
                listBox1.DataSource = Patients.ToList();
            }
            else
            {
                MessageBox.Show("Stack is Empty!");
            }
        }
    }
}
