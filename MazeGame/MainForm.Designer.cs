namespace MazeGame {
    partial class MainForm {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            sizeInput = new NumericUpDown();
            createButton = new Button();
            gridPanel = new Panel();
            button1 = new Button();
            comboBox1 = new ComboBox();
            speedSlider = new TrackBar();
            resultsLabel = new Label();
            speedLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)sizeInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)speedSlider).BeginInit();
            SuspendLayout();
            // 
            // sizeInput
            // 
            sizeInput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            sizeInput.Location = new Point(839, 42);
            sizeInput.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            sizeInput.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            sizeInput.Name = "sizeInput";
            sizeInput.Size = new Size(120, 23);
            sizeInput.TabIndex = 0;
            sizeInput.Value = new decimal(new int[] { 5, 0, 0, 0 });
            sizeInput.KeyDown += sizeInput_KeyDown;
            // 
            // createButton
            // 
            createButton.Location = new Point(854, 89);
            createButton.Name = "createButton";
            createButton.Size = new Size(80, 23);
            createButton.TabIndex = 1;
            createButton.Text = "Create Grid";
            createButton.UseVisualStyleBackColor = true;
            createButton.Click += createButton_Click;
            // 
            // gridPanel
            // 
            gridPanel.Location = new Point(12, 21);
            gridPanel.Name = "gridPanel";
            gridPanel.Size = new Size(679, 417);
            gridPanel.TabIndex = 2;
            gridPanel.Paint += gridPanel_Paint;
            gridPanel.MouseDown += gridPanel_MouseDown;
            gridPanel.Resize += gridPanel_Resize;
            // 
            // button1
            // 
            button1.Location = new Point(1145, 121);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Run";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(978, 41);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 0;
            // 
            // speedSlider
            // 
            speedSlider.Location = new Point(1134, 41);
            speedSlider.Maximum = 500;
            speedSlider.Minimum = 10;
            speedSlider.Name = "speedSlider";
            speedSlider.Size = new Size(104, 45);
            speedSlider.TabIndex = 5;
            speedSlider.TickFrequency = 50;
            speedSlider.Value = 100;
            // 
            // resultsLabel
            // 
            resultsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            resultsLabel.Location = new Point(741, 163);
            resultsLabel.Name = "resultsLabel";
            resultsLabel.Size = new Size(438, 275);
            resultsLabel.TabIndex = 4;
            resultsLabel.Text = "resultLabel";
            resultsLabel.Click += resultsLabel_Click;
            // 
            // speedLabel
            // 
            speedLabel.AutoSize = true;
            speedLabel.Location = new Point(1098, 101);
            speedLabel.Name = "speedLabel";
            speedLabel.Size = new Size(38, 15);
            speedLabel.TabIndex = 6;
            speedLabel.Text = "label1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 688);
            Controls.Add(speedLabel);
            Controls.Add(resultsLabel);
            Controls.Add(createButton);
            Controls.Add(sizeInput);
            Controls.Add(button1);
            Controls.Add(speedSlider);
            Controls.Add(comboBox1);
            Controls.Add(gridPanel);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)sizeInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)speedSlider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel gridPanel;
        private NumericUpDown sizeInput;
        private Button createButton;
        private ComboBox comboBox1;
        private Button button1;
        private TrackBar speedSlider;
        private Label resultsLabel;
        private Label speedLabel;
    }
}
