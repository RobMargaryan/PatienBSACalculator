using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PatienBSACalculator
{
    partial class PatientForm
    {
        private IContainer components = null;

        private Label labelHeight;
        private TextBox textBoxHeight;
        private Label labelWeight;
        private TextBox textBoxWeight;
        private Label labelGender;
        private ComboBox comboBoxGender;
        private Label labelAge;
        private TextBox textBoxAge;
        private Label labelFormula;
        private ComboBox comboBoxFormula;
        private Button buttonSave;
        private Label labelBsa;
        private TextBox textBoxBsa;
        private Label labelSavedPatients;
        private DataGridView dataGridViewPatients;
        private Button buttonViewAssignments;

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
            this.components = new Container();

            this.labelHeight = new Label();
            this.textBoxHeight = new TextBox();
            this.labelWeight = new Label();
            this.textBoxWeight = new TextBox();
            this.labelGender = new Label();
            this.comboBoxGender = new ComboBox();
            this.labelAge = new Label();
            this.textBoxAge = new TextBox();
            this.labelFormula = new Label();
            this.comboBoxFormula = new ComboBox();
            this.buttonSave = new Button();
            this.labelBsa = new Label();
            this.textBoxBsa = new TextBox();
            this.labelSavedPatients = new Label();
            this.dataGridViewPatients = new DataGridView();
            this.buttonViewAssignments = new Button();

            ((ISupportInitialize)(this.dataGridViewPatients)).BeginInit();
            this.SuspendLayout();

            // 
            // PatientForm
            // 
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(760, 540);
            this.Text = "Patient BSA Calculator";

            // 
            // labelHeight
            // 
            this.labelHeight.AutoSize = true;
            this.labelHeight.Location = new Point(20, 20);
            this.labelHeight.Name = "labelHeight";
            this.labelHeight.Size = new Size(70, 15);
            this.labelHeight.TabIndex = 0;
            this.labelHeight.Text = "Height (cm):";

            // 
            // textBoxHeight
            // 
            this.textBoxHeight.Location = new Point(180, 16);
            this.textBoxHeight.Name = "textBoxHeight";
            this.textBoxHeight.Size = new Size(200, 23);
            this.textBoxHeight.TabIndex = 1;

            // 
            // labelWeight
            // 
            this.labelWeight.AutoSize = true;
            this.labelWeight.Location = new Point(20, 58);
            this.labelWeight.Name = "labelWeight";
            this.labelWeight.Size = new Size(74, 15);
            this.labelWeight.TabIndex = 2;
            this.labelWeight.Text = "Weight (kg):";

            // 
            // textBoxWeight
            // 
            this.textBoxWeight.Location = new Point(180, 54);
            this.textBoxWeight.Name = "textBoxWeight";
            this.textBoxWeight.Size = new Size(200, 23);
            this.textBoxWeight.TabIndex = 3;

            // 
            // labelGender
            // 
            this.labelGender.AutoSize = true;
            this.labelGender.Location = new Point(20, 96);
            this.labelGender.Name = "labelGender";
            this.labelGender.Size = new Size(51, 15);
            this.labelGender.TabIndex = 4;
            this.labelGender.Text = "Gender:";

            // 
            // comboBoxGender
            // 
            this.comboBoxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxGender.FormattingEnabled = true;
            this.comboBoxGender.Items.AddRange(new object[] {
                "Male",
                "Female",
                "Other"
            });
            this.comboBoxGender.Location = new Point(180, 92);
            this.comboBoxGender.Name = "comboBoxGender";
            this.comboBoxGender.Size = new Size(200, 23);
            this.comboBoxGender.TabIndex = 5;

            // 
            // labelAge
            // 
            this.labelAge.AutoSize = true;
            this.labelAge.Location = new Point(20, 134);
            this.labelAge.Name = "labelAge";
            this.labelAge.Size = new Size(31, 15);
            this.labelAge.TabIndex = 6;
            this.labelAge.Text = "Age:";

            // 
            // textBoxAge
            // 
            this.textBoxAge.Location = new Point(180, 130);
            this.textBoxAge.Name = "textBoxAge";
            this.textBoxAge.Size = new Size(200, 23);
            this.textBoxAge.TabIndex = 7;

            // 
            // labelFormula
            // 
            this.labelFormula.AutoSize = true;
            this.labelFormula.Location = new Point(20, 172);
            this.labelFormula.Name = "labelFormula";
            this.labelFormula.Size = new Size(112, 15);
            this.labelFormula.TabIndex = 8;
            this.labelFormula.Text = "BSA Formula Type:";

            // 
            // comboBoxFormula
            // 
            this.comboBoxFormula.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxFormula.FormattingEnabled = true;
            this.comboBoxFormula.Items.AddRange(new object[] {
                "Du Bois BSA Formula",
                "Mosteller Formula"
            });
            this.comboBoxFormula.Location = new Point(180, 168);
            this.comboBoxFormula.Name = "comboBoxFormula";
            this.comboBoxFormula.Size = new Size(200, 23);
            this.comboBoxFormula.TabIndex = 9;
            this.comboBoxFormula.SelectedIndex = 0;

            // 
            // buttonSave
            // 
            this.buttonSave.Location = new Point(180, 206);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new Size(100, 30);
            this.buttonSave.TabIndex = 10;
            this.buttonSave.Text = "Save";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new EventHandler(this.buttonSave_Click);

            // 
            // buttonViewAssignments
            // 
            this.buttonViewAssignments.Location = new Point(290, 206);
            this.buttonViewAssignments.Name = "buttonViewAssignments";
            this.buttonViewAssignments.Size = new Size(150, 30);
            this.buttonViewAssignments.TabIndex = 11;
            this.buttonViewAssignments.Text = "View Linq Assignments";
            this.buttonViewAssignments.UseVisualStyleBackColor = true;
            this.buttonViewAssignments.Click += new EventHandler(this.buttonViewAssignments_Click);

            // 
            // labelBsa
            // 
            this.labelBsa.AutoSize = true;
            this.labelBsa.Location = new Point(20, 252);
            this.labelBsa.Name = "labelBsa";
            this.labelBsa.Size = new Size(33, 15);
            this.labelBsa.TabIndex = 12;
            this.labelBsa.Text = "BSA:";

            // 
            // textBoxBsa
            // 
            this.textBoxBsa.Location = new Point(180, 248);
            this.textBoxBsa.Name = "textBoxBsa";
            this.textBoxBsa.ReadOnly = true;
            this.textBoxBsa.Size = new Size(200, 23);
            this.textBoxBsa.TabIndex = 13;

            // 
            // labelSavedPatients
            // 
            this.labelSavedPatients.AutoSize = true;
            this.labelSavedPatients.Location = new Point(20, 292);
            this.labelSavedPatients.Name = "labelSavedPatients";
            this.labelSavedPatients.Size = new Size(92, 15);
            this.labelSavedPatients.TabIndex = 14;
            this.labelSavedPatients.Text = "Saved Patients:";

            // 
            // dataGridViewPatients
            // 
            this.dataGridViewPatients.Location = new Point(20, 315);
            this.dataGridViewPatients.Name = "dataGridViewPatients";
            this.dataGridViewPatients.ReadOnly = true;
            this.dataGridViewPatients.AllowUserToAddRows = false;
            this.dataGridViewPatients.AllowUserToDeleteRows = false;
            this.dataGridViewPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPatients.Size = new Size(720, 200);
            this.dataGridViewPatients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dataGridViewPatients.TabIndex = 15;
            this.dataGridViewPatients.AutoGenerateColumns = true;

            // Add controls to form
            this.Controls.Add(this.labelHeight);
            this.Controls.Add(this.textBoxHeight);
            this.Controls.Add(this.labelWeight);
            this.Controls.Add(this.textBoxWeight);
            this.Controls.Add(this.labelGender);
            this.Controls.Add(this.comboBoxGender);
            this.Controls.Add(this.labelAge);
            this.Controls.Add(this.textBoxAge);
            this.Controls.Add(this.labelFormula);
            this.Controls.Add(this.comboBoxFormula);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonViewAssignments);
            this.Controls.Add(this.labelBsa);
            this.Controls.Add(this.textBoxBsa);
            this.Controls.Add(this.labelSavedPatients);
            this.Controls.Add(this.dataGridViewPatients);

            ((ISupportInitialize)(this.dataGridViewPatients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
