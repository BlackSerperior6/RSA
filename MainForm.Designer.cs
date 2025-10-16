namespace RSA
{
    partial class MainForm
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
            this.keyGroup = new System.Windows.Forms.GroupBox();
            this.generateKeysBtn = new System.Windows.Forms.Button();
            this.keySizeCombo = new System.Windows.Forms.ComboBox();
            this.publicKeyLabel = new System.Windows.Forms.Label();
            this.publicKeyBox = new System.Windows.Forms.TextBox();
            this.privateKeyLabel = new System.Windows.Forms.Label();
            this.privateKeyBox = new System.Windows.Forms.TextBox();
            this.encryptGroup = new System.Windows.Forms.GroupBox();
            this.inputLabel = new System.Windows.Forms.Label();
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.encryptBtn = new System.Windows.Forms.Button();
            this.encryptedLabel = new System.Windows.Forms.Label();
            this.encryptedTextBox = new System.Windows.Forms.TextBox();
            this.decryptGroup = new System.Windows.Forms.GroupBox();
            this.encryptedInputLabel = new System.Windows.Forms.Label();
            this.encryptedInputBox = new System.Windows.Forms.TextBox();
            this.decryptBtn = new System.Windows.Forms.Button();
            this.decryptedLabel = new System.Windows.Forms.Label();
            this.decryptedTextBox = new System.Windows.Forms.TextBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.keyGroup.SuspendLayout();
            this.encryptGroup.SuspendLayout();
            this.decryptGroup.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // keyGroup
            // 
            this.keyGroup.Controls.Add(this.generateKeysBtn);
            this.keyGroup.Controls.Add(this.keySizeCombo);
            this.keyGroup.Controls.Add(this.publicKeyLabel);
            this.keyGroup.Controls.Add(this.publicKeyBox);
            this.keyGroup.Controls.Add(this.privateKeyLabel);
            this.keyGroup.Controls.Add(this.privateKeyBox);
            this.keyGroup.Location = new System.Drawing.Point(12, 12);
            this.keyGroup.Name = "keyGroup";
            this.keyGroup.Size = new System.Drawing.Size(760, 120);
            this.keyGroup.TabIndex = 0;
            this.keyGroup.TabStop = false;
            this.keyGroup.Text = "Управление ключами";
            // 
            // generateKeysBtn
            // 
            this.generateKeysBtn.Location = new System.Drawing.Point(10, 25);
            this.generateKeysBtn.Name = "generateKeysBtn";
            this.generateKeysBtn.Size = new System.Drawing.Size(200, 30);
            this.generateKeysBtn.TabIndex = 0;
            this.generateKeysBtn.Text = "Сгенерировать новые ключи";
            this.generateKeysBtn.UseVisualStyleBackColor = true;
            this.generateKeysBtn.Click += new System.EventHandler(this.GenerateKeysBtn_Click);
            // 
            // keySizeCombo
            // 
            this.keySizeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.keySizeCombo.FormattingEnabled = true;
            this.keySizeCombo.Items.AddRange(new object[] {
            "256",
            "512",
            "1024",
            "2048"});
            this.keySizeCombo.Location = new System.Drawing.Point(220, 28);
            this.keySizeCombo.Name = "keySizeCombo";
            this.keySizeCombo.Size = new System.Drawing.Size(100, 21);
            this.keySizeCombo.TabIndex = 1;
            // 
            // publicKeyLabel
            // 
            this.publicKeyLabel.AutoSize = true;
            this.publicKeyLabel.Location = new System.Drawing.Point(10, 65);
            this.publicKeyLabel.Name = "publicKeyLabel";
            this.publicKeyLabel.Size = new System.Drawing.Size(101, 13);
            this.publicKeyLabel.TabIndex = 2;
            this.publicKeyLabel.Text = "Публичный ключ:";
            // 
            // publicKeyBox
            // 
            this.publicKeyBox.Location = new System.Drawing.Point(120, 62);
            this.publicKeyBox.Name = "publicKeyBox";
            this.publicKeyBox.ReadOnly = true;
            this.publicKeyBox.Size = new System.Drawing.Size(630, 20);
            this.publicKeyBox.TabIndex = 3;
            // 
            // privateKeyLabel
            // 
            this.privateKeyLabel.AutoSize = true;
            this.privateKeyLabel.Location = new System.Drawing.Point(10, 95);
            this.privateKeyLabel.Name = "privateKeyLabel";
            this.privateKeyLabel.Size = new System.Drawing.Size(104, 13);
            this.privateKeyLabel.TabIndex = 4;
            this.privateKeyLabel.Text = "Приватный ключ:";
            // 
            // privateKeyBox
            // 
            this.privateKeyBox.Location = new System.Drawing.Point(120, 92);
            this.privateKeyBox.Name = "privateKeyBox";
            this.privateKeyBox.ReadOnly = true;
            this.privateKeyBox.Size = new System.Drawing.Size(630, 20);
            this.privateKeyBox.TabIndex = 5;
            // 
            // encryptGroup
            // 
            this.encryptGroup.Controls.Add(this.inputLabel);
            this.encryptGroup.Controls.Add(this.inputTextBox);
            this.encryptGroup.Controls.Add(this.encryptBtn);
            this.encryptGroup.Controls.Add(this.encryptedLabel);
            this.encryptGroup.Controls.Add(this.encryptedTextBox);
            this.encryptGroup.Location = new System.Drawing.Point(12, 138);
            this.encryptGroup.Name = "encryptGroup";
            this.encryptGroup.Size = new System.Drawing.Size(760, 200);
            this.encryptGroup.TabIndex = 1;
            this.encryptGroup.TabStop = false;
            this.encryptGroup.Text = "Шифрование";
            // 
            // inputLabel
            // 
            this.inputLabel.AutoSize = true;
            this.inputLabel.Location = new System.Drawing.Point(10, 25);
            this.inputLabel.Name = "inputLabel";
            this.inputLabel.Size = new System.Drawing.Size(83, 13);
            this.inputLabel.TabIndex = 0;
            this.inputLabel.Text = "Исходный текст:";
            // 
            // inputTextBox
            // 
            this.inputTextBox.Location = new System.Drawing.Point(100, 22);
            this.inputTextBox.Multiline = true;
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.inputTextBox.Size = new System.Drawing.Size(520, 60);
            this.inputTextBox.TabIndex = 1;
            // 
            // encryptBtn
            // 
            this.encryptBtn.Location = new System.Drawing.Point(630, 22);
            this.encryptBtn.Name = "encryptBtn";
            this.encryptBtn.Size = new System.Drawing.Size(120, 30);
            this.encryptBtn.TabIndex = 2;
            this.encryptBtn.Text = "Зашифровать";
            this.encryptBtn.UseVisualStyleBackColor = true;
            this.encryptBtn.Click += new System.EventHandler(this.EncryptBtn_Click);
            // 
            // encryptedLabel
            // 
            this.encryptedLabel.AutoSize = true;
            this.encryptedLabel.Location = new System.Drawing.Point(10, 100);
            this.encryptedLabel.Name = "encryptedLabel";
            this.encryptedLabel.Size = new System.Drawing.Size(168, 13);
            this.encryptedLabel.TabIndex = 3;
            this.encryptedLabel.Text = "Зашифрованный текст (Base64):";
            // 
            // encryptedTextBox
            // 
            this.encryptedTextBox.Location = new System.Drawing.Point(10, 125);
            this.encryptedTextBox.Multiline = true;
            this.encryptedTextBox.Name = "encryptedTextBox";
            this.encryptedTextBox.ReadOnly = true;
            this.encryptedTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.encryptedTextBox.Size = new System.Drawing.Size(740, 60);
            this.encryptedTextBox.TabIndex = 4;
            // 
            // decryptGroup
            // 
            this.decryptGroup.Controls.Add(this.encryptedInputLabel);
            this.decryptGroup.Controls.Add(this.encryptedInputBox);
            this.decryptGroup.Controls.Add(this.decryptBtn);
            this.decryptGroup.Controls.Add(this.decryptedLabel);
            this.decryptGroup.Controls.Add(this.decryptedTextBox);
            this.decryptGroup.Location = new System.Drawing.Point(12, 344);
            this.decryptGroup.Name = "decryptGroup";
            this.decryptGroup.Size = new System.Drawing.Size(760, 150);
            this.decryptGroup.TabIndex = 2;
            this.decryptGroup.TabStop = false;
            this.decryptGroup.Text = "Дешифрование";
            // 
            // encryptedInputLabel
            // 
            this.encryptedInputLabel.AutoSize = true;
            this.encryptedInputLabel.Location = new System.Drawing.Point(10, 25);
            this.encryptedInputLabel.Name = "encryptedInputLabel";
            this.encryptedInputLabel.Size = new System.Drawing.Size(168, 13);
            this.encryptedInputLabel.TabIndex = 0;
            this.encryptedInputLabel.Text = "Зашифрованные данные (Base64):";
            // 
            // encryptedInputBox
            // 
            this.encryptedInputBox.Location = new System.Drawing.Point(10, 50);
            this.encryptedInputBox.Multiline = true;
            this.encryptedInputBox.Name = "encryptedInputBox";
            this.encryptedInputBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.encryptedInputBox.Size = new System.Drawing.Size(600, 40);
            this.encryptedInputBox.TabIndex = 1;
            // 
            // decryptBtn
            // 
            this.decryptBtn.Location = new System.Drawing.Point(620, 45);
            this.decryptBtn.Name = "decryptBtn";
            this.decryptBtn.Size = new System.Drawing.Size(120, 30);
            this.decryptBtn.TabIndex = 2;
            this.decryptBtn.Text = "Расшифровать";
            this.decryptBtn.UseVisualStyleBackColor = true;
            this.decryptBtn.Click += new System.EventHandler(this.DecryptBtn_Click);
            // 
            // decryptedLabel
            // 
            this.decryptedLabel.AutoSize = true;
            this.decryptedLabel.Location = new System.Drawing.Point(10, 105);
            this.decryptedLabel.Name = "decryptedLabel";
            this.decryptedLabel.Size = new System.Drawing.Size(118, 13);
            this.decryptedLabel.TabIndex = 3;
            this.decryptedLabel.Text = "Расшифрованный текст:";
            // 
            // decryptedTextBox
            // 
            this.decryptedTextBox.Location = new System.Drawing.Point(140, 102);
            this.decryptedTextBox.Name = "decryptedTextBox";
            this.decryptedTextBox.ReadOnly = true;
            this.decryptedTextBox.Size = new System.Drawing.Size(600, 20);
            this.decryptedTextBox.TabIndex = 4;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 507);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(784, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(37, 17);
            this.statusLabel.Text = "Готов";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 529);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.decryptGroup);
            this.Controls.Add(this.encryptGroup);
            this.Controls.Add(this.keyGroup);
            this.MinimumSize = new System.Drawing.Size(800, 568);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RSA Encryption Tool";
            this.keyGroup.ResumeLayout(false);
            this.keyGroup.PerformLayout();
            this.encryptGroup.ResumeLayout(false);
            this.encryptGroup.PerformLayout();
            this.decryptGroup.ResumeLayout(false);
            this.decryptGroup.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox keyGroup;
        private System.Windows.Forms.Button generateKeysBtn;
        private System.Windows.Forms.ComboBox keySizeCombo;
        private System.Windows.Forms.Label publicKeyLabel;
        private System.Windows.Forms.TextBox publicKeyBox;
        private System.Windows.Forms.Label privateKeyLabel;
        private System.Windows.Forms.TextBox privateKeyBox;
        private System.Windows.Forms.GroupBox encryptGroup;
        private System.Windows.Forms.Label inputLabel;
        private System.Windows.Forms.TextBox inputTextBox;
        private System.Windows.Forms.Button encryptBtn;
        private System.Windows.Forms.Label encryptedLabel;
        private System.Windows.Forms.TextBox encryptedTextBox;
        private System.Windows.Forms.GroupBox decryptGroup;
        private System.Windows.Forms.Label encryptedInputLabel;
        private System.Windows.Forms.TextBox encryptedInputBox;
        private System.Windows.Forms.Button decryptBtn;
        private System.Windows.Forms.Label decryptedLabel;
        private System.Windows.Forms.TextBox decryptedTextBox;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}