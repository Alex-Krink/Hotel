namespace Hotel
{
    partial class AdminForm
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
            this.UserlistBox = new System.Windows.Forms.ListBox();
            this.EditUserButton = new System.Windows.Forms.Button();
            this.AddNewUserButton = new System.Windows.Forms.Button();
            this.ChangeStatusButton = new System.Windows.Forms.Button();
            this.DeleteUserButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // UserlistBox
            // 
            this.UserlistBox.FormattingEnabled = true;
            this.UserlistBox.ItemHeight = 16;
            this.UserlistBox.Location = new System.Drawing.Point(58, 48);
            this.UserlistBox.Name = "UserlistBox";
            this.UserlistBox.Size = new System.Drawing.Size(268, 164);
            this.UserlistBox.TabIndex = 0;
            this.UserlistBox.SelectedIndexChanged += new System.EventHandler(this.UserlistBox_SelectedIndexChanged);
            // 
            // EditUserButton
            // 
            this.EditUserButton.Location = new System.Drawing.Point(58, 301);
            this.EditUserButton.Name = "EditUserButton";
            this.EditUserButton.Size = new System.Drawing.Size(268, 58);
            this.EditUserButton.TabIndex = 1;
            this.EditUserButton.Text = "редактировать пользователя";
            this.EditUserButton.UseVisualStyleBackColor = true;
            this.EditUserButton.Click += new System.EventHandler(this.EditUserButton_Click);
            // 
            // AddNewUserButton
            // 
            this.AddNewUserButton.Location = new System.Drawing.Point(58, 237);
            this.AddNewUserButton.Name = "AddNewUserButton";
            this.AddNewUserButton.Size = new System.Drawing.Size(268, 58);
            this.AddNewUserButton.TabIndex = 1;
            this.AddNewUserButton.Text = "добавить пользователя";
            this.AddNewUserButton.UseVisualStyleBackColor = true;
            this.AddNewUserButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // ChangeStatusButton
            // 
            this.ChangeStatusButton.Location = new System.Drawing.Point(58, 433);
            this.ChangeStatusButton.Name = "ChangeStatusButton";
            this.ChangeStatusButton.Size = new System.Drawing.Size(268, 58);
            this.ChangeStatusButton.TabIndex = 1;
            this.ChangeStatusButton.Text = "сменить статус блокировки";
            this.ChangeStatusButton.UseVisualStyleBackColor = true;
            this.ChangeStatusButton.Click += new System.EventHandler(this.ChangeStatusButton_Click);
            // 
            // DeleteUserButton
            // 
            this.DeleteUserButton.Location = new System.Drawing.Point(58, 369);
            this.DeleteUserButton.Name = "DeleteUserButton";
            this.DeleteUserButton.Size = new System.Drawing.Size(268, 58);
            this.DeleteUserButton.TabIndex = 1;
            this.DeleteUserButton.Text = "удалить пользователя";
            this.DeleteUserButton.UseVisualStyleBackColor = true;
            this.DeleteUserButton.Click += new System.EventHandler(this.DeleteUserButton_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 495);
            this.Controls.Add(this.DeleteUserButton);
            this.Controls.Add(this.AddNewUserButton);
            this.Controls.Add(this.ChangeStatusButton);
            this.Controls.Add(this.EditUserButton);
            this.Controls.Add(this.UserlistBox);
            this.Name = "AdminForm";
            this.Text = "окно администратора ";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox UserlistBox;
        private System.Windows.Forms.Button EditUserButton;
        private System.Windows.Forms.Button AddNewUserButton;
        private System.Windows.Forms.Button ChangeStatusButton;
        private System.Windows.Forms.Button DeleteUserButton;
    }
}