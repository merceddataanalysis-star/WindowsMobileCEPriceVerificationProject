namespace PriceInspectionDraft4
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
            this.itemGrid = new System.Windows.Forms.DataGrid();
            this.title1 = new System.Windows.Forms.Label();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnFinish = new System.Windows.Forms.Button();
            this.exitForm1 = new System.Windows.Forms.Button();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // itemGrid
            // 
            this.itemGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.itemGrid.Location = new System.Drawing.Point(13, 42);
            this.itemGrid.Name = "itemGrid";
            this.itemGrid.Size = new System.Drawing.Size(202, 132);
            this.itemGrid.TabIndex = 0;
            // 
            // title1
            // 
            this.title1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.title1.Location = new System.Drawing.Point(13, 9);
            this.title1.Name = "title1";
            this.title1.Size = new System.Drawing.Size(208, 28);
            this.title1.Text = "Inspection";
            this.title1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Location = new System.Drawing.Point(13, 180);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(202, 28);
            this.btnAddRow.TabIndex = 1;
            this.btnAddRow.Text = "Add Row";
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(13, 214);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(102, 28);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "Print Barcodes";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.Location = new System.Drawing.Point(50, 248);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(135, 28);
            this.btnFinish.TabIndex = 4;
            this.btnFinish.Text = "Finish Inspection";
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // exitForm1
            // 
            this.exitForm1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.exitForm1.Location = new System.Drawing.Point(203, 3);
            this.exitForm1.Name = "exitForm1";
            this.exitForm1.Size = new System.Drawing.Size(34, 29);
            this.exitForm1.TabIndex = 6;
            this.exitForm1.Text = "X";
            this.exitForm1.Click += new System.EventHandler(this.exitForm1_Click);
            // 
            // btnRemoveRow
            // 
            this.btnRemoveRow.Location = new System.Drawing.Point(121, 214);
            this.btnRemoveRow.Name = "btnRemoveRow";
            this.btnRemoveRow.Size = new System.Drawing.Size(93, 28);
            this.btnRemoveRow.TabIndex = 8;
            this.btnRemoveRow.Text = "Remove Row";
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(3, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(41, 29);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(240, 294);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRemoveRow);
            this.Controls.Add(this.exitForm1);
            this.Controls.Add(this.btnFinish);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnAddRow);
            this.Controls.Add(this.title1);
            this.Controls.Add(this.itemGrid);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGrid itemGrid;
        private System.Windows.Forms.Label title1;
        private System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Button exitForm1;
        private System.Windows.Forms.Button btnRemoveRow;
        private System.Windows.Forms.Button btnBack;
    }
}

