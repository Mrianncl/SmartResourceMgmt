namespace SmartResourceMgmt
{
    partial class frmDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnDepartments = new System.Windows.Forms.Button();
            this.btnResourceTypes = new System.Windows.Forms.Button();
            this.btnResourceLogs = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDepartments
            // 
            this.btnDepartments.Location = new System.Drawing.Point(388, 238);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Size = new System.Drawing.Size(143, 38);
            this.btnDepartments.TabIndex = 0;
            this.btnDepartments.Text = "Departments";
            this.btnDepartments.UseVisualStyleBackColor = true;
            this.btnDepartments.Click += new System.EventHandler(this.btnDepartments_Click);
            // 
            // btnResourceTypes
            // 
            this.btnResourceTypes.Location = new System.Drawing.Point(388, 326);
            this.btnResourceTypes.Name = "btnResourceTypes";
            this.btnResourceTypes.Size = new System.Drawing.Size(143, 41);
            this.btnResourceTypes.TabIndex = 1;
            this.btnResourceTypes.Text = "Resource Types";
            this.btnResourceTypes.UseVisualStyleBackColor = true;
            this.btnResourceTypes.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnResourceLogs
            // 
            this.btnResourceLogs.Location = new System.Drawing.Point(388, 421);
            this.btnResourceLogs.Name = "btnResourceLogs";
            this.btnResourceLogs.Size = new System.Drawing.Size(143, 41);
            this.btnResourceLogs.TabIndex = 2;
            this.btnResourceLogs.Text = "Resource Logs";
            this.btnResourceLogs.UseVisualStyleBackColor = true;
            this.btnResourceLogs.Click += new System.EventHandler(this.btnResourceLogs_Click);
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(938, 710);
            this.Controls.Add(this.btnResourceLogs);
            this.Controls.Add(this.btnResourceTypes);
            this.Controls.Add(this.btnDepartments);
            this.Name = "frmDashboard";
            this.Text = "frmDashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDepartments;
        private System.Windows.Forms.Button btnResourceTypes;
        private System.Windows.Forms.Button btnResourceLogs;
    }
}