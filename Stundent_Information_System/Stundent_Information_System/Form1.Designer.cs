namespace Stundent_Information_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            comboBox2 = new ComboBox();
            button5 = new Button();
            button4 = new Button();
            Update = new Button();
            button2 = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtCourse = new TextBox();
            txtID = new TextBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            Couse = new DataGridViewTextBoxColumn();
            YearLevel = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            label7 = new Label();
            textBox5 = new TextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Banner", 16.1999989F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.InfoText;
            label1.Location = new Point(15, 19);
            label1.Name = "label1";
            label1.Size = new Size(326, 39);
            label1.TabIndex = 0;
            label1.Text = "Student Information System";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Pink;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1340, 74);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.AntiqueWhite;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(Update);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtName);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(txtCourse);
            panel2.Controls.Add(txtID);
            panel2.Location = new Point(31, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(403, 545);
            panel2.TabIndex = 2;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "1", "2", "3", "4" });
            comboBox2.Location = new Point(25, 292);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(351, 28);
            comboBox2.TabIndex = 15;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ControlDark;
            button5.Location = new Point(305, 429);
            button5.Name = "button5";
            button5.Size = new Size(71, 40);
            button5.TabIndex = 13;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.Location = new Point(211, 429);
            button4.Name = "button4";
            button4.Size = new Size(75, 40);
            button4.TabIndex = 12;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Update
            // 
            Update.BackColor = SystemColors.HotTrack;
            Update.Location = new Point(116, 429);
            Update.Name = "Update";
            Update.Size = new Size(77, 40);
            Update.TabIndex = 11;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LimeGreen;
            button2.Location = new Point(25, 429);
            button2.Name = "button2";
            button2.Size = new Size(76, 40);
            button2.TabIndex = 10;
            button2.Text = "Add";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 350);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 9;
            label6.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 269);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 8;
            label5.Text = "Year Level";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 187);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 7;
            label4.Text = "Course";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 104);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 6;
            label3.Text = "Full Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 26);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 5;
            label2.Text = "Student No.";
            // 
            // txtName
            // 
            txtName.Location = new Point(25, 127);
            txtName.Name = "txtName";
            txtName.Size = new Size(351, 27);
            txtName.TabIndex = 3;
            txtName.TextChanged += textBox4_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(25, 373);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(351, 27);
            txtEmail.TabIndex = 2;
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(25, 210);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(351, 27);
            txtCourse.TabIndex = 1;
            // 
            // txtID
            // 
            txtID.Location = new Point(25, 49);
            txtID.Name = "txtID";
            txtID.Size = new Size(351, 27);
            txtID.TabIndex = 0;
            txtID.TextChanged += textBox1_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Pink;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, name, Couse, YearLevel, Email });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = SystemColors.Desktop;
            dataGridView1.Location = new Point(476, 154);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(813, 494);
            dataGridView1.TabIndex = 3;
            dataGridView1.ColumnHeadersDefaultCellStyleChanged += dataGridView1_ColumnHeadersDefaultCellStyleChanged;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ID
            // 
            ID.HeaderText = "StudentID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // name
            // 
            name.HeaderText = "FullName";
            name.MinimumWidth = 6;
            name.Name = "name";
            // 
            // Couse
            // 
            Couse.HeaderText = "Course";
            Couse.MinimumWidth = 6;
            Couse.Name = "Couse";
            // 
            // YearLevel
            // 
            YearLevel.HeaderText = "YearLevel";
            YearLevel.MinimumWidth = 6;
            YearLevel.Name = "YearLevel";
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(490, 112);
            label7.Name = "label7";
            label7.Size = new Size(70, 25);
            label7.TabIndex = 6;
            label7.Text = "Search:";
            label7.Click += label7_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(566, 112);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(723, 29);
            textBox5.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1334, 688);
            Controls.Add(textBox5);
            Controls.Add(label7);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private TextBox txtID;
        private TextBox txtEmail;
        private TextBox txtName;
        private TextBox txtCourse;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;

        private Button button5;
        private Button button4;
        private Button Update;
        private Button button2;
        private DataGridView dataGridView1;
        private ComboBox comboBox2;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn Couse;
        private DataGridViewTextBoxColumn YearLevel;
        private DataGridViewTextBoxColumn Email;
        private Label label7;
        private TextBox textBox5;
    }
}
