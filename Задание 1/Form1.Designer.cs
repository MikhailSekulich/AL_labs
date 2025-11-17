namespace Задание_1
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
            this.TickersListBox = new System.Windows.Forms.ListBox();
            this.CheckPriceButton = new System.Windows.Forms.Button();
            this.ShowStateLabel = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // TickersListBox
            // 
            this.TickersListBox.FormattingEnabled = true;
            this.TickersListBox.ItemHeight = 20;
            this.TickersListBox.Location = new System.Drawing.Point(35, 35);
            this.TickersListBox.Name = "TickersListBox";
            this.TickersListBox.Size = new System.Drawing.Size(400, 484);
            this.TickersListBox.TabIndex = 0;
            this.TickersListBox.SelectedIndexChanged += new System.EventHandler(this.TickersListBox_SelectedIndexChanged);
            // 
            // CheckPriceButton
            // 
            this.CheckPriceButton.Location = new System.Drawing.Point(500, 369);
            this.CheckPriceButton.Name = "CheckPriceButton";
            this.CheckPriceButton.Size = new System.Drawing.Size(350, 150);
            this.CheckPriceButton.TabIndex = 1;
            this.CheckPriceButton.Text = "Сравнить стоимость";
            this.CheckPriceButton.UseVisualStyleBackColor = true;
            this.CheckPriceButton.Click += new System.EventHandler(this.CheckPriceButton_Click);
            // 
            // ShowStateLabel
            // 
            this.ShowStateLabel.AutoSize = true;
            this.ShowStateLabel.Location = new System.Drawing.Point(500, 35);
            this.ShowStateLabel.Name = "ShowStateLabel";
            this.ShowStateLabel.Size = new System.Drawing.Size(94, 20);
            this.ShowStateLabel.TabIndex = 2;
            this.ShowStateLabel.Text = "Hello World!";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(584, 308);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(266, 26);
            this.dateTimePicker2.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(496, 308);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Дата 2";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(496, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Дата 1";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(584, 247);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(266, 26);
            this.dateTimePicker1.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 544);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.ShowStateLabel);
            this.Controls.Add(this.CheckPriceButton);
            this.Controls.Add(this.TickersListBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox TickersListBox;
        private System.Windows.Forms.Button CheckPriceButton;
        private System.Windows.Forms.Label ShowStateLabel;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}

