namespace işlem_karşılaştırma
{
    partial class işlem_yarişma
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.btnbuyuk = new System.Windows.Forms.Button();
            this.btnkucuk = new System.Windows.Forms.Button();
            this.btnesit = new System.Windows.Forms.Button();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblCan = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblSol = new System.Windows.Forms.Label();
            this.lblSag = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1068, 82);
            this.label1.TabIndex = 0;
            this.label1.Text = "MATEMATİK İŞLEM YARIŞI";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnbuyuk
            // 
            this.btnbuyuk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.btnbuyuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnbuyuk.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbuyuk.ForeColor = System.Drawing.Color.White;
            this.btnbuyuk.Location = new System.Drawing.Point(620, 352);
            this.btnbuyuk.Name = "btnbuyuk";
            this.btnbuyuk.Size = new System.Drawing.Size(75, 75);
            this.btnbuyuk.TabIndex = 3;
            this.btnbuyuk.Text = ">";
            this.btnbuyuk.UseVisualStyleBackColor = false;
            this.btnbuyuk.Click += new System.EventHandler(this.btnbuyuk_Click);
            // 
            // btnkucuk
            // 
            this.btnkucuk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.btnkucuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnkucuk.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnkucuk.ForeColor = System.Drawing.Color.White;
            this.btnkucuk.Location = new System.Drawing.Point(379, 352);
            this.btnkucuk.Name = "btnkucuk";
            this.btnkucuk.Size = new System.Drawing.Size(75, 75);
            this.btnkucuk.TabIndex = 4;
            this.btnkucuk.Text = "<";
            this.btnkucuk.UseVisualStyleBackColor = false;
            this.btnkucuk.Click += new System.EventHandler(this.btnkucuk_Click);
            // 
            // btnesit
            // 
            this.btnesit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.btnesit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnesit.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnesit.ForeColor = System.Drawing.Color.White;
            this.btnesit.Location = new System.Drawing.Point(501, 352);
            this.btnesit.Name = "btnesit";
            this.btnesit.Size = new System.Drawing.Size(75, 75);
            this.btnesit.TabIndex = 5;
            this.btnesit.Text = "=";
            this.btnesit.UseVisualStyleBackColor = false;
            this.btnesit.Click += new System.EventHandler(this.btnesit_Click);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblSure.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSure.Location = new System.Drawing.Point(49, 338);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(112, 27);
            this.lblSure.TabIndex = 6;
            this.lblSure.Text = "SÜRE : 10";
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblPuan.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPuan.Location = new System.Drawing.Point(49, 395);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(102, 27);
            this.lblPuan.TabIndex = 7;
            this.lblPuan.Text = "PUAN : 0";
            // 
            // lblCan
            // 
            this.lblCan.AutoSize = true;
            this.lblCan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblCan.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCan.Location = new System.Drawing.Point(44, 159);
            this.lblCan.Name = "lblCan";
            this.lblCan.Size = new System.Drawing.Size(86, 27);
            this.lblCan.TabIndex = 8;
            this.lblCan.Text = "CAN : 3";
            // 
            // lblSeviye
            // 
            this.lblSeviye.AutoSize = true;
            this.lblSeviye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblSeviye.Font = new System.Drawing.Font("Cambria", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeviye.Location = new System.Drawing.Point(44, 112);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(117, 27);
            this.lblSeviye.TabIndex = 9;
            this.lblSeviye.Text = "SEVİYE : 1";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblSol
            // 
            this.lblSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.lblSol.Font = new System.Drawing.Font("Calibri", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSol.Location = new System.Drawing.Point(247, 159);
            this.lblSol.Name = "lblSol";
            this.lblSol.Size = new System.Drawing.Size(268, 166);
            this.lblSol.TabIndex = 10;
            this.lblSol.Text = "24 / (4 *2 )";
            this.lblSol.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSag
            // 
            this.lblSag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.lblSag.Font = new System.Drawing.Font("Calibri", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSag.Location = new System.Drawing.Point(563, 159);
            this.lblSag.Name = "lblSag";
            this.lblSag.Size = new System.Drawing.Size(268, 166);
            this.lblSag.TabIndex = 11;
            this.lblSag.Text = "(15 * 3) - 33";
            this.lblSag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // işlem_yarişma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1089, 636);
            this.Controls.Add(this.lblSag);
            this.Controls.Add(this.lblSol);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblCan);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.btnesit);
            this.Controls.Add(this.btnkucuk);
            this.Controls.Add(this.btnbuyuk);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "işlem_yarişma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "işlem_yarişmasi";
            this.Load += new System.EventHandler(this.işlem_yarişma_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnbuyuk;
        private System.Windows.Forms.Button btnkucuk;
        private System.Windows.Forms.Button btnesit;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblCan;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblSol;
        private System.Windows.Forms.Label lblSag;
    }
}