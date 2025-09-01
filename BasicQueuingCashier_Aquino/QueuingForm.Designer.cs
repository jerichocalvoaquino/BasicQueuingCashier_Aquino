namespace BasicQueuingCashier_Aquino
{
    partial class QueuingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QueuingForm));
            this.justalbl1 = new System.Windows.Forms.Label();
            this.justalbl2 = new System.Windows.Forms.Label();
            this.lblQueue = new System.Windows.Forms.Label();
            this.btnCashier = new System.Windows.Forms.Button();
            this.goback1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // justalbl1
            // 
            this.justalbl1.AutoSize = true;
            this.justalbl1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.justalbl1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.justalbl1.Location = new System.Drawing.Point(51, 193);
            this.justalbl1.Name = "justalbl1";
            this.justalbl1.Size = new System.Drawing.Size(131, 17);
            this.justalbl1.TabIndex = 0;
            this.justalbl1.Text = "* Click to get number";
//            this.justalbl1.Click += new System.EventHandler(this.justalbl1_Click);
            // 
            // justalbl2
            // 
            this.justalbl2.AutoSize = true;
            this.justalbl2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.justalbl2.Location = new System.Drawing.Point(241, 51);
            this.justalbl2.Name = "justalbl2";
            this.justalbl2.Size = new System.Drawing.Size(204, 32);
            this.justalbl2.TabIndex = 1;
            this.justalbl2.Text = "Position in Queue";
            // 
            // lblQueue
            // 
            this.lblQueue.AutoSize = true;
            this.lblQueue.Font = new System.Drawing.Font("Agency FB", 45F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQueue.Location = new System.Drawing.Point(234, 104);
            this.lblQueue.Name = "lblQueue";
            this.lblQueue.Size = new System.Drawing.Size(222, 72);
            this.lblQueue.TabIndex = 2;
            this.lblQueue.Text = "P-00000";
            // 
            // btnCashier
            // 
            this.btnCashier.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCashier.Image = ((System.Drawing.Image)(resources.GetObject("btnCashier.Image")));
            this.btnCashier.Location = new System.Drawing.Point(41, 51);
            this.btnCashier.Name = "btnCashier";
            this.btnCashier.Size = new System.Drawing.Size(141, 139);
            this.btnCashier.TabIndex = 3;
            this.btnCashier.Text = "Cashier";
            this.btnCashier.UseVisualStyleBackColor = true;
            this.btnCashier.Click += new System.EventHandler(this.btnCashier_Click);
            // 
            // goback1
            // 
            this.goback1.BackColor = System.Drawing.Color.SkyBlue;
            this.goback1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.goback1.Location = new System.Drawing.Point(41, 247);
            this.goback1.Name = "goback1";
            this.goback1.Size = new System.Drawing.Size(141, 28);
            this.goback1.TabIndex = 5;
            this.goback1.Text = "Window";
            this.goback1.UseVisualStyleBackColor = false;
            this.goback1.Click += new System.EventHandler(this.goback1_Click);
            // 
            // QueuingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(474, 275);
            this.Controls.Add(this.goback1);
            this.Controls.Add(this.btnCashier);
            this.Controls.Add(this.lblQueue);
            this.Controls.Add(this.justalbl2);
            this.Controls.Add(this.justalbl1);
            this.Name = "QueuingForm";
            this.Text = "QueuingForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label justalbl1;
        private System.Windows.Forms.Label justalbl2;
        private System.Windows.Forms.Label lblQueue;
        private System.Windows.Forms.Button btnCashier;
        private System.Windows.Forms.Button goback1;
    }
}

