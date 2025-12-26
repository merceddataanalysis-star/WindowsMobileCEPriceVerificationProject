namespace PriceInspectionDraft4
{
    partial class FinishInspection
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MainMenu mainMenu1;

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
            this.mainMenu1 = new System.Windows.Forms.MainMenu();
            this.title2 = new System.Windows.Forms.Label();
            this.reviewGrid = new System.Windows.Forms.DataGrid();
            this.backBtn = new System.Windows.Forms.Button();
            this.saveBtn = new System.Windows.Forms.Button();
            this.exitFinishInspection = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // title2
            // 
            this.title2.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.title2.Location = new System.Drawing.Point(17, 45);
            this.title2.Name = "title2";
            this.title2.Size = new System.Drawing.Size(208, 28);
            this.title2.Text = "Finish Inspection";
            this.title2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // reviewGrid
            // 
            this.reviewGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.reviewGrid.Location = new System.Drawing.Point(17, 76);
            this.reviewGrid.Name = "reviewGrid";
            this.reviewGrid.Size = new System.Drawing.Size(208, 145);
            this.reviewGrid.TabIndex = 2;
            // 
            // backBtn
            // 
            this.backBtn.Location = new System.Drawing.Point(3, 3);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(52, 31);
            this.backBtn.TabIndex = 3;
            this.backBtn.Text = "Back";
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(17, 227);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(208, 35);
            this.saveBtn.TabIndex = 4;
            this.saveBtn.Text = "Save Inspection";
            // 
            // exitFinishInspection
            // 
            this.exitFinishInspection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exitFinishInspection.Location = new System.Drawing.Point(196, 3);
            this.exitFinishInspection.Name = "exitFinishInspection";
            this.exitFinishInspection.Size = new System.Drawing.Size(41, 31);
            this.exitFinishInspection.TabIndex = 6;
            this.exitFinishInspection.Text = "X";
            this.exitFinishInspection.Click += new System.EventHandler(this.exitFinishInspection_Click);
            // 
            // FinishInspection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(240, 268);
            this.Controls.Add(this.exitFinishInspection);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.reviewGrid);
            this.Controls.Add(this.title2);
            this.Menu = this.mainMenu1;
            this.Name = "FinishInspection";
            this.Text = "FinishInspection";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label title2;
        private System.Windows.Forms.DataGrid reviewGrid;
        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.Button exitFinishInspection;
    }
}