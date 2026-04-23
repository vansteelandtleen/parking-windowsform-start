namespace OefeningParking
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			lblUren = new Label();
			nudUren = new NumericUpDown();
			lblType = new Label();
			cmbType = new ComboBox();
			lblAankomst = new Label();
			nudAankomst = new NumericUpDown();
			btnBereken = new Button();
			txtResultaat = new TextBox();
			((System.ComponentModel.ISupportInitialize)nudUren).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudAankomst).BeginInit();
			SuspendLayout();
			// 
			// lblUren
			// 
			lblUren.AutoSize = true;
			lblUren.Font = new Font("Segoe UI", 10.8F);
			lblUren.Location = new Point(29, 36);
			lblUren.Margin = new Padding(4, 0, 4, 0);
			lblUren.Name = "lblUren";
			lblUren.Size = new Size(108, 25);
			lblUren.TabIndex = 0;
			lblUren.Text = "Aantal Uren:";
			// 
			// nudUren
			// 
			nudUren.Font = new Font("Segoe UI", 10.8F);
			nudUren.Location = new Point(175, 30);
			nudUren.Margin = new Padding(4, 4, 4, 4);
			nudUren.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
			nudUren.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			nudUren.Name = "nudUren";
			nudUren.Size = new Size(74, 31);
			nudUren.TabIndex = 1;
			nudUren.Value = new decimal(new int[] { 1, 0, 0, 0 });
			// 
			// lblType
			// 
			lblType.AutoSize = true;
			lblType.Font = new Font("Segoe UI", 10.8F);
			lblType.Location = new Point(29, 87);
			lblType.Margin = new Padding(4, 0, 4, 0);
			lblType.Name = "lblType";
			lblType.Size = new Size(120, 25);
			lblType.TabIndex = 2;
			lblType.Text = "Type voertuig";
			// 
			// cmbType
			// 
			cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbType.Font = new Font("Segoe UI", 10.8F);
			cmbType.FormattingEnabled = true;
			cmbType.Items.AddRange(new object[] { "1. Auto", "2. Bestelwagen", "3. Motor" });
			cmbType.Location = new Point(175, 88);
			cmbType.Margin = new Padding(4, 4, 4, 4);
			cmbType.Name = "cmbType";
			cmbType.Size = new Size(176, 33);
			cmbType.TabIndex = 3;
			// 
			// lblAankomst
			// 
			lblAankomst.AutoSize = true;
			lblAankomst.Font = new Font("Segoe UI", 10.8F);
			lblAankomst.Location = new Point(29, 151);
			lblAankomst.Margin = new Padding(4, 0, 4, 0);
			lblAankomst.Name = "lblAankomst";
			lblAankomst.Size = new Size(119, 25);
			lblAankomst.TabIndex = 4;
			lblAankomst.Text = "Aankomstuur";
			// 
			// nudAankomst
			// 
			nudAankomst.Font = new Font("Segoe UI", 10.8F);
			nudAankomst.Location = new Point(175, 145);
			nudAankomst.Margin = new Padding(4, 4, 4, 4);
			nudAankomst.Maximum = new decimal(new int[] { 23, 0, 0, 0 });
			nudAankomst.Name = "nudAankomst";
			nudAankomst.Size = new Size(101, 31);
			nudAankomst.TabIndex = 5;
			// 
			// btnBereken
			// 
			btnBereken.Font = new Font("Segoe UI", 10.8F);
			btnBereken.Location = new Point(29, 202);
			btnBereken.Margin = new Padding(4, 4, 4, 4);
			btnBereken.Name = "btnBereken";
			btnBereken.Size = new Size(338, 79);
			btnBereken.TabIndex = 6;
			btnBereken.Text = "Bereken Ticket";
			btnBereken.UseVisualStyleBackColor = true;
			btnBereken.Click += btnBereken_Click;
			// 
			// txtResultaat
			// 
			txtResultaat.Font = new Font("Segoe UI", 10.8F);
			txtResultaat.Location = new Point(29, 289);
			txtResultaat.Margin = new Padding(4, 4, 4, 4);
			txtResultaat.Multiline = true;
			txtResultaat.Name = "txtResultaat";
			txtResultaat.ReadOnly = true;
			txtResultaat.ScrollBars = ScrollBars.Vertical;
			txtResultaat.Size = new Size(335, 258);
			txtResultaat.TabIndex = 7;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(422, 579);
			Controls.Add(txtResultaat);
			Controls.Add(btnBereken);
			Controls.Add(nudAankomst);
			Controls.Add(lblAankomst);
			Controls.Add(cmbType);
			Controls.Add(lblType);
			Controls.Add(nudUren);
			Controls.Add(lblUren);
			Font = new Font("Segoe UI", 10.8F);
			Margin = new Padding(4, 4, 4, 4);
			Name = "Form1";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Parkeergarage- Ticket Automaat";
			((System.ComponentModel.ISupportInitialize)nudUren).EndInit();
			((System.ComponentModel.ISupportInitialize)nudAankomst).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblUren;
		private NumericUpDown nudUren;
		private Label lblType;
		private ComboBox cmbType;
		private Label lblAankomst;
		private NumericUpDown nudAankomst;
		private Button btnBereken;
		private TextBox txtResultaat;
	}
}
