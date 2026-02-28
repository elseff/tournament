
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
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
            this.createPairsButton = new System.Windows.Forms.Button();
            this.allPlayersListbox = new System.Windows.Forms.ListBox();
            this.countPlayersLabel = new System.Windows.Forms.Label();
            this.updateListsButton = new System.Windows.Forms.Button();
            this.byeAllocationModeListbox = new System.Windows.Forms.ListBox();
            this.byeAllocationModeTitleLabel = new System.Windows.Forms.Label();
            this.allPlayersTitleLabel = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.form1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.form1BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.form1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.form1BindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(213, 591);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "ФИО участника";
            // 
            // addPlayerButton
            // 
            this.addPlayerButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.addPlayerButton.Location = new System.Drawing.Point(235, 717);
            this.addPlayerButton.Name = "addPlayerButton";
            this.addPlayerButton.Size = new System.Drawing.Size(125, 33);
            this.addPlayerButton.TabIndex = 1;
            this.addPlayerButton.Text = "Добавить";
            this.addPlayerButton.UseVisualStyleBackColor = true;
            this.addPlayerButton.Click += new System.EventHandler(this.addPlayerButton_Click);
            // 
            // firstGroupListbox
            // 
            this.firstGroupListbox.BackColor = System.Drawing.Color.Honeydew;
            this.firstGroupListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.firstGroupListbox.ForeColor = System.Drawing.Color.Black;
            this.firstGroupListbox.FormattingEnabled = true;
            this.firstGroupListbox.ItemHeight = 18;
            this.firstGroupListbox.Location = new System.Drawing.Point(15, 25);
            this.firstGroupListbox.Name = "firstGroupListbox";
            this.firstGroupListbox.Size = new System.Drawing.Size(134, 256);
            this.firstGroupListbox.TabIndex = 2;
            // 
            // firstGroupRemovePlayerButton
            // 
            this.firstGroupRemovePlayerButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.firstGroupRemovePlayerButton.Location = new System.Drawing.Point(15, 288);
            this.firstGroupRemovePlayerButton.Name = "firstGroupRemovePlayerButton";
            this.firstGroupRemovePlayerButton.Size = new System.Drawing.Size(134, 30);
            this.firstGroupRemovePlayerButton.TabIndex = 3;
            this.firstGroupRemovePlayerButton.Text = "Удалить";
            this.firstGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.firstGroupRemovePlayerButton.Click += new System.EventHandler(this.firstGroupRemovePlayerButton_Click);
            // 
            // addPlayerTextbox
            // 
            this.addPlayerTextbox.BackColor = System.Drawing.Color.Honeydew;
            this.addPlayerTextbox.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.addPlayerTextbox.Location = new System.Drawing.Point(212, 620);
            this.addPlayerTextbox.Name = "addPlayerTextbox";
            this.addPlayerTextbox.Size = new System.Drawing.Size(168, 31);
            this.addPlayerTextbox.TabIndex = 4;
            // 
            // firstGroupClearButton
            // 
            this.firstGroupClearButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.firstGroupClearButton.Location = new System.Drawing.Point(17, 324);
            this.firstGroupClearButton.Name = "firstGroupClearButton";
            this.firstGroupClearButton.Size = new System.Drawing.Size(133, 30);
            this.firstGroupClearButton.TabIndex = 3;
            this.firstGroupClearButton.Text = "Очистить";
            this.firstGroupClearButton.UseVisualStyleBackColor = true;
            this.firstGroupClearButton.Click += new System.EventHandler(this.firstGroupClearButton_Click);
            // 
            // secondGroupListbox
            // 
            this.secondGroupListbox.BackColor = System.Drawing.Color.Honeydew;
            this.secondGroupListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.secondGroupListbox.ForeColor = System.Drawing.Color.Black;
            this.secondGroupListbox.FormattingEnabled = true;
            this.secondGroupListbox.ItemHeight = 18;
            this.secondGroupListbox.Location = new System.Drawing.Point(168, 25);
            this.secondGroupListbox.Name = "secondGroupListbox";
            this.secondGroupListbox.Size = new System.Drawing.Size(134, 256);
            this.secondGroupListbox.TabIndex = 2;
            // 
            // secondGroupRemovePlayerButton
            // 
            this.secondGroupRemovePlayerButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.secondGroupRemovePlayerButton.Location = new System.Drawing.Point(168, 288);
            this.secondGroupRemovePlayerButton.Name = "secondGroupRemovePlayerButton";
            this.secondGroupRemovePlayerButton.Size = new System.Drawing.Size(134, 30);
            this.secondGroupRemovePlayerButton.TabIndex = 3;
            this.secondGroupRemovePlayerButton.Text = "Удалить";
            this.secondGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.secondGroupRemovePlayerButton.Click += new System.EventHandler(this.secondGroupRemovePlayerButton_Click);
            // 
            // secondGroupClearButton
            // 
            this.secondGroupClearButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.secondGroupClearButton.Location = new System.Drawing.Point(168, 324);
            this.secondGroupClearButton.Name = "secondGroupClearButton";
            this.secondGroupClearButton.Size = new System.Drawing.Size(133, 30);
            this.secondGroupClearButton.TabIndex = 3;
            this.secondGroupClearButton.Text = "Очистить";
            this.secondGroupClearButton.UseVisualStyleBackColor = true;
            this.secondGroupClearButton.Click += new System.EventHandler(this.secondGroypClearButton_Click);
            // 
            // thirdGroupListbox
            // 
            this.thirdGroupListbox.BackColor = System.Drawing.Color.Honeydew;
            this.thirdGroupListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.thirdGroupListbox.ForeColor = System.Drawing.Color.Black;
            this.thirdGroupListbox.FormattingEnabled = true;
            this.thirdGroupListbox.ItemHeight = 18;
            this.thirdGroupListbox.Location = new System.Drawing.Point(323, 25);
            this.thirdGroupListbox.Name = "thirdGroupListbox";
            this.thirdGroupListbox.Size = new System.Drawing.Size(134, 256);
            this.thirdGroupListbox.TabIndex = 2;
            // 
            // thirdGroupRemovePlayerButton
            // 
            this.thirdGroupRemovePlayerButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.thirdGroupRemovePlayerButton.Location = new System.Drawing.Point(323, 288);
            this.thirdGroupRemovePlayerButton.Name = "thirdGroupRemovePlayerButton";
            this.thirdGroupRemovePlayerButton.Size = new System.Drawing.Size(134, 30);
            this.thirdGroupRemovePlayerButton.TabIndex = 3;
            this.thirdGroupRemovePlayerButton.Text = "Удалить";
            this.thirdGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.thirdGroupRemovePlayerButton.Click += new System.EventHandler(this.thirdGroypRemovePlayerButton_Click);
            // 
            // thirdGroupClearButton
            // 
            this.thirdGroupClearButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.thirdGroupClearButton.Location = new System.Drawing.Point(323, 324);
            this.thirdGroupClearButton.Name = "thirdGroupClearButton";
            this.thirdGroupClearButton.Size = new System.Drawing.Size(133, 30);
            this.thirdGroupClearButton.TabIndex = 3;
            this.thirdGroupClearButton.Text = "Очистить";
            this.thirdGroupClearButton.UseVisualStyleBackColor = true;
            this.thirdGroupClearButton.Click += new System.EventHandler(this.thirdGroupClearButton_Click);
            // 
            // fourthGroupListbox
            // 
            this.fourthGroupListbox.BackColor = System.Drawing.Color.Honeydew;
            this.fourthGroupListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fourthGroupListbox.ForeColor = System.Drawing.Color.Black;
            this.fourthGroupListbox.FormattingEnabled = true;
            this.fourthGroupListbox.ItemHeight = 18;
            this.fourthGroupListbox.Location = new System.Drawing.Point(476, 25);
            this.fourthGroupListbox.Name = "fourthGroupListbox";
            this.fourthGroupListbox.Size = new System.Drawing.Size(134, 256);
            this.fourthGroupListbox.TabIndex = 2;
            // 
            // fourthGroupRemovePlayerButton
            // 
            this.fourthGroupRemovePlayerButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fourthGroupRemovePlayerButton.Location = new System.Drawing.Point(476, 288);
            this.fourthGroupRemovePlayerButton.Name = "fourthGroupRemovePlayerButton";
            this.fourthGroupRemovePlayerButton.Size = new System.Drawing.Size(134, 30);
            this.fourthGroupRemovePlayerButton.TabIndex = 3;
            this.fourthGroupRemovePlayerButton.Text = "Удалить";
            this.fourthGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.fourthGroupRemovePlayerButton.Click += new System.EventHandler(this.fourthGroupRemovePlayerButton_Click);
            // 
            // fourthGroupClearButton
            // 
            this.fourthGroupClearButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fourthGroupClearButton.Location = new System.Drawing.Point(476, 324);
            this.fourthGroupClearButton.Name = "fourthGroupClearButton";
            this.fourthGroupClearButton.Size = new System.Drawing.Size(133, 30);
            this.fourthGroupClearButton.TabIndex = 3;
            this.fourthGroupClearButton.Text = "Очистить";
            this.fourthGroupClearButton.UseVisualStyleBackColor = true;
            this.fourthGroupClearButton.Click += new System.EventHandler(this.fourthGroupClearButton_Click);
            // 
            // fifthGroupListbox
            // 
            this.fifthGroupListbox.BackColor = System.Drawing.Color.Honeydew;
            this.fifthGroupListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fifthGroupListbox.ForeColor = System.Drawing.Color.Black;
            this.fifthGroupListbox.FormattingEnabled = true;
            this.fifthGroupListbox.ItemHeight = 18;
            this.fifthGroupListbox.Location = new System.Drawing.Point(627, 25);
            this.fifthGroupListbox.Name = "fifthGroupListbox";
            this.fifthGroupListbox.Size = new System.Drawing.Size(134, 256);
            this.fifthGroupListbox.TabIndex = 2;
            // 
            // fifthGroupRemovePlayerButton
            // 
            this.fifthGroupRemovePlayerButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fifthGroupRemovePlayerButton.Location = new System.Drawing.Point(627, 288);
            this.fifthGroupRemovePlayerButton.Name = "fifthGroupRemovePlayerButton";
            this.fifthGroupRemovePlayerButton.Size = new System.Drawing.Size(134, 30);
            this.fifthGroupRemovePlayerButton.TabIndex = 3;
            this.fifthGroupRemovePlayerButton.Text = "Удалить";
            this.fifthGroupRemovePlayerButton.UseVisualStyleBackColor = true;
            this.fifthGroupRemovePlayerButton.Click += new System.EventHandler(this.fifthGroupRemovePlayerButton_Click);
            // 
            // fifthGroupClearButton
            // 
            this.fifthGroupClearButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fifthGroupClearButton.Location = new System.Drawing.Point(627, 324);
            this.fifthGroupClearButton.Name = "fifthGroupClearButton";
            this.fifthGroupClearButton.Size = new System.Drawing.Size(133, 30);
            this.fifthGroupClearButton.TabIndex = 3;
            this.fifthGroupClearButton.Text = "Очистить";
            this.fifthGroupClearButton.UseVisualStyleBackColor = true;
            this.fifthGroupClearButton.Click += new System.EventHandler(this.fifthGroupClearButton_Click);
            // 
            // playerGroupCombobox
            // 
            this.playerGroupCombobox.BackColor = System.Drawing.Color.Honeydew;
            this.playerGroupCombobox.DisplayMember = "0";
            this.playerGroupCombobox.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.playerGroupCombobox.FormattingEnabled = true;
            this.playerGroupCombobox.Items.AddRange(new object[] {
            "Группа 1",
            "Группа 2",
            "Группа 3",
            "Группа 4",
            "Группа 5"});
            this.playerGroupCombobox.Location = new System.Drawing.Point(212, 663);
            this.playerGroupCombobox.Name = "playerGroupCombobox";
            this.playerGroupCombobox.Size = new System.Drawing.Size(168, 34);
            this.playerGroupCombobox.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(32, -1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 26);
            this.label2.TabIndex = 7;
            this.label2.Text = "Группа 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(187, -4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 26);
            this.label3.TabIndex = 7;
            this.label3.Text = "Группа 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(340, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "Группа 3";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(490, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 26);
            this.label5.TabIndex = 7;
            this.label5.Text = "Группа 4";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(641, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 26);
            this.label6.TabIndex = 7;
            this.label6.Text = "Группа 5";
            // 
            // createPairsButton
            // 
            this.createPairsButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.createPairsButton.Location = new System.Drawing.Point(576, 715);
            this.createPairsButton.Name = "createPairsButton";
            this.createPairsButton.Size = new System.Drawing.Size(146, 33);
            this.createPairsButton.TabIndex = 9;
            this.createPairsButton.Text = "Создать таблицу";
            this.createPairsButton.UseVisualStyleBackColor = true;
            this.createPairsButton.Click += new System.EventHandler(this.CreatePairsButton_Click);
            // 
            // allPlayersListbox
            // 
            this.allPlayersListbox.BackColor = System.Drawing.Color.Honeydew;
            this.allPlayersListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.allPlayersListbox.ForeColor = System.Drawing.Color.Black;
            this.allPlayersListbox.FormattingEnabled = true;
            this.allPlayersListbox.ItemHeight = 18;
            this.allPlayersListbox.Location = new System.Drawing.Point(11, 421);
            this.allPlayersListbox.Name = "allPlayersListbox";
            this.allPlayersListbox.Size = new System.Drawing.Size(184, 328);
            this.allPlayersListbox.TabIndex = 10;
            // 
            // countPlayersLabel
            // 
            this.countPlayersLabel.AutoSize = true;
            this.countPlayersLabel.BackColor = System.Drawing.Color.Transparent;
            this.countPlayersLabel.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.countPlayersLabel.ForeColor = System.Drawing.Color.White;
            this.countPlayersLabel.Location = new System.Drawing.Point(178, 383);
            this.countPlayersLabel.Name = "countPlayersLabel";
            this.countPlayersLabel.Size = new System.Drawing.Size(25, 26);
            this.countPlayersLabel.TabIndex = 11;
            this.countPlayersLabel.Text = "0";
            // 
            // updateListsButton
            // 
            this.updateListsButton.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.updateListsButton.Location = new System.Drawing.Point(627, 411);
            this.updateListsButton.Name = "updateListsButton";
            this.updateListsButton.Size = new System.Drawing.Size(133, 47);
            this.updateListsButton.TabIndex = 12;
            this.updateListsButton.Text = "Обновить списки";
            this.updateListsButton.UseVisualStyleBackColor = true;
            this.updateListsButton.Click += new System.EventHandler(this.updateListsButton_Click);
            // 
            // byeAllocationModeListbox
            // 
            this.byeAllocationModeListbox.BackColor = System.Drawing.Color.Honeydew;
            this.byeAllocationModeListbox.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.byeAllocationModeListbox.FormattingEnabled = true;
            this.byeAllocationModeListbox.ItemHeight = 18;
            this.byeAllocationModeListbox.Location = new System.Drawing.Point(576, 611);
            this.byeAllocationModeListbox.Name = "byeAllocationModeListbox";
            this.byeAllocationModeListbox.Size = new System.Drawing.Size(146, 94);
            this.byeAllocationModeListbox.TabIndex = 13;
            // 
            // byeAllocationModeTitleLabel
            // 
            this.byeAllocationModeTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.byeAllocationModeTitleLabel.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.byeAllocationModeTitleLabel.ForeColor = System.Drawing.Color.White;
            this.byeAllocationModeTitleLabel.Location = new System.Drawing.Point(515, 552);
            this.byeAllocationModeTitleLabel.Name = "byeAllocationModeTitleLabel";
            this.byeAllocationModeTitleLabel.Size = new System.Drawing.Size(269, 56);
            this.byeAllocationModeTitleLabel.TabIndex = 14;
            this.byeAllocationModeTitleLabel.Text = "Порядок распределения крестов";
            this.byeAllocationModeTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.byeAllocationModeTitleLabel.Click += new System.EventHandler(this.byeAllocationModeTitleLabel_Click);
            // 
            // allPlayersTitleLabel
            // 
            this.allPlayersTitleLabel.AutoSize = true;
            this.allPlayersTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.allPlayersTitleLabel.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.allPlayersTitleLabel.ForeColor = System.Drawing.Color.White;
            this.allPlayersTitleLabel.Location = new System.Drawing.Point(6, 383);
            this.allPlayersTitleLabel.Name = "allPlayersTitleLabel";
            this.allPlayersTitleLabel.Size = new System.Drawing.Size(173, 26);
            this.allPlayersTitleLabel.TabIndex = 15;
            this.allPlayersTitleLabel.Text = "Список игроков";
            // 
            // button1
            // 
            this.button1.Enabled = false;
            this.button1.Font = new System.Drawing.Font("Montserrat SemiBold", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(380, 716);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 33);
            this.button1.TabIndex = 16;
            this.button1.Text = "Импорт из файла";
            this.button1.UseVisualStyleBackColor = true;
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
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.allPlayersTitleLabel);
            this.Controls.Add(this.byeAllocationModeTitleLabel);
            this.Controls.Add(this.byeAllocationModeListbox);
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
        private System.Windows.Forms.Button createPairsButton;
        private System.Windows.Forms.ListBox allPlayersListbox;
        private System.Windows.Forms.BindingSource form1BindingSource1;
        private System.Windows.Forms.BindingSource form1BindingSource;
        private System.Windows.Forms.Label countPlayersLabel;
        private System.Windows.Forms.Button updateListsButton;
        private System.Windows.Forms.ListBox byeAllocationModeListbox;
        private System.Windows.Forms.Label byeAllocationModeTitleLabel;
        private System.Windows.Forms.Label allPlayersTitleLabel;
        private System.Windows.Forms.Button button1;
    }
}

