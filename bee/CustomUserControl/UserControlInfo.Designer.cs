namespace bee.CustomUserControl
{
    partial class UserControlInfo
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.FIOLabel = new System.Windows.Forms.Label();
            this.GenderLabel = new System.Windows.Forms.Label();
            this.BirthDateLabel = new System.Windows.Forms.Label();
            this.StopQuantityabel = new System.Windows.Forms.Label();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.HistoryButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FIOLabel
            // 
            this.FIOLabel.AutoSize = true;
            this.FIOLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FIOLabel.Location = new System.Drawing.Point(24, 24);
            this.FIOLabel.Name = "FIOLabel";
            this.FIOLabel.Size = new System.Drawing.Size(45, 17);
            this.FIOLabel.TabIndex = 0;
            this.FIOLabel.Text = "ФИО: ";
            this.FIOLabel.Click += new System.EventHandler(this.FIOLabel_Click);
            // 
            // GenderLabel
            // 
            this.GenderLabel.AutoSize = true;
            this.GenderLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.GenderLabel.Location = new System.Drawing.Point(24, 53);
            this.GenderLabel.Name = "GenderLabel";
            this.GenderLabel.Size = new System.Drawing.Size(40, 17);
            this.GenderLabel.TabIndex = 1;
            this.GenderLabel.Text = "Пол: ";
            this.GenderLabel.Click += new System.EventHandler(this.FIOLabel_Click);
            // 
            // BirthDateLabel
            // 
            this.BirthDateLabel.AutoSize = true;
            this.BirthDateLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BirthDateLabel.Location = new System.Drawing.Point(24, 82);
            this.BirthDateLabel.Name = "BirthDateLabel";
            this.BirthDateLabel.Size = new System.Drawing.Size(112, 17);
            this.BirthDateLabel.TabIndex = 2;
            this.BirthDateLabel.Text = "Дата рождения: ";
            this.BirthDateLabel.Click += new System.EventHandler(this.FIOLabel_Click);
            // 
            // StopQuantityabel
            // 
            this.StopQuantityabel.AutoSize = true;
            this.StopQuantityabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StopQuantityabel.Location = new System.Drawing.Point(24, 111);
            this.StopQuantityabel.Name = "StopQuantityabel";
            this.StopQuantityabel.Size = new System.Drawing.Size(187, 17);
            this.StopQuantityabel.TabIndex = 3;
            this.StopQuantityabel.Text = "Сколько раз останавливлся: ";
            this.StopQuantityabel.Click += new System.EventHandler(this.FIOLabel_Click);
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StatusLabel.Location = new System.Drawing.Point(351, 24);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(55, 17);
            this.StatusLabel.TabIndex = 4;
            this.StatusLabel.Text = "Статус: ";
            this.StatusLabel.Click += new System.EventHandler(this.FIOLabel_Click);
            // 
            // HistoryButton
            // 
            this.HistoryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(100)))), ((int)(((byte)(254)))));
            this.HistoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.HistoryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HistoryButton.ForeColor = System.Drawing.Color.White;
            this.HistoryButton.Location = new System.Drawing.Point(612, 102);
            this.HistoryButton.Name = "HistoryButton";
            this.HistoryButton.Size = new System.Drawing.Size(82, 25);
            this.HistoryButton.TabIndex = 5;
            this.HistoryButton.Text = "История";
            this.HistoryButton.UseVisualStyleBackColor = false;
            this.HistoryButton.Click += new System.EventHandler(this.HistoryButton_Click);
            // 
            // UserControlInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(254)))), ((int)(((byte)(57)))));
            this.Controls.Add(this.HistoryButton);
            this.Controls.Add(this.StatusLabel);
            this.Controls.Add(this.StopQuantityabel);
            this.Controls.Add(this.BirthDateLabel);
            this.Controls.Add(this.GenderLabel);
            this.Controls.Add(this.FIOLabel);
            this.Margin = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.Name = "UserControlInfo";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Size = new System.Drawing.Size(717, 150);
            this.Click += new System.EventHandler(this.FIOLabel_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label FIOLabel;
        private System.Windows.Forms.Label GenderLabel;
        private System.Windows.Forms.Label BirthDateLabel;
        private System.Windows.Forms.Label StopQuantityabel;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.Button HistoryButton;
    }
}
