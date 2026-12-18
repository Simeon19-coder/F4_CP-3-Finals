namespace Stundent_Information_System
{
    public partial class Form1 : Form
    {
      
        private string? selectedId;

        public Form1()
        {
            InitializeComponent();
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            textBox5.TextChanged += textBox5_TextChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                StudentDb.Initialize();
                comboBox2.SelectedIndex = 0;
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the database:\n" + ex.Message, "Database error");
            }
        }

     

        private void LoadStudents()
        {
            dataGridView1.Rows.Clear();
            foreach (var s in StudentDb.GetAll(textBox5.Text.Trim()))
                dataGridView1.Rows.Add(s.Id, s.FullName, s.Course, s.YearLevel, s.Email);
            dataGridView1.ClearSelection();
        }

        private Student ReadForm() => new Student(txtID.Text.Trim(), txtName.Text.Trim(),
            txtCourse.Text.Trim(), comboBox2.Text, txtEmail.Text.Trim());

        private bool ValidateInputs()
        {
            if (txtID.Text.Trim() == "" || txtName.Text.Trim() == "" || txtCourse.Text.Trim() == "")
            {
                MessageBox.Show("Student No., Full Name, and Course are required.");
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedId = null;
            txtID.Clear();
            txtName.Clear();
            txtCourse.Clear();
            txtEmail.Clear();
            comboBox2.SelectedIndex = 0;
            dataGridView1.ClearSelection();
            txtID.Focus();
        }

 
        private void dataGridView1_SelectionChanged(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !dataGridView1.CurrentRow.Selected) return;
            var c = dataGridView1.CurrentRow.Cells;
            selectedId = c[0].Value?.ToString();
            txtID.Text = selectedId;
            txtName.Text = c[1].Value?.ToString();
            txtCourse.Text = c[2].Value?.ToString();
            int idx = comboBox2.FindStringExact(c[3].Value?.ToString() ?? "");
            comboBox2.SelectedIndex = idx >= 0 ? idx : 0;
            txtEmail.Text = c[4].Value?.ToString();
        }

        private void textBox5_TextChanged(object? sender, EventArgs e)
        {
            try { LoadStudents(); }
            catch (Exception ex) { MessageBox.Show("Search failed:\n" + ex.Message); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            var s = ReadForm();
            try
            {
                if (StudentDb.Exists(s.Id))
                {
                    MessageBox.Show("That Student No. already exists.");
                    return;
                }
                StudentDb.Insert(s);
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex) { MessageBox.Show("Add failed:\n" + ex.Message); }
        }

     
        private void button5_Click(object sender, EventArgs e) => ClearFields();

       
        private void button4_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Click a student in the table first.");
                return;
            }

            if (MessageBox.Show("Delete this student?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                StudentDb.Delete(selectedId);
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex) { MessageBox.Show("Delete failed:\n" + ex.Message); }
        }

  
        private void Update_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Click a student in the table first.");
                return;
            }
            if (!ValidateInputs()) return;

            var s = ReadForm();
            try
            {
                if (s.Id != selectedId && StudentDb.Exists(s.Id))
                {
                    MessageBox.Show("That Student No. already exists.");
                    return;
                }
                StudentDb.Update(selectedId, s);
                LoadStudents();
                ClearFields();
                MessageBox.Show("Student updated.");
            }
            catch (Exception ex) { MessageBox.Show("Update failed:\n" + ex.Message); }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_ColumnHeadersDefaultCellStyleChanged(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
