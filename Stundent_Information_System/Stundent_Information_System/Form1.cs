namespace Stundent_Information_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_ColumnHeadersDefaultCellStyleChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Trim() == "" || txtName.Text.Trim() == "" || txtCourse.Text.Trim() == "")
            {
                MessageBox.Show("Student No., Full Name, and Course are required.");
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == txtID.Text.Trim())
                {
                    MessageBox.Show("That Student No. already exists.");
                    return;
                }
            }

            dataGridView1.Rows.Add(txtID.Text.Trim(), txtName.Text.Trim(),
                txtCourse.Text.Trim(), comboBox2.Text, txtEmail.Text.Trim());

            button5.PerformClick();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtCourse.Clear();
            txtEmail.Clear();
            comboBox2.SelectedIndex = 0;
            dataGridView1.ClearSelection();
            txtID.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Click a student in the table first.");
                return;
            }

            if (MessageBox.Show("Delete this student?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                button5.PerformClick();
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Click a student in the table first.");
                return;
            }

            if (MessageBox.Show("Delete this student?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                button5.PerformClick();
            }
        }
    }
}
