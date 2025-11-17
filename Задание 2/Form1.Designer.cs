namespace Задание_2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button ViewWeatherButton;
            this.PlacesListBox = new System.Windows.Forms.ListBox();
            this.WeatherLabel = new System.Windows.Forms.Label();
            ViewWeatherButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ViewWeatherButton
            // 
            ViewWeatherButton.Location = new System.Drawing.Point(500, 369);
            ViewWeatherButton.Name = "ViewWeatherButton";
            ViewWeatherButton.Size = new System.Drawing.Size(350, 150);
            ViewWeatherButton.TabIndex = 0;
            ViewWeatherButton.Text = "Просмотр погоды";
            ViewWeatherButton.UseVisualStyleBackColor = true;
            ViewWeatherButton.Click += new System.EventHandler(this.btnClickMe_Click);
            // 
            // PlacesListBox
            // 
            this.PlacesListBox.FormattingEnabled = true;
            this.PlacesListBox.ItemHeight = 20;
            this.PlacesListBox.Location = new System.Drawing.Point(35, 35);
            this.PlacesListBox.Name = "PlacesListBox";
            this.PlacesListBox.Size = new System.Drawing.Size(400, 484);
            this.PlacesListBox.TabIndex = 2;
            this.PlacesListBox.SelectedIndexChanged += new System.EventHandler(this.PlacesListBox_SelectedIndexChanged);
            // 
            // WeatherLabel
            // 
            this.WeatherLabel.AutoSize = true;
            this.WeatherLabel.Location = new System.Drawing.Point(500, 35);
            this.WeatherLabel.Name = "WeatherLabel";
            this.WeatherLabel.Size = new System.Drawing.Size(0, 20);
            this.WeatherLabel.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 544);
            this.Controls.Add(this.WeatherLabel);
            this.Controls.Add(this.PlacesListBox);
            this.Controls.Add(ViewWeatherButton);
            this.Name = "Form1";
            this.Text = "Погода в мире";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListBox PlacesListBox;
        private System.Windows.Forms.Label WeatherLabel;
    }
}

