namespace LAB10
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
            labelName = new Label();
            labelAge = new Label();
            textBoxName = new TextBox();
            textBoxAge = new TextBox();
            labelEvent = new Label();
            comboBoxEvent = new ComboBox();
            labelFormat = new Label();
            radioButtonOffline = new RadioButton();
            radioButtonOnline = new RadioButton();
            checkBoxNotifications = new CheckBox();
            buttonSubmit = new Button();
            buttonClear = new Button();
            labelResult = new Label();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(59, 44);
            labelName.Name = "labelName";
            labelName.Size = new Size(184, 32);
            labelName.TabIndex = 0;
            labelName.Text = "Имя участника:";
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Location = new Point(59, 121);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(105, 32);
            labelAge.TabIndex = 1;
            labelAge.Text = "Возраст:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(274, 42);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(200, 39);
            textBoxName.TabIndex = 2;
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(274, 121);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(200, 39);
            textBoxAge.TabIndex = 3;
            // 
            // labelEvent
            // 
            labelEvent.AutoSize = true;
            labelEvent.Location = new Point(59, 189);
            labelEvent.Name = "labelEvent";
            labelEvent.Size = new Size(173, 32);
            labelEvent.TabIndex = 4;
            labelEvent.Text = "Мероприятие:";
            // 
            // comboBoxEvent
            // 
            comboBoxEvent.FormattingEnabled = true;
            comboBoxEvent.Location = new Point(274, 189);
            comboBoxEvent.Name = "comboBoxEvent";
            comboBoxEvent.Size = new Size(242, 40);
            comboBoxEvent.TabIndex = 5;
            // 
            // labelFormat
            // 
            labelFormat.AutoSize = true;
            labelFormat.Location = new Point(59, 254);
            labelFormat.Name = "labelFormat";
            labelFormat.Size = new Size(195, 32);
            labelFormat.TabIndex = 6;
            labelFormat.Text = "Формат участия:";
            // 
            // radioButtonOffline
            // 
            radioButtonOffline.AutoSize = true;
            radioButtonOffline.Location = new Point(274, 252);
            radioButtonOffline.Name = "radioButtonOffline";
            radioButtonOffline.Size = new Size(105, 36);
            radioButtonOffline.TabIndex = 7;
            radioButtonOffline.TabStop = true;
            radioButtonOffline.Text = "Очно";
            radioButtonOffline.UseVisualStyleBackColor = true;
            // 
            // radioButtonOnline
            // 
            radioButtonOnline.AutoSize = true;
            radioButtonOnline.Location = new Point(385, 254);
            radioButtonOnline.Name = "radioButtonOnline";
            radioButtonOnline.Size = new Size(130, 36);
            radioButtonOnline.TabIndex = 8;
            radioButtonOnline.TabStop = true;
            radioButtonOnline.Text = "Онлайн";
            radioButtonOnline.UseVisualStyleBackColor = true;
            // 
            // checkBoxNotifications
            // 
            checkBoxNotifications.AutoSize = true;
            checkBoxNotifications.Location = new Point(59, 305);
            checkBoxNotifications.Name = "checkBoxNotifications";
            checkBoxNotifications.Size = new Size(305, 36);
            checkBoxNotifications.TabIndex = 9;
            checkBoxNotifications.Text = "Получать уведомления";
            checkBoxNotifications.UseVisualStyleBackColor = true;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(447, 403);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(150, 46);
            buttonSubmit.TabIndex = 10;
            buttonSubmit.Text = "Отправить анкету";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(629, 403);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(150, 46);
            buttonClear.TabIndex = 11;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(59, 353);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 32);
            labelResult.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResult);
            Controls.Add(buttonClear);
            Controls.Add(buttonSubmit);
            Controls.Add(checkBoxNotifications);
            Controls.Add(radioButtonOnline);
            Controls.Add(radioButtonOffline);
            Controls.Add(labelFormat);
            Controls.Add(comboBoxEvent);
            Controls.Add(labelEvent);
            Controls.Add(textBoxAge);
            Controls.Add(textBoxName);
            Controls.Add(labelAge);
            Controls.Add(labelName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private Label labelAge;
        private TextBox textBoxName;
        private TextBox textBoxAge;
        private Label labelEvent;
        private ComboBox comboBoxEvent;
        private Label labelFormat;
        private RadioButton radioButtonOffline;
        private RadioButton radioButtonOnline;
        private CheckBox checkBoxNotifications;
        private Button buttonSubmit;
        private Button buttonClear;
        private Label labelResult;
    }
}
