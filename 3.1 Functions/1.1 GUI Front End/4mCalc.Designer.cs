namespace _1._1_GUI_Front_End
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            BTadd = new Button();
            BTsub = new Button();
            BTdiv = new Button();
            BTmult = new Button();
            imageList1 = new ImageList(components);
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            CowTimer = new System.Windows.Forms.Timer(components);
            lblTimer = new Label();
            textBox2 = new TextBox();
            lblResult = new Label();
            MooButton = new Button();
            txtBox1 = new TextBox();
            txtBox2 = new TextBox();
            lblMath = new Label();
            lblMessage = new Label();
            lblHungry = new Label();
            txtHungry = new TextBox();
            lblHungryResult = new Label();
            lblCowNum = new Label();
            txtCowNum = new TextBox();
            lblCowNumResult = new Label();
            txtWeight = new TextBox();
            lblWeightAsk = new Label();
            lblFeedResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // BTadd
            // 
            BTadd.Location = new Point(12, 382);
            BTadd.Name = "BTadd";
            BTadd.Size = new Size(75, 23);
            BTadd.TabIndex = 0;
            BTadd.Text = "ADD";
            BTadd.UseVisualStyleBackColor = true;
            BTadd.Click += BTadd_Click;
            // 
            // BTsub
            // 
            BTsub.Location = new Point(110, 382);
            BTsub.Name = "BTsub";
            BTsub.Size = new Size(75, 23);
            BTsub.TabIndex = 1;
            BTsub.Text = "SUB";
            BTsub.UseVisualStyleBackColor = true;
            BTsub.Click += BTsub_Click_1;
            // 
            // BTdiv
            // 
            BTdiv.Location = new Point(12, 415);
            BTdiv.Name = "BTdiv";
            BTdiv.Size = new Size(75, 23);
            BTdiv.TabIndex = 2;
            BTdiv.Text = "DIV";
            BTdiv.UseVisualStyleBackColor = true;
            BTdiv.Click += BTdiv_Click;
            // 
            // BTmult
            // 
            BTmult.Location = new Point(110, 415);
            BTmult.Name = "BTmult";
            BTmult.Size = new Size(75, 23);
            BTmult.TabIndex = 3;
            BTmult.Text = "MULT";
            BTmult.UseVisualStyleBackColor = true;
            BTmult.Click += BTmult_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(229, 155);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(367, 250);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(262, 45);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(296, 104);
            textBox1.TabIndex = 5;
            textBox1.Text = resources.GetString("textBox1.Text");
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // CowTimer
            // 
            CowTimer.Interval = 1000;
            CowTimer.Tick += timer1_Tick;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimer.Location = new Point(602, 285);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(196, 65);
            lblTimer.TabIndex = 6;
            lblTimer.Text = "000000";
            lblTimer.Click += label1_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Franklin Gothic Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(625, 220);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(152, 62);
            textBox2.TabIndex = 7;
            textBox2.Text = "SECONDS SPENT ROTATING VIRTUAL BOVINE";
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(564, 110);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 25);
            lblResult.TabIndex = 8;
            lblResult.Click += label1_Click_1;
            // 
            // MooButton
            // 
            MooButton.Location = new Point(564, 84);
            MooButton.Name = "MooButton";
            MooButton.Size = new Size(75, 23);
            MooButton.TabIndex = 9;
            MooButton.Text = "MOO";
            MooButton.UseVisualStyleBackColor = true;
            MooButton.Click += MooButton_Click;
            // 
            // txtBox1
            // 
            txtBox1.Location = new Point(12, 353);
            txtBox1.Name = "txtBox1";
            txtBox1.Size = new Size(100, 23);
            txtBox1.TabIndex = 10;
            txtBox1.TextChanged += txtBox1_TextChanged;
            // 
            // txtBox2
            // 
            txtBox2.Location = new Point(12, 322);
            txtBox2.Name = "txtBox2";
            txtBox2.Size = new Size(100, 23);
            txtBox2.TabIndex = 11;
            // 
            // lblMath
            // 
            lblMath.AutoSize = true;
            lblMath.Location = new Point(134, 344);
            lblMath.Name = "lblMath";
            lblMath.Size = new Size(10, 15);
            lblMath.TabIndex = 12;
            lblMath.Text = ":";
            lblMath.Click += lblMath_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(12, 304);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(53, 15);
            lblMessage.TabIndex = 13;
            lblMessage.Text = "Message";
            // 
            // lblHungry
            // 
            lblHungry.AutoSize = true;
            lblHungry.Location = new Point(12, 9);
            lblHungry.Name = "lblHungry";
            lblHungry.Size = new Size(179, 45);
            lblHungry.TabIndex = 14;
            lblHungry.Text = "Is the cow hungry?\r\nHow many hours ago was it fed?\r\n\r\n";
            // 
            // txtHungry
            // 
            txtHungry.Location = new Point(12, 45);
            txtHungry.Name = "txtHungry";
            txtHungry.Size = new Size(100, 23);
            txtHungry.TabIndex = 15;
            txtHungry.TextChanged += txtHungry_TextChanged;
            // 
            // lblHungryResult
            // 
            lblHungryResult.AutoSize = true;
            lblHungryResult.Location = new Point(12, 71);
            lblHungryResult.Name = "lblHungryResult";
            lblHungryResult.Size = new Size(0, 15);
            lblHungryResult.TabIndex = 16;
            // 
            // lblCowNum
            // 
            lblCowNum.AutoSize = true;
            lblCowNum.Location = new Point(12, 99);
            lblCowNum.Name = "lblCowNum";
            lblCowNum.Size = new Size(149, 30);
            lblCowNum.TabIndex = 17;
            lblCowNum.Text = "How many cows are there?\r\n\r\n";
            // 
            // txtCowNum
            // 
            txtCowNum.Location = new Point(12, 126);
            txtCowNum.Name = "txtCowNum";
            txtCowNum.Size = new Size(100, 23);
            txtCowNum.TabIndex = 18;
            txtCowNum.TextChanged += txtCowNum_TextChanged;
            // 
            // lblCowNumResult
            // 
            lblCowNumResult.AutoSize = true;
            lblCowNumResult.Location = new Point(12, 155);
            lblCowNumResult.Name = "lblCowNumResult";
            lblCowNumResult.Size = new Size(0, 15);
            lblCowNumResult.TabIndex = 19;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(12, 205);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(100, 23);
            txtWeight.TabIndex = 20;
            txtWeight.TextChanged += txtWeight_TextChanged_1;
            // 
            // lblWeightAsk
            // 
            lblWeightAsk.AutoSize = true;
            lblWeightAsk.Location = new Point(11, 172);
            lblWeightAsk.Name = "lblWeightAsk";
            lblWeightAsk.Size = new Size(174, 30);
            lblWeightAsk.TabIndex = 21;
            lblWeightAsk.Text = "How much does the cow weigh\r\nin lbs?";
            lblWeightAsk.Click += lblWeightAsk_Click;
            // 
            // lblFeedResult
            // 
            lblFeedResult.AutoSize = true;
            lblFeedResult.Location = new Point(12, 231);
            lblFeedResult.Name = "lblFeedResult";
            lblFeedResult.Size = new Size(0, 15);
            lblFeedResult.TabIndex = 22;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblFeedResult);
            Controls.Add(lblWeightAsk);
            Controls.Add(txtWeight);
            Controls.Add(lblCowNumResult);
            Controls.Add(txtCowNum);
            Controls.Add(lblCowNum);
            Controls.Add(lblHungryResult);
            Controls.Add(txtHungry);
            Controls.Add(lblHungry);
            Controls.Add(lblMessage);
            Controls.Add(lblMath);
            Controls.Add(txtBox2);
            Controls.Add(txtBox1);
            Controls.Add(MooButton);
            Controls.Add(lblResult);
            Controls.Add(textBox2);
            Controls.Add(lblTimer);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            Controls.Add(BTmult);
            Controls.Add(BTdiv);
            Controls.Add(BTsub);
            Controls.Add(BTadd);
            Name = "Form1";
            Text = "Calculator App";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BTadd;
        private Button BTsub;
        private Button BTdiv;
        private Button BTmult;

        private ImageList imageList1;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private System.Windows.Forms.Timer CowTimer;
        private Label lblTimer;
        private TextBox textBox2;
        private Label lblResult;
        private Button MooButton;
        private TextBox txtBox1;
        private TextBox txtBox2;
        private Label lblMath;
        private Label lblMessage;
        private Label lblHungry;
        private TextBox txtHungry;
        private Label lblHungryResult;
        private Label lblCowNum;
        private TextBox txtCowNum;
        private Label lblCowNumResult;
        private TextBox txtWeight;
        private Label lblWeightAsk;
        private Label lblFeedResult;
    }
}
