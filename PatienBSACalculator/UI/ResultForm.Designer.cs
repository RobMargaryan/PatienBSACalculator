using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace PatienBSACalculator.UI
{
    partial class ResultForm
    {
        private IContainer components = null;

        private Label labelAssignment1;
        private DataGridView dataGridViewAssignment1;
        private Label labelAssignment2;
        private DataGridView dataGridViewAssignment2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();

            this.labelAssignment1 = new Label();
            this.dataGridViewAssignment1 = new DataGridView();
            this.labelAssignment2 = new Label();
            this.dataGridViewAssignment2 = new DataGridView();

            ((ISupportInitialize)(this.dataGridViewAssignment1)).BeginInit();
            ((ISupportInitialize)(this.dataGridViewAssignment2)).BeginInit();
            this.SuspendLayout();

            // 
            // ResultForm
            // 
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 600);
            this.Text = "LINQ Assignment Results";

            // 
            // labelAssignment1
            // 
            this.labelAssignment1.AutoSize = true;
            this.labelAssignment1.Location = new Point(20, 20);
            this.labelAssignment1.Name = "labelAssignment1";
            this.labelAssignment1.Size = new Size(294, 15);
            this.labelAssignment1.TabIndex = 0;
            this.labelAssignment1.Text = "Assignment 1: Patients > 18 years old with SiteID > 0";

            // 
            // dataGridViewAssignment1
            // 
            this.dataGridViewAssignment1.Location = new Point(20, 40);
            this.dataGridViewAssignment1.Name = "dataGridViewAssignment1";
            this.dataGridViewAssignment1.ReadOnly = true;
            this.dataGridViewAssignment1.AllowUserToAddRows = false;
            this.dataGridViewAssignment1.AllowUserToDeleteRows = false;
            this.dataGridViewAssignment1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewAssignment1.Size = new Size(760, 200);
            this.dataGridViewAssignment1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dataGridViewAssignment1.TabIndex = 1;
            this.dataGridViewAssignment1.AutoGenerateColumns = true;

            // 
            // labelAssignment2
            // 
            this.labelAssignment2.AutoSize = true;
            this.labelAssignment2.Location = new Point(20, 260);
            this.labelAssignment2.Name = "labelAssignment2";
            this.labelAssignment2.Size = new Size(215, 15);
            this.labelAssignment2.TabIndex = 2;
            this.labelAssignment2.Text = "Assignment 2: Patients Grouped by SiteID";

            // 
            // dataGridViewAssignment2
            // 
            this.dataGridViewAssignment2.Location = new Point(20, 280);
            this.dataGridViewAssignment2.Name = "dataGridViewAssignment2";
            this.dataGridViewAssignment2.ReadOnly = true;
            this.dataGridViewAssignment2.AllowUserToAddRows = false;
            this.dataGridViewAssignment2.AllowUserToDeleteRows = false;
            this.dataGridViewAssignment2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewAssignment2.Size = new Size(760, 280);
            this.dataGridViewAssignment2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dataGridViewAssignment2.TabIndex = 3;
            this.dataGridViewAssignment2.AutoGenerateColumns = true;

            // Add controls to form
            this.Controls.Add(this.labelAssignment1);
            this.Controls.Add(this.dataGridViewAssignment1);
            this.Controls.Add(this.labelAssignment2);
            this.Controls.Add(this.dataGridViewAssignment2);

            ((ISupportInitialize)(this.dataGridViewAssignment1)).EndInit();
            ((ISupportInitialize)(this.dataGridViewAssignment2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}
