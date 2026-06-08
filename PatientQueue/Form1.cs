namespace PatientQueue
{
    public partial class Form1 : Form
    {
        Queue<Patient> Patients = new Queue<Patient>();
        int counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSerial_Click(object sender, EventArgs e)
        {
            counter++;
            Patient p = new Patient() { SrNo = counter, Name = this.txtName.Text };
            Patients.Enqueue(p);
            this.listBox1.DataSource = Patients.Select(p => p.Name + "_" + p.SrNo).ToList();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (Patients.Count > 0)
            {
                Patient p = Patients.Dequeue();

                lblPatient.Text = "Current Patient: " + p.Name +
                                  " (Serial: " + p.SrNo + ")";

                listBox1.DataSource = null;
                listBox1.DataSource = Patients
                    .Select(x => x.Name + "_" + x.SrNo)
                    .ToList();
            }
            else
            {
                MessageBox.Show("No Patient in Queue!");
            }
        }
    }
}
