namespace SmartResourceMgmt
{
    partial class frmResourceType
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnAddResourceType = new System.Windows.Forms.Button();
            this.tnEditResourceType = new System.Windows.Forms.Button();
            this.btnDeleteResourceType = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.txtTypeName = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(87, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(346, 535);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnAddResourceType
            // 
            this.btnAddResourceType.Location = new System.Drawing.Point(552, 249);
            this.btnAddResourceType.Name = "btnAddResourceType";
            this.btnAddResourceType.Size = new System.Drawing.Size(92, 31);
            this.btnAddResourceType.TabIndex = 1;
            this.btnAddResourceType.Text = "Add Type";
            this.btnAddResourceType.UseVisualStyleBackColor = true;
            this.btnAddResourceType.Click += new System.EventHandler(this.btnAddResourceType_Click);
            // 
            // tnEditResourceType
            // 
            this.tnEditResourceType.Location = new System.Drawing.Point(552, 310);
            this.tnEditResourceType.Name = "tnEditResourceType";
            this.tnEditResourceType.Size = new System.Drawing.Size(92, 30);
            this.tnEditResourceType.TabIndex = 2;
            this.tnEditResourceType.Text = "Edit Type";
            this.tnEditResourceType.UseVisualStyleBackColor = true;
            this.tnEditResourceType.Click += new System.EventHandler(this.tnEditResourceType_Click);
            // 
            // btnDeleteResourceType
            // 
            this.btnDeleteResourceType.Location = new System.Drawing.Point(552, 377);
            this.btnDeleteResourceType.Name = "btnDeleteResourceType";
            this.btnDeleteResourceType.Size = new System.Drawing.Size(92, 33);
            this.btnDeleteResourceType.TabIndex = 3;
            this.btnDeleteResourceType.Text = "Delete ";
            this.btnDeleteResourceType.UseVisualStyleBackColor = true;
            this.btnDeleteResourceType.Click += new System.EventHandler(this.btnDeleteResourceType_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(904, 595);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(90, 28);
            this.button4.TabIndex = 4;
            this.button4.Text = "Back";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // txtTypeName
            // 
            this.txtTypeName.Location = new System.Drawing.Point(675, 249);
            this.txtTypeName.Name = "txtTypeName";
            this.txtTypeName.Size = new System.Drawing.Size(236, 26);
            this.txtTypeName.TabIndex = 5;
            // 
            // frmResourceType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 667);
            this.Controls.Add(this.txtTypeName);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnDeleteResourceType);
            this.Controls.Add(this.tnEditResourceType);
            this.Controls.Add(this.btnAddResourceType);
            this.Controls.Add(this.dataGridView1);
            this.Name = "frmResourceType";
            this.Text = "frmResourceType";
            this.Load += new System.EventHandler(this.frmResourceType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAddResourceType;
        private System.Windows.Forms.Button tnEditResourceType;
        private System.Windows.Forms.Button btnDeleteResourceType;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox txtTypeName;
    }
}