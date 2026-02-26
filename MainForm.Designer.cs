
namespace Tournament
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.addPlayerButton = new System.Windows.Forms.Button();
            this.firstGroupListbox = new System.Windows.Forms.ListBox();
            this.firstGroupRemovePlayerButton = new System.Windows.Forms.Button();
            this.addPlayerTextbox = new System.Windows.Forms.TextBox();
            this.firstGroupClearButton = new System.Windows.Forms.Button();
            this.secondGroupListbox = new System.Windows.Forms.ListBox();
            this.secondGroupRemovePlayerButton = new System.Windows.Forms.Button();
            this.secondGroupClearButton = new System.Windows.Forms.Button();
            this.thirdGroupListbox = new System.Windows.Forms.ListBox();
            this.thirdGroupRemovePlayerButton = new System.Windows.Forms.Button();
            this.thirdGroupClearButton = new System.Windows.Forms.Button();
            this.fourthGroupListbox = new System.Windows.Forms.ListBox();
            this.fourthGroupRemovePlayerButton = new System.Windows.Forms.Button();
            this.fourthGroupClearButton = new System.Windows.Forms.Button();
            this.fifthGroupListbox = new System.Windows.Forms.ListBox();
            this.fifthGroupRemovePlayerButton = new System.Windows.Forms.Button();
            this.fifthGroupClearButton = new System.Windows.Forms.Button();
            this.playerGroupCombobox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.countPlayerTitleLabel = new System.Windows.Forms.Label();
            this.createPairsButton = new System.Windows.Forms.Button();
            this.allPlayersListbox = new System.Windows.Forms.ListBox();
            this.countPlayersLabel = new System.Windows.Forms.Label();
            this.updateListsButton = new System.Windows.Forms.Button();
            this.form1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.form1BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.form1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.form1BindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ФИО участника";
            // 
            // addPlayerButton
            // 
            this.addPlayerButton.Location = new System.Drawing.Point(16, 61);
            this.addPlayerButton.Name = "addPlayerButton";
            this.addPlayerButton.Size = new System.Drawing.Size(75, 23);
            this.addPlayerButton.TabIndex = 1;
            this.addPlayerButton.Text = "Добавить";
            this.addPlayerButton.UseVisualStyleBackColor = true;
            this.addPlayerButton.Click += new System.EventHandler(this.addPlayerButton_Click);
            // 
            // firstGroupListbox
            // 
            this.firstGroupListbox.FormattingEnabled = true;
            this.firstGroupListbox.Location = new System.Drawing.Point(18, 112);
            this.firstGroupListbox.Name = "firstGroupListbox";
            this.firstGroupListbox.Size = new System.Drawing.Size(134, 95);
            this.firstGroupListbox.TabIndex = 2;
            // 
            // firstGroupRemovePlayerButton
            // 
            this.firstGroupRemovePlayerButton.Location = new System.Drawing.Point(18, 213);
            this.firstGroupRemovePlayerButton.Name = "firstGroupRemovePlayerButton";
            this.firstGroupRemovePlayerButton.Size = new System.Drawing.Size(61, 23);
            this.firstGroupRemovePlayerButton.TabIndex = 3;
            this.firstGroupRemovePlayerButton.Text = "Удалить";
            this.firstGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.firstGroupRemovePlayerButton.Click += new System.EventHandler(this.firstGroupRemovePlayerButton_Click);
            // 
            // addPlayerTextbox
            // 
            this.addPlayerTextbox.Location = new System.Drawing.Point(16, 35);
            this.addPlayerTextbox.Name = "addPlayerTextbox";
            this.addPlayerTextbox.Size = new System.Drawing.Size(100, 20);
            this.addPlayerTextbox.TabIndex = 4;
            // 
            // firstGroupClearButton
            // 
            this.firstGroupClearButton.Location = new System.Drawing.Point(81, 213);
            this.firstGroupClearButton.Name = "firstGroupClearButton";
            this.firstGroupClearButton.Size = new System.Drawing.Size(71, 23);
            this.firstGroupClearButton.TabIndex = 3;
            this.firstGroupClearButton.Text = "Очистить";
            this.firstGroupClearButton.UseVisualStyleBackColor = true;
            this.firstGroupClearButton.Click += new System.EventHandler(this.firstGroupClearButton_Click);
            // 
            // secondGroupListbox
            // 
            this.secondGroupListbox.FormattingEnabled = true;
            this.secondGroupListbox.Location = new System.Drawing.Point(177, 112);
            this.secondGroupListbox.Name = "secondGroupListbox";
            this.secondGroupListbox.Size = new System.Drawing.Size(134, 95);
            this.secondGroupListbox.TabIndex = 2;
            // 
            // secondGroupRemovePlayerButton
            // 
            this.secondGroupRemovePlayerButton.Location = new System.Drawing.Point(177, 213);
            this.secondGroupRemovePlayerButton.Name = "secondGroupRemovePlayerButton";
            this.secondGroupRemovePlayerButton.Size = new System.Drawing.Size(61, 23);
            this.secondGroupRemovePlayerButton.TabIndex = 3;
            this.secondGroupRemovePlayerButton.Text = "Удалить";
            this.secondGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.secondGroupRemovePlayerButton.Click += new System.EventHandler(this.secondGroupRemovePlayerButton_Click);
            // 
            // secondGroupClearButton
            // 
            this.secondGroupClearButton.Location = new System.Drawing.Point(240, 213);
            this.secondGroupClearButton.Name = "secondGroupClearButton";
            this.secondGroupClearButton.Size = new System.Drawing.Size(71, 23);
            this.secondGroupClearButton.TabIndex = 3;
            this.secondGroupClearButton.Text = "Очистить";
            this.secondGroupClearButton.UseVisualStyleBackColor = true;
            this.secondGroupClearButton.Click += new System.EventHandler(this.secondGroypClearButton_Click);
            // 
            // thirdGroupListbox
            // 
            this.thirdGroupListbox.FormattingEnabled = true;
            this.thirdGroupListbox.Location = new System.Drawing.Point(337, 112);
            this.thirdGroupListbox.Name = "thirdGroupListbox";
            this.thirdGroupListbox.Size = new System.Drawing.Size(134, 95);
            this.thirdGroupListbox.TabIndex = 2;
            // 
            // thirdGroupRemovePlayerButton
            // 
            this.thirdGroupRemovePlayerButton.Location = new System.Drawing.Point(337, 213);
            this.thirdGroupRemovePlayerButton.Name = "thirdGroupRemovePlayerButton";
            this.thirdGroupRemovePlayerButton.Size = new System.Drawing.Size(61, 23);
            this.thirdGroupRemovePlayerButton.TabIndex = 3;
            this.thirdGroupRemovePlayerButton.Text = "Удалить";
            this.thirdGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.thirdGroupRemovePlayerButton.Click += new System.EventHandler(this.thirdGroypRemovePlayerButton_Click);
            // 
            // thirdGroupClearButton
            // 
            this.thirdGroupClearButton.Location = new System.Drawing.Point(400, 213);
            this.thirdGroupClearButton.Name = "thirdGroupClearButton";
            this.thirdGroupClearButton.Size = new System.Drawing.Size(71, 23);
            this.thirdGroupClearButton.TabIndex = 3;
            this.thirdGroupClearButton.Text = "Очистить";
            this.thirdGroupClearButton.UseVisualStyleBackColor = true;
            this.thirdGroupClearButton.Click += new System.EventHandler(this.thirdGroupClearButton_Click);
            // 
            // fourthGroupListbox
            // 
            this.fourthGroupListbox.FormattingEnabled = true;
            this.fourthGroupListbox.Location = new System.Drawing.Point(500, 112);
            this.fourthGroupListbox.Name = "fourthGroupListbox";
            this.fourthGroupListbox.Size = new System.Drawing.Size(134, 95);
            this.fourthGroupListbox.TabIndex = 2;
            // 
            // fourthGroupRemovePlayerButton
            // 
            this.fourthGroupRemovePlayerButton.Location = new System.Drawing.Point(500, 213);
            this.fourthGroupRemovePlayerButton.Name = "fourthGroupRemovePlayerButton";
            this.fourthGroupRemovePlayerButton.Size = new System.Drawing.Size(61, 23);
            this.fourthGroupRemovePlayerButton.TabIndex = 3;
            this.fourthGroupRemovePlayerButton.Text = "Удалить";
            this.fourthGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.fourthGroupRemovePlayerButton.Click += new System.EventHandler(this.fourthGroupRemovePlayerButton_Click);
            // 
            // fourthGroupClearButton
            // 
            this.fourthGroupClearButton.Location = new System.Drawing.Point(563, 213);
            this.fourthGroupClearButton.Name = "fourthGroupClearButton";
            this.fourthGroupClearButton.Size = new System.Drawing.Size(71, 23);
            this.fourthGroupClearButton.TabIndex = 3;
            this.fourthGroupClearButton.Text = "Очистить";
            this.fourthGroupClearButton.UseVisualStyleBackColor = true;
            this.fourthGroupClearButton.Click += new System.EventHandler(this.fourthGroupClearButton_Click);
            // 
            // fifthGroupListbox
            // 
            this.fifthGroupListbox.FormattingEnabled = true;
            this.fifthGroupListbox.Location = new System.Drawing.Point(656, 112);
            this.fifthGroupListbox.Name = "fifthGroupListbox";
            this.fifthGroupListbox.Size = new System.Drawing.Size(134, 95);
            this.fifthGroupListbox.TabIndex = 2;
            // 
            // fifthGroupRemovePlayerButton
            // 
            this.fifthGroupRemovePlayerButton.Location = new System.Drawing.Point(656, 213);
            this.fifthGroupRemovePlayerButton.Name = "fifthGroupRemovePlayerButton";
            this.fifthGroupRemovePlayerButton.Size = new System.Drawing.Size(61, 23);
            this.fifthGroupRemovePlayerButton.TabIndex = 3;
            this.fifthGroupRemovePlayerButton.Text = "Удалить";
            this.fifthGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.fifthGroupRemovePlayerButton.Click += new System.EventHandler(this.fifthGroupRemovePlayerButton_Click);
            // 
            // fifthGroupClearButton
            // 
            this.fifthGroupClearButton.Location = new System.Drawing.Point(719, 213);
            this.fifthGroupClearButton.Name = "fifthGroupClearButton";
            this.fifthGroupClearButton.Size = new System.Drawing.Size(71, 23);
            this.fifthGroupClearButton.TabIndex = 3;
            this.fifthGroupClearButton.Text = "Очистить";
            this.fifthGroupClearButton.UseVisualStyleBackColor = true;
            this.fifthGroupClearButton.Click += new System.EventHandler(this.fifthGroupClearButton_Click);
            // 
            // playerGroupCombobox
            // 
            this.playerGroupCombobox.DisplayMember = "0";
            this.playerGroupCombobox.FormattingEnabled = true;
            this.playerGroupCombobox.Items.AddRange(new object[] {
            "Группа 1",
            "Группа 2",
            "Группа 3",
            "Группа 4",
            "Группа 5"});
            this.playerGroupCombobox.Location = new System.Drawing.Point(135, 34);
            this.playerGroupCombobox.Name = "playerGroupCombobox";
            this.playerGroupCombobox.Size = new System.Drawing.Size(121, 21);
            this.playerGroupCombobox.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Группа 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(174, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Группа 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(334, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Группа 3";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(497, 93);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Группа 4";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(653, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Группа 5";
            // 
            // countPlayerTitleLabel
            // 
            this.countPlayerTitleLabel.AutoSize = true;
            this.countPlayerTitleLabel.Location = new System.Drawing.Point(273, 13);
            this.countPlayerTitleLabel.Name = "countPlayerTitleLabel";
            this.countPlayerTitleLabel.Size = new System.Drawing.Size(126, 13);
            this.countPlayerTitleLabel.TabIndex = 0;
            this.countPlayerTitleLabel.Text = "Количество участников";
            // 
            // createPairsButton
            // 
            this.createPairsButton.Location = new System.Drawing.Point(337, 406);
            this.createPairsButton.Name = "createPairsButton";
            this.createPairsButton.Size = new System.Drawing.Size(146, 23);
            this.createPairsButton.TabIndex = 9;
            this.createPairsButton.Text = "Создать таблицу";
            this.createPairsButton.UseVisualStyleBackColor = true;
            this.createPairsButton.Click += new System.EventHandler(this.CreatePairsButton_Click);
            // 
            // allPlayersListbox
            // 
            this.allPlayersListbox.FormattingEnabled = true;
            this.allPlayersListbox.Location = new System.Drawing.Point(16, 256);
            this.allPlayersListbox.Name = "allPlayersListbox";
            this.allPlayersListbox.Size = new System.Drawing.Size(136, 173);
            this.allPlayersListbox.TabIndex = 10;
            // 
            // countPlayersLabel
            // 
            this.countPlayersLabel.AutoSize = true;
            this.countPlayersLabel.Location = new System.Drawing.Point(276, 42);
            this.countPlayersLabel.Name = "countPlayersLabel";
            this.countPlayersLabel.Size = new System.Drawing.Size(35, 13);
            this.countPlayersLabel.TabIndex = 11;
            this.countPlayersLabel.Text = "label8";
            // 
            // updateListsButton
            // 
            this.updateListsButton.Location = new System.Drawing.Point(446, 35);
            this.updateListsButton.Name = "updateListsButton";
            this.updateListsButton.Size = new System.Drawing.Size(115, 23);
            this.updateListsButton.TabIndex = 12;
            this.updateListsButton.Text = "Обновить списки";
            this.updateListsButton.UseVisualStyleBackColor = true;
            this.updateListsButton.Click += new System.EventHandler(this.updateListsButton_Click);
            // 
            // form1BindingSource
            // 
            this.form1BindingSource.DataSource = typeof(Tournament.MainForm);
            // 
            // form1BindingSource1
            // 
            this.form1BindingSource1.DataSource = typeof(Tournament.MainForm);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.updateListsButton);
            this.Controls.Add(this.countPlayersLabel);
            this.Controls.Add(this.allPlayersListbox);
            this.Controls.Add(this.createPairsButton);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.playerGroupCombobox);
            this.Controls.Add(this.addPlayerTextbox);
            this.Controls.Add(this.fifthGroupClearButton);
            this.Controls.Add(this.fourthGroupClearButton);
            this.Controls.Add(this.thirdGroupClearButton);
            this.Controls.Add(this.secondGroupClearButton);
            this.Controls.Add(this.firstGroupClearButton);
            this.Controls.Add(this.fifthGroupRemovePlayerButton);
            this.Controls.Add(this.fourthGroupRemovePlayerButton);
            this.Controls.Add(this.thirdGroupRemovePlayerButton);
            this.Controls.Add(this.secondGroupRemovePlayerButton);
            this.Controls.Add(this.firstGroupRemovePlayerButton);
            this.Controls.Add(this.fifthGroupListbox);
            this.Controls.Add(this.fourthGroupListbox);
            this.Controls.Add(this.thirdGroupListbox);
            this.Controls.Add(this.secondGroupListbox);
            this.Controls.Add(this.firstGroupListbox);
            this.Controls.Add(this.addPlayerButton);
            this.Controls.Add(this.countPlayerTitleLabel);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.form1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.form1BindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button addPlayerButton;
        private System.Windows.Forms.ListBox firstGroupListbox;
        private System.Windows.Forms.Button firstGroupRemovePlayerButton;
        private System.Windows.Forms.TextBox addPlayerTextbox;
        private System.Windows.Forms.Button firstGroupClearButton;
        private System.Windows.Forms.ListBox secondGroupListbox;
        private System.Windows.Forms.Button secondGroupRemovePlayerButton;
        private System.Windows.Forms.Button secondGroupClearButton;
        private System.Windows.Forms.ListBox thirdGroupListbox;
        private System.Windows.Forms.Button thirdGroupRemovePlayerButton;
        private System.Windows.Forms.Button thirdGroupClearButton;
        private System.Windows.Forms.ListBox fourthGroupListbox;
        private System.Windows.Forms.Button fourthGroupRemovePlayerButton;
        private System.Windows.Forms.Button fourthGroupClearButton;
        private System.Windows.Forms.ListBox fifthGroupListbox;
        private System.Windows.Forms.Button fifthGroupRemovePlayerButton;
        private System.Windows.Forms.Button fifthGroupClearButton;
        private System.Windows.Forms.ComboBox playerGroupCombobox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label countPlayerTitleLabel;
        private System.Windows.Forms.Button createPairsButton;
        private System.Windows.Forms.ListBox allPlayersListbox;
        private System.Windows.Forms.BindingSource form1BindingSource1;
        private System.Windows.Forms.BindingSource form1BindingSource;
        private System.Windows.Forms.Label countPlayersLabel;
        private System.Windows.Forms.Button updateListsButton;
    }
}

