namespace işlem_karşılaştırma
{
    partial class FormMenu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.oynaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.skorlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.skorlarToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.çıkışToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.oynaToolStripMenuItem,
            this.skorlarToolStripMenuItem1,
            this.çıkışToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // oynaToolStripMenuItem
            // 
            this.oynaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.skorlarToolStripMenuItem});
            this.oynaToolStripMenuItem.Name = "oynaToolStripMenuItem";
            this.oynaToolStripMenuItem.Size = new System.Drawing.Size(57, 24);
            this.oynaToolStripMenuItem.Text = "Oyna";
            this.oynaToolStripMenuItem.Click += new System.EventHandler(this.oynaToolStripMenuItem_Click);
            // 
            // skorlarToolStripMenuItem
            // 
            this.skorlarToolStripMenuItem.Name = "skorlarToolStripMenuItem";
            this.skorlarToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.skorlarToolStripMenuItem.Text = "Skorlar";
            // 
            // skorlarToolStripMenuItem1
            // 
            this.skorlarToolStripMenuItem1.Name = "skorlarToolStripMenuItem1";
            this.skorlarToolStripMenuItem1.Size = new System.Drawing.Size(69, 24);
            this.skorlarToolStripMenuItem1.Text = "Skorlar";
            this.skorlarToolStripMenuItem1.Click += new System.EventHandler(this.skorlarToolStripMenuItem1_Click);
            // 
            // çıkışToolStripMenuItem
            // 
            this.çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            this.çıkışToolStripMenuItem.Size = new System.Drawing.Size(53, 24);
            this.çıkışToolStripMenuItem.Text = "Çıkış";
            this.çıkışToolStripMenuItem.Click += new System.EventHandler(this.çıkışToolStripMenuItem_Click);
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Location = new System.Drawing.Point(723, 11);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(42, 17);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "label1";
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMenu";
            this.Text = "FormMenu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem oynaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem skorlarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem skorlarToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem çıkışToolStripMenuItem;
        private System.Windows.Forms.Label lblHosgeldin;
    }
}