namespace WebApi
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
         this.cmbCountries = new System.Windows.Forms.ComboBox();
         this.lblCountries = new System.Windows.Forms.Label();
         this.richTextBox1 = new System.Windows.Forms.RichTextBox();
         this.label1 = new System.Windows.Forms.Label();
         this.btnClear = new System.Windows.Forms.Button();
         this.lblCities = new System.Windows.Forms.Label();
         this.cmbCities = new System.Windows.Forms.ComboBox();
         this.SuspendLayout();
         // 
         // cmbCountries
         // 
         this.cmbCountries.FormattingEnabled = true;
         this.cmbCountries.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16"});
         this.cmbCountries.Location = new System.Drawing.Point(24, 32);
         this.cmbCountries.Margin = new System.Windows.Forms.Padding(2);
         this.cmbCountries.Name = "cmbCountries";
         this.cmbCountries.Size = new System.Drawing.Size(177, 21);
         this.cmbCountries.TabIndex = 20;
         this.cmbCountries.SelectedIndexChanged += new System.EventHandler(this.cmbCountries_SelectedIndexChanged);
         // 
         // lblCountries
         // 
         this.lblCountries.Location = new System.Drawing.Point(21, 9);
         this.lblCountries.Name = "lblCountries";
         this.lblCountries.Size = new System.Drawing.Size(82, 26);
         this.lblCountries.TabIndex = 19;
         this.lblCountries.Text = "Countries";
         // 
         // richTextBox1
         // 
         this.richTextBox1.Location = new System.Drawing.Point(293, 32);
         this.richTextBox1.Name = "richTextBox1";
         this.richTextBox1.Size = new System.Drawing.Size(440, 179);
         this.richTextBox1.TabIndex = 23;
         this.richTextBox1.Text = "";
         // 
         // label1
         // 
         this.label1.Location = new System.Drawing.Point(290, 8);
         this.label1.Name = "label1";
         this.label1.Size = new System.Drawing.Size(82, 26);
         this.label1.TabIndex = 24;
         this.label1.Text = "Captal info";
         // 
         // btnClear
         // 
         this.btnClear.Location = new System.Drawing.Point(567, 3);
         this.btnClear.Name = "btnClear";
         this.btnClear.Size = new System.Drawing.Size(166, 23);
         this.btnClear.TabIndex = 25;
         this.btnClear.Text = "clear";
         this.btnClear.UseVisualStyleBackColor = true;
         this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
         // 
         // lblCities
         // 
         this.lblCities.Location = new System.Drawing.Point(30, 80);
         this.lblCities.Name = "lblCities";
         this.lblCities.Size = new System.Drawing.Size(82, 26);
         this.lblCities.TabIndex = 26;
         this.lblCities.Text = "Cities";
         // 
         // cmbCities
         // 
         this.cmbCities.FormattingEnabled = true;
         this.cmbCities.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16"});
         this.cmbCities.Location = new System.Drawing.Point(24, 108);
         this.cmbCities.Margin = new System.Windows.Forms.Padding(2);
         this.cmbCities.Name = "cmbCities";
         this.cmbCities.Size = new System.Drawing.Size(177, 21);
         this.cmbCities.TabIndex = 27;
         this.cmbCities.SelectedIndexChanged += new System.EventHandler(this.cmbCities_SelectedIndexChanged);
         // 
         // Form1
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(800, 450);
         this.Controls.Add(this.cmbCities);
         this.Controls.Add(this.lblCities);
         this.Controls.Add(this.btnClear);
         this.Controls.Add(this.label1);
         this.Controls.Add(this.richTextBox1);
         this.Controls.Add(this.cmbCountries);
         this.Controls.Add(this.lblCountries);
         this.Name = "Form1";
         this.Text = "Form1";
         this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.ComboBox cmbCountries;
      private System.Windows.Forms.Label lblCountries;
      private System.Windows.Forms.RichTextBox richTextBox1;
      private System.Windows.Forms.Label label1;
      private System.Windows.Forms.Button btnClear;
      private System.Windows.Forms.Label lblCities;
      private System.Windows.Forms.ComboBox cmbCities;
   }
}

