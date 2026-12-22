namespace TheGallery.GUI
{
    partial class SearchForm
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
            this.TestDBBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TestDBBTN
            // 
            this.TestDBBTN.Location = new System.Drawing.Point(53, 46);
            this.TestDBBTN.Name = "TestDBBTN";
            this.TestDBBTN.Size = new System.Drawing.Size(133, 43);
            this.TestDBBTN.TabIndex = 0;
            this.TestDBBTN.Text = "Test Exhibition Sales";
            this.TestDBBTN.UseVisualStyleBackColor = true;
            this.TestDBBTN.Click += new System.EventHandler(this.TestDBBTN_Click);
            // 
            // SearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TestDBBTN);
            this.Name = "SearchForm";
            this.Text = "SearchForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button TestDBBTN;
    }
}