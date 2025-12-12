namespace PDS_Tracer.App
{
    partial class Main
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
            tabControl1 = new TabControl();
            PatientSearch = new TabPage();
            dateTimePicker1 = new DateTimePicker();
            dtDob = new DateTimePicker();
            gridResults = new DataGridView();
            chkFuzzy = new CheckBox();
            btnSearch = new Button();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            textBox11 = new TextBox();
            label6 = new Label();
            textBox2 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            cboGender = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            textBox9 = new TextBox();
            textBox8 = new TextBox();
            textBox7 = new TextBox();
            txtGiven = new TextBox();
            txtFamily = new TextBox();
            textBox3 = new TextBox();
            SinglePatientLookup = new TabPage();
            dataGridAddresses = new DataGridView();
            lblNhsNumber = new Label();
            lblGender = new Label();
            lblDob = new Label();
            lblName = new Label();
            btnGetPatient = new Button();
            label1 = new Label();
            txtNhsNumber = new TextBox();
            BulkPatientLookup = new TabPage();
            lstInvalid = new ListBox();
            lstFailed = new ListBox();
            btnExportCsv = new Button();
            btnCancelBulk = new Button();
            progressBar = new ProgressBar();
            gridBulk = new DataGridView();
            btnBulkGo = new Button();
            linkLabel1 = new LinkLabel();
            btnBrowseCsv = new Button();
            label11 = new Label();
            txtBulkCsvPath = new TextBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            tabControl1.SuspendLayout();
            PatientSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
            SinglePatientLookup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridAddresses).BeginInit();
            BulkPatientLookup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBulk).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(PatientSearch);
            tabControl1.Controls.Add(SinglePatientLookup);
            tabControl1.Controls.Add(BulkPatientLookup);
            tabControl1.Location = new Point(27, 50);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(742, 443);
            tabControl1.TabIndex = 0;
            // 
            // PatientSearch
            // 
            PatientSearch.Controls.Add(dateTimePicker1);
            PatientSearch.Controls.Add(dtDob);
            PatientSearch.Controls.Add(gridResults);
            PatientSearch.Controls.Add(chkFuzzy);
            PatientSearch.Controls.Add(btnSearch);
            PatientSearch.Controls.Add(label10);
            PatientSearch.Controls.Add(label9);
            PatientSearch.Controls.Add(label8);
            PatientSearch.Controls.Add(label7);
            PatientSearch.Controls.Add(textBox11);
            PatientSearch.Controls.Add(label6);
            PatientSearch.Controls.Add(textBox2);
            PatientSearch.Controls.Add(label5);
            PatientSearch.Controls.Add(label4);
            PatientSearch.Controls.Add(cboGender);
            PatientSearch.Controls.Add(label3);
            PatientSearch.Controls.Add(label2);
            PatientSearch.Controls.Add(textBox9);
            PatientSearch.Controls.Add(textBox8);
            PatientSearch.Controls.Add(textBox7);
            PatientSearch.Controls.Add(txtGiven);
            PatientSearch.Controls.Add(txtFamily);
            PatientSearch.Controls.Add(textBox3);
            PatientSearch.Location = new Point(4, 24);
            PatientSearch.Name = "PatientSearch";
            PatientSearch.Padding = new Padding(3);
            PatientSearch.Size = new Size(734, 415);
            PatientSearch.TabIndex = 0;
            PatientSearch.Text = "Patient Search";
            PatientSearch.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(144, 205);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(100, 23);
            dateTimePicker1.TabIndex = 25;
            // 
            // dtDob
            // 
            dtDob.Format = DateTimePickerFormat.Short;
            dtDob.Location = new Point(38, 205);
            dtDob.Name = "dtDob";
            dtDob.Size = new Size(100, 23);
            dtDob.TabIndex = 24;
            // 
            // gridResults
            // 
            gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridResults.Location = new Point(296, 29);
            gridResults.Name = "gridResults";
            gridResults.Size = new Size(415, 150);
            gridResults.TabIndex = 23;
            // 
            // chkFuzzy
            // 
            chkFuzzy.AutoSize = true;
            chkFuzzy.Location = new Point(269, 384);
            chkFuzzy.Name = "chkFuzzy";
            chkFuzzy.Size = new Size(92, 19);
            chkFuzzy.TabIndex = 22;
            chkFuzzy.Text = "Fuzzy Match";
            chkFuzzy.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(367, 381);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 21;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(38, 362);
            label10.Name = "label10";
            label10.Size = new Size(88, 15);
            label10.TabIndex = 20;
            label10.Text = "Phone Number";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(38, 318);
            label9.Name = "label9";
            label9.Size = new Size(81, 15);
            label9.TabIndex = 19;
            label9.Text = "Email Address";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(38, 275);
            label8.Name = "label8";
            label8.Size = new Size(125, 15);
            label8.TabIndex = 18;
            label8.Text = "Registered GP Practice";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(38, 231);
            label7.Name = "label7";
            label7.Size = new Size(81, 15);
            label7.TabIndex = 17;
            label7.Text = "Date Of Death";
            // 
            // textBox11
            // 
            textBox11.Location = new Point(144, 249);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(100, 23);
            textBox11.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(38, 187);
            label6.Name = "label6";
            label6.Size = new Size(75, 15);
            label6.TabIndex = 15;
            label6.Text = "Date Of Birth";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(38, 249);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 143);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 13;
            label5.Text = "Post Code";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 99);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 12;
            label4.Text = "Gender";
            // 
            // cboGender
            // 
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "male", "female" });
            cboGender.Location = new Point(38, 117);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(206, 23);
            cboGender.TabIndex = 11;
            cboGender.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 55);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 10;
            label3.Text = "Family Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 11);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 9;
            label2.Text = "Given Name";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(38, 380);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(206, 23);
            textBox9.TabIndex = 7;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(38, 336);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(206, 23);
            textBox8.TabIndex = 6;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(38, 292);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(206, 23);
            textBox7.TabIndex = 5;
            // 
            // txtGiven
            // 
            txtGiven.Location = new Point(38, 29);
            txtGiven.Name = "txtGiven";
            txtGiven.Size = new Size(206, 23);
            txtGiven.TabIndex = 4;
            // 
            // txtFamily
            // 
            txtFamily.Location = new Point(38, 73);
            txtFamily.Name = "txtFamily";
            txtFamily.Size = new Size(206, 23);
            txtFamily.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(38, 161);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(206, 23);
            textBox3.TabIndex = 1;
            // 
            // SinglePatientLookup
            // 
            SinglePatientLookup.Controls.Add(dataGridAddresses);
            SinglePatientLookup.Controls.Add(lblNhsNumber);
            SinglePatientLookup.Controls.Add(lblGender);
            SinglePatientLookup.Controls.Add(lblDob);
            SinglePatientLookup.Controls.Add(lblName);
            SinglePatientLookup.Controls.Add(btnGetPatient);
            SinglePatientLookup.Controls.Add(label1);
            SinglePatientLookup.Controls.Add(txtNhsNumber);
            SinglePatientLookup.Location = new Point(4, 24);
            SinglePatientLookup.Name = "SinglePatientLookup";
            SinglePatientLookup.Padding = new Padding(3);
            SinglePatientLookup.Size = new Size(734, 415);
            SinglePatientLookup.TabIndex = 1;
            SinglePatientLookup.Text = "Single Patient Lookup";
            SinglePatientLookup.UseVisualStyleBackColor = true;
            // 
            // dataGridAddresses
            // 
            dataGridAddresses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridAddresses.Location = new Point(38, 206);
            dataGridAddresses.Name = "dataGridAddresses";
            dataGridAddresses.Size = new Size(678, 193);
            dataGridAddresses.TabIndex = 8;
            // 
            // lblNhsNumber
            // 
            lblNhsNumber.AutoSize = true;
            lblNhsNumber.Location = new Point(340, 168);
            lblNhsNumber.Name = "lblNhsNumber";
            lblNhsNumber.Size = new Size(44, 15);
            lblNhsNumber.TabIndex = 6;
            lblNhsNumber.Text = "label12";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(340, 139);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(44, 15);
            lblGender.TabIndex = 5;
            lblGender.Text = "label12";
            // 
            // lblDob
            // 
            lblDob.AutoSize = true;
            lblDob.Location = new Point(340, 105);
            lblDob.Name = "lblDob";
            lblDob.Size = new Size(44, 15);
            lblDob.TabIndex = 4;
            lblDob.Text = "label12";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(340, 73);
            lblName.Name = "lblName";
            lblName.Size = new Size(44, 15);
            lblName.TabIndex = 3;
            lblName.Text = "label12";
            // 
            // btnGetPatient
            // 
            btnGetPatient.Location = new Point(38, 58);
            btnGetPatient.Name = "btnGetPatient";
            btnGetPatient.Size = new Size(75, 23);
            btnGetPatient.TabIndex = 2;
            btnGetPatient.Text = "Search";
            btnGetPatient.UseVisualStyleBackColor = true;
            btnGetPatient.Click += btnGetPatient_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 11);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 1;
            label1.Text = "NHS Number";
            // 
            // txtNhsNumber
            // 
            txtNhsNumber.Location = new Point(38, 29);
            txtNhsNumber.Name = "txtNhsNumber";
            txtNhsNumber.Size = new Size(206, 23);
            txtNhsNumber.TabIndex = 0;
            // 
            // BulkPatientLookup
            // 
            BulkPatientLookup.Controls.Add(lstInvalid);
            BulkPatientLookup.Controls.Add(lstFailed);
            BulkPatientLookup.Controls.Add(btnExportCsv);
            BulkPatientLookup.Controls.Add(btnCancelBulk);
            BulkPatientLookup.Controls.Add(progressBar);
            BulkPatientLookup.Controls.Add(gridBulk);
            BulkPatientLookup.Controls.Add(btnBulkGo);
            BulkPatientLookup.Controls.Add(linkLabel1);
            BulkPatientLookup.Controls.Add(btnBrowseCsv);
            BulkPatientLookup.Controls.Add(label11);
            BulkPatientLookup.Controls.Add(txtBulkCsvPath);
            BulkPatientLookup.Location = new Point(4, 24);
            BulkPatientLookup.Name = "BulkPatientLookup";
            BulkPatientLookup.Size = new Size(734, 415);
            BulkPatientLookup.TabIndex = 2;
            BulkPatientLookup.Text = "Bulk Patient Lookup";
            BulkPatientLookup.UseVisualStyleBackColor = true;
            // 
            // lstInvalid
            // 
            lstInvalid.FormattingEnabled = true;
            lstInvalid.ItemHeight = 15;
            lstInvalid.Location = new Point(38, 261);
            lstInvalid.Name = "lstInvalid";
            lstInvalid.Size = new Size(216, 94);
            lstInvalid.TabIndex = 12;
            // 
            // lstFailed
            // 
            lstFailed.FormattingEnabled = true;
            lstFailed.ItemHeight = 15;
            lstFailed.Location = new Point(38, 151);
            lstFailed.Name = "lstFailed";
            lstFailed.Size = new Size(216, 94);
            lstFailed.TabIndex = 11;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(618, 298);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(100, 23);
            btnExportCsv.TabIndex = 10;
            btnExportCsv.Text = "Export Results";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // btnCancelBulk
            // 
            btnCancelBulk.Location = new Point(119, 108);
            btnCancelBulk.Name = "btnCancelBulk";
            btnCancelBulk.Size = new Size(75, 23);
            btnCancelBulk.TabIndex = 9;
            btnCancelBulk.Text = "Cancel";
            btnCancelBulk.UseVisualStyleBackColor = true;
            btnCancelBulk.Click += btnCancelBulk_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(618, 376);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(100, 23);
            progressBar.TabIndex = 8;
            // 
            // gridBulk
            // 
            gridBulk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridBulk.Location = new Point(303, 142);
            gridBulk.Name = "gridBulk";
            gridBulk.Size = new Size(415, 150);
            gridBulk.TabIndex = 7;
            // 
            // btnBulkGo
            // 
            btnBulkGo.Location = new Point(38, 108);
            btnBulkGo.Name = "btnBulkGo";
            btnBulkGo.Size = new Size(75, 23);
            btnBulkGo.TabIndex = 6;
            btnBulkGo.Text = "Search";
            btnBulkGo.UseVisualStyleBackColor = true;
            btnBulkGo.Click += btnBulkGo_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(38, 55);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(133, 15);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Download Example CSV";
            // 
            // btnBrowseCsv
            // 
            btnBrowseCsv.Location = new Point(250, 29);
            btnBrowseCsv.Name = "btnBrowseCsv";
            btnBrowseCsv.Size = new Size(75, 23);
            btnBrowseCsv.TabIndex = 4;
            btnBrowseCsv.Text = "Browse";
            btnBrowseCsv.UseVisualStyleBackColor = true;
            btnBrowseCsv.Click += btnBrowseCsv_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(38, 11);
            label11.Name = "label11";
            label11.Size = new Size(64, 15);
            label11.TabIndex = 3;
            label11.Text = "Source File";
            // 
            // txtBulkCsvPath
            // 
            txtBulkCsvPath.Location = new Point(38, 29);
            txtBulkCsvPath.Name = "txtBulkCsvPath";
            txtBulkCsvPath.Size = new Size(206, 23);
            txtBulkCsvPath.TabIndex = 2;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(93, 22);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 506);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Main";
            Text = "PDS Tracer";
            tabControl1.ResumeLayout(false);
            PatientSearch.ResumeLayout(false);
            PatientSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
            SinglePatientLookup.ResumeLayout(false);
            SinglePatientLookup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridAddresses).EndInit();
            BulkPatientLookup.ResumeLayout(false);
            BulkPatientLookup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridBulk).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage PatientSearch;
        private TabPage SinglePatientLookup;
        private TabPage BulkPatientLookup;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox textBox11;
        private Label label6;
        private TextBox textBox2;
        private Label label5;
        private Label label4;
        private ComboBox cboGender;
        private Label label3;
        private Label label2;
        private TextBox textBox9;
        private TextBox textBox8;
        private TextBox textBox7;
        private TextBox txtGiven;
        private TextBox txtFamily;
        private TextBox textBox3;
        private Label label1;
        private TextBox txtNhsNumber;
        private LinkLabel linkLabel1;
        private Button btnBrowseCsv;
        private Label label11;
        private TextBox txtBulkCsvPath;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private Button btnSearch;
        private CheckBox chkFuzzy;
        private DataGridView gridResults;
        private Button btnGetPatient;
        private Button btnBulkGo;
        private DateTimePicker dtDob;
        private DateTimePicker dateTimePicker1;
        private DataGridView gridBulk;
        private Label lblNhsNumber;
        private Label lblGender;
        private Label lblDob;
        private Label lblName;
        private ProgressBar progressBar;
        private Button btnCancelBulk;
        private Button btnExportCsv;
        private ListBox lstInvalid;
        private ListBox lstFailed;
        private DataGridView dataGridAddresses;
    }
}
