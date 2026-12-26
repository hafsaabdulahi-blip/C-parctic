namespace Bank_Account_Manegment_Sysytem
{
    partial class Form1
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
            this.btnTotalCount = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtDateCreate = new System.Windows.Forms.TextBox();
            this.txtAcountName = new System.Windows.Forms.TextBox();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.txtAcountID = new System.Windows.Forms.TextBox();
            this.lblDateCreate = new System.Windows.Forms.Label();
            this.lblAcountName = new System.Windows.Forms.Label();
            this.lblDeposit = new System.Windows.Forms.Label();
            this.lblAcountID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 273);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(395, 272);
            this.dataGridView1.TabIndex = 28;
            // 
            // btnTotalCount
            // 
            this.btnTotalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTotalCount.Location = new System.Drawing.Point(636, 212);
            this.btnTotalCount.Name = "btnTotalCount";
            this.btnTotalCount.Size = new System.Drawing.Size(151, 38);
            this.btnTotalCount.TabIndex = 27;
            this.btnTotalCount.Text = "Total Count";
            this.btnTotalCount.UseVisualStyleBackColor = true;
            this.btnTotalCount.Click += new System.EventHandler(this.btnTotalCount_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(497, 212);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(111, 38);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(313, 212);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(111, 38);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(137, 212);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(111, 38);
            this.btnUpdate.TabIndex = 24;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(16, 212);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 38);
            this.btnSave.TabIndex = 23;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtDateCreate
            // 
            this.txtDateCreate.Location = new System.Drawing.Point(539, 116);
            this.txtDateCreate.Name = "txtDateCreate";
            this.txtDateCreate.Size = new System.Drawing.Size(168, 26);
            this.txtDateCreate.TabIndex = 22;
            // 
            // txtAcountName
            // 
            this.txtAcountName.Location = new System.Drawing.Point(539, 13);
            this.txtAcountName.Name = "txtAcountName";
            this.txtAcountName.Size = new System.Drawing.Size(168, 26);
            this.txtAcountName.TabIndex = 21;
            // 
            // txtDeposit
            // 
            this.txtDeposit.Location = new System.Drawing.Point(148, 116);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(136, 26);
            this.txtDeposit.TabIndex = 20;
            // 
            // txtAcountID
            // 
            this.txtAcountID.Location = new System.Drawing.Point(148, 13);
            this.txtAcountID.Name = "txtAcountID";
            this.txtAcountID.Size = new System.Drawing.Size(136, 26);
            this.txtAcountID.TabIndex = 19;
            // 
            // lblDateCreate
            // 
            this.lblDateCreate.AutoSize = true;
            this.lblDateCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateCreate.Location = new System.Drawing.Point(385, 122);
            this.lblDateCreate.Name = "lblDateCreate";
            this.lblDateCreate.Size = new System.Drawing.Size(135, 25);
            this.lblDateCreate.TabIndex = 18;
            this.lblDateCreate.Text = "Date Create:";
            // 
            // lblAcountName
            // 
            this.lblAcountName.AutoSize = true;
            this.lblAcountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcountName.Location = new System.Drawing.Point(385, 13);
            this.lblAcountName.Name = "lblAcountName";
            this.lblAcountName.Size = new System.Drawing.Size(142, 25);
            this.lblAcountName.TabIndex = 17;
            this.lblAcountName.Text = "Acount Name";
            // 
            // lblDeposit
            // 
            this.lblDeposit.AutoSize = true;
            this.lblDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeposit.Location = new System.Drawing.Point(41, 122);
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Size = new System.Drawing.Size(92, 25);
            this.lblDeposit.TabIndex = 16;
            this.lblDeposit.Text = "Deposit:";
            // 
            // lblAcountID
            // 
            this.lblAcountID.AutoSize = true;
            this.lblAcountID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcountID.Location = new System.Drawing.Point(11, 13);
            this.lblAcountID.Name = "lblAcountID";
            this.lblAcountID.Size = new System.Drawing.Size(125, 25);
            this.lblAcountID.TabIndex = 15;
            this.lblAcountID.Text = "Account ID:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 557);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnTotalCount);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtDateCreate);
            this.Controls.Add(this.txtAcountName);
            this.Controls.Add(this.txtDeposit);
            this.Controls.Add(this.txtAcountID);
            this.Controls.Add(this.lblDateCreate);
            this.Controls.Add(this.lblAcountName);
            this.Controls.Add(this.lblDeposit);
            this.Controls.Add(this.lblAcountID);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnTotalCount;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtDateCreate;
        private System.Windows.Forms.TextBox txtAcountName;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.TextBox txtAcountID;
        private System.Windows.Forms.Label lblDateCreate;
        private System.Windows.Forms.Label lblAcountName;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.Label lblAcountID;
    }
}

