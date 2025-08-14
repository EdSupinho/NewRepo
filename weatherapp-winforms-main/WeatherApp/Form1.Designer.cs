namespace WeatherApp
{
    partial class MainForm
    {
       
        private System.ComponentModel.IContainer components = null;

       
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
            txtCity = new TextBox();
            lblCity = new Label();
            lblDescription = new Label();
            lblTemperature = new Label();
            btnGetWeather = new Button();
            cboLanguage = new ComboBox();
            lblHumadity = new Label();
            lblPressure = new Label();
            lblCountry = new Label();
            SuspendLayout();
            // 
            // txtCity
            // 
            txtCity.Location = new Point(134, 96);
            txtCity.Margin = new Padding(3, 2, 3, 2);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(178, 23);
            txtCity.TabIndex = 0;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Location = new Point(204, 10);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(28, 15);
            lblCity.TabIndex = 1;
            lblCity.Text = "City";
            lblCity.Click += lblCity_Click;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(10, 42);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.Location = new Point(8, 10);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(73, 15);
            lblTemperature.TabIndex = 3;
            lblTemperature.Text = "Temperature";
            // 
            // btnGetWeather
            // 
            btnGetWeather.Location = new Point(10, 121);
            btnGetWeather.Margin = new Padding(3, 2, 3, 2);
            btnGetWeather.Name = "btnGetWeather";
            btnGetWeather.Size = new Size(301, 38);
            btnGetWeather.TabIndex = 4;
            btnGetWeather.Text = "Get-Weather";
            btnGetWeather.UseVisualStyleBackColor = true;
            btnGetWeather.Click += btnGetWeather_Click;
            // 
            // cboLanguage
            // 
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Location = new Point(10, 95);
            cboLanguage.Margin = new Padding(3, 2, 3, 2);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(119, 23);
            cboLanguage.TabIndex = 5;
            cboLanguage.Text = "Language";
            // 
            // lblHumadity
            // 
            lblHumadity.AutoSize = true;
            lblHumadity.Location = new Point(204, 68);
            lblHumadity.Name = "lblHumadity";
            lblHumadity.Size = new Size(60, 15);
            lblHumadity.TabIndex = 6;
            lblHumadity.Text = "Humadity";
            // 
            // lblPressure
            // 
            lblPressure.AutoSize = true;
            lblPressure.Location = new Point(10, 68);
            lblPressure.Name = "lblPressure";
            lblPressure.Size = new Size(51, 15);
            lblPressure.TabIndex = 7;
            lblPressure.Text = "Pressure";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(204, 42);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(50, 15);
            lblCountry.TabIndex = 8;
            lblCountry.Text = "Country";
            lblCountry.Click += lblCountry_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(325, 166);
            Controls.Add(lblCountry);
            Controls.Add(lblPressure);
            Controls.Add(lblHumadity);
            Controls.Add(cboLanguage);
            Controls.Add(btnGetWeather);
            Controls.Add(lblTemperature);
            Controls.Add(lblDescription);
            Controls.Add(lblCity);
            Controls.Add(txtCity);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "WeatherApp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCity;
        private Label lblCity;
        private Label lblDescription;
        private Label lblTemperature;
        private Button btnGetWeather;
        private ComboBox cboLanguage;
        private Label lblHumadity;
        private Label lblPressure;
        private Label lblCountry;
    }
}