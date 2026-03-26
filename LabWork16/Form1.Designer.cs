namespace Lab16Vectors
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblV1 = new System.Windows.Forms.Label();
            this.lblV2 = new System.Windows.Forms.Label();
            this.lblV1Start = new System.Windows.Forms.Label();
            this.lblV1End = new System.Windows.Forms.Label();
            this.lblV2Start = new System.Windows.Forms.Label();
            this.lblV2End = new System.Windows.Forms.Label();
            this.txtV1X1 = new System.Windows.Forms.TextBox();
            this.txtV1Y1 = new System.Windows.Forms.TextBox();
            this.txtV1Z1 = new System.Windows.Forms.TextBox();
            this.txtV1X2 = new System.Windows.Forms.TextBox();
            this.txtV1Y2 = new System.Windows.Forms.TextBox();
            this.txtV1Z2 = new System.Windows.Forms.TextBox();
            this.txtV2X1 = new System.Windows.Forms.TextBox();
            this.txtV2Y1 = new System.Windows.Forms.TextBox();
            this.txtV2Z1 = new System.Windows.Forms.TextBox();
            this.txtV2X2 = new System.Windows.Forms.TextBox();
            this.txtV2Y2 = new System.Windows.Forms.TextBox();
            this.txtV2Z2 = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnDotProduct = new System.Windows.Forms.Button();
            this.btnLength1 = new System.Windows.Forms.Button();
            this.btnLength2 = new System.Windows.Forms.Button();
            this.btnCos = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblV1
            // 
            this.lblV1.AutoSize = true;
            this.lblV1.Location = new System.Drawing.Point(24, 19);
            this.lblV1.Name = "lblV1";
            this.lblV1.Size = new System.Drawing.Size(70, 16);
            this.lblV1.TabIndex = 0;
            this.lblV1.Text = "Вектор V1";
            // 
            // lblV2
            // 
            this.lblV2.AutoSize = true;
            this.lblV2.Location = new System.Drawing.Point(24, 140);
            this.lblV2.Name = "lblV2";
            this.lblV2.Size = new System.Drawing.Size(70, 16);
            this.lblV2.TabIndex = 1;
            this.lblV2.Text = "Вектор V2";
            // 
            // lblV1Start
            // 
            this.lblV1Start.AutoSize = true;
            this.lblV1Start.Location = new System.Drawing.Point(24, 50);
            this.lblV1Start.Name = "lblV1Start";
            this.lblV1Start.Size = new System.Drawing.Size(119, 16);
            this.lblV1Start.TabIndex = 2;
            this.lblV1Start.Text = "Початок (x1 y1 z1)";
            // 
            // lblV1End
            // 
            this.lblV1End.AutoSize = true;
            this.lblV1End.Location = new System.Drawing.Point(24, 87);
            this.lblV1End.Name = "lblV1End";
            this.lblV1End.Size = new System.Drawing.Size(102, 16);
            this.lblV1End.TabIndex = 3;
            this.lblV1End.Text = "Кінець (x2 y2 z2)";
            // 
            // lblV2Start
            // 
            this.lblV2Start.AutoSize = true;
            this.lblV2Start.Location = new System.Drawing.Point(24, 173);
            this.lblV2Start.Name = "lblV2Start";
            this.lblV2Start.Size = new System.Drawing.Size(119, 16);
            this.lblV2Start.TabIndex = 4;
            this.lblV2Start.Text = "Початок (x1 y1 z1)";
            // 
            // lblV2End
            // 
            this.lblV2End.AutoSize = true;
            this.lblV2End.Location = new System.Drawing.Point(24, 210);
            this.lblV2End.Name = "lblV2End";
            this.lblV2End.Size = new System.Drawing.Size(102, 16);
            this.lblV2End.TabIndex = 5;
            this.lblV2End.Text = "Кінець (x2 y2 z2)";
            // 
            // txtV1X1
            // 
            this.txtV1X1.Location = new System.Drawing.Point(160, 47);
            this.txtV1X1.Name = "txtV1X1";
            this.txtV1X1.Size = new System.Drawing.Size(55, 22);
            this.txtV1X1.TabIndex = 6;
            // 
            // txtV1Y1
            // 
            this.txtV1Y1.Location = new System.Drawing.Point(221, 47);
            this.txtV1Y1.Name = "txtV1Y1";
            this.txtV1Y1.Size = new System.Drawing.Size(55, 22);
            this.txtV1Y1.TabIndex = 7;
            // 
            // txtV1Z1
            // 
            this.txtV1Z1.Location = new System.Drawing.Point(282, 47);
            this.txtV1Z1.Name = "txtV1Z1";
            this.txtV1Z1.Size = new System.Drawing.Size(55, 22);
            this.txtV1Z1.TabIndex = 8;
            // 
            // txtV1X2
            // 
            this.txtV1X2.Location = new System.Drawing.Point(160, 84);
            this.txtV1X2.Name = "txtV1X2";
            this.txtV1X2.Size = new System.Drawing.Size(55, 22);
            this.txtV1X2.TabIndex = 9;
            // 
            // txtV1Y2
            // 
            this.txtV1Y2.Location = new System.Drawing.Point(221, 84);
            this.txtV1Y2.Name = "txtV1Y2";
            this.txtV1Y2.Size = new System.Drawing.Size(55, 22);
            this.txtV1Y2.TabIndex = 10;
            // 
            // txtV1Z2
            // 
            this.txtV1Z2.Location = new System.Drawing.Point(282, 84);
            this.txtV1Z2.Name = "txtV1Z2";
            this.txtV1Z2.Size = new System.Drawing.Size(55, 22);
            this.txtV1Z2.TabIndex = 11;
            // 
            // txtV2X1
            // 
            this.txtV2X1.Location = new System.Drawing.Point(160, 170);
            this.txtV2X1.Name = "txtV2X1";
            this.txtV2X1.Size = new System.Drawing.Size(55, 22);
            this.txtV2X1.TabIndex = 12;
            // 
            // txtV2Y1
            // 
            this.txtV2Y1.Location = new System.Drawing.Point(221, 170);
            this.txtV2Y1.Name = "txtV2Y1";
            this.txtV2Y1.Size = new System.Drawing.Size(55, 22);
            this.txtV2Y1.TabIndex = 13;
            // 
            // txtV2Z1
            // 
            this.txtV2Z1.Location = new System.Drawing.Point(282, 170);
            this.txtV2Z1.Name = "txtV2Z1";
            this.txtV2Z1.Size = new System.Drawing.Size(55, 22);
            this.txtV2Z1.TabIndex = 14;
            // 
            // txtV2X2
            // 
            this.txtV2X2.Location = new System.Drawing.Point(160, 207);
            this.txtV2X2.Name = "txtV2X2";
            this.txtV2X2.Size = new System.Drawing.Size(55, 22);
            this.txtV2X2.TabIndex = 15;
            // 
            // txtV2Y2
            // 
            this.txtV2Y2.Location = new System.Drawing.Point(221, 207);
            this.txtV2Y2.Name = "txtV2Y2";
            this.txtV2Y2.Size = new System.Drawing.Size(55, 22);
            this.txtV2Y2.TabIndex = 16;
            // 
            // txtV2Z2
            // 
            this.txtV2Z2.Location = new System.Drawing.Point(282, 207);
            this.txtV2Z2.Name = "txtV2Z2";
            this.txtV2Z2.Size = new System.Drawing.Size(55, 22);
            this.txtV2Z2.TabIndex = 17;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(27, 258);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(95, 32);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSubtract
            // 
            this.btnSubtract.Location = new System.Drawing.Point(128, 258);
            this.btnSubtract.Name = "btnSubtract";
            this.btnSubtract.Size = new System.Drawing.Size(95, 32);
            this.btnSubtract.TabIndex = 19;
            this.btnSubtract.Text = "Відняти";
            this.btnSubtract.UseVisualStyleBackColor = true;
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);
            // 
            // btnDotProduct
            // 
            this.btnDotProduct.Location = new System.Drawing.Point(229, 258);
            this.btnDotProduct.Name = "btnDotProduct";
            this.btnDotProduct.Size = new System.Drawing.Size(138, 32);
            this.btnDotProduct.TabIndex = 20;
            this.btnDotProduct.Text = "Скалярний доб.";
            this.btnDotProduct.UseVisualStyleBackColor = true;
            this.btnDotProduct.Click += new System.EventHandler(this.btnDotProduct_Click);
            // 
            // btnLength1
            // 
            this.btnLength1.Location = new System.Drawing.Point(27, 296);
            this.btnLength1.Name = "btnLength1";
            this.btnLength1.Size = new System.Drawing.Size(95, 32);
            this.btnLength1.TabIndex = 21;
            this.btnLength1.Text = "Довжина V1";
            this.btnLength1.UseVisualStyleBackColor = true;
            this.btnLength1.Click += new System.EventHandler(this.btnLength1_Click);
            // 
            // btnLength2
            // 
            this.btnLength2.Location = new System.Drawing.Point(128, 296);
            this.btnLength2.Name = "btnLength2";
            this.btnLength2.Size = new System.Drawing.Size(95, 32);
            this.btnLength2.TabIndex = 22;
            this.btnLength2.Text = "Довжина V2";
            this.btnLength2.UseVisualStyleBackColor = true;
            this.btnLength2.Click += new System.EventHandler(this.btnLength2_Click);
            // 
            // btnCos
            // 
            this.btnCos.Location = new System.Drawing.Point(229, 296);
            this.btnCos.Name = "btnCos";
            this.btnCos.Size = new System.Drawing.Size(138, 32);
            this.btnCos.TabIndex = 23;
            this.btnCos.Text = "Cos кута";
            this.btnCos.UseVisualStyleBackColor = true;
            this.btnCos.Click += new System.EventHandler(this.btnCos_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(373, 258);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 70);
            this.btnClear.TabIndex = 24;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(24, 348);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(80, 16);
            this.lblResult.TabIndex = 25;
            this.lblResult.Text = "Результат:";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(24, 377);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(143, 16);
            this.lblCount.TabIndex = 26;
            this.lblCount.Text = "Створено об'єктів: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 415);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCos);
            this.Controls.Add(this.btnLength2);
            this.Controls.Add(this.btnLength1);
            this.Controls.Add(this.btnDotProduct);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtV2Z2);
            this.Controls.Add(this.txtV2Y2);
            this.Controls.Add(this.txtV2X2);
            this.Controls.Add(this.txtV2Z1);
            this.Controls.Add(this.txtV2Y1);
            this.Controls.Add(this.txtV2X1);
            this.Controls.Add(this.txtV1Z2);
            this.Controls.Add(this.txtV1Y2);
            this.Controls.Add(this.txtV1X2);
            this.Controls.Add(this.txtV1Z1);
            this.Controls.Add(this.txtV1Y1);
            this.Controls.Add(this.txtV1X1);
            this.Controls.Add(this.lblV2End);
            this.Controls.Add(this.lblV2Start);
            this.Controls.Add(this.lblV1End);
            this.Controls.Add(this.lblV1Start);
            this.Controls.Add(this.lblV2);
            this.Controls.Add(this.lblV1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Тривимірні вектори";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblV1;
        private System.Windows.Forms.Label lblV2;
        private System.Windows.Forms.Label lblV1Start;
        private System.Windows.Forms.Label lblV1End;
        private System.Windows.Forms.Label lblV2Start;
        private System.Windows.Forms.Label lblV2End;
        private System.Windows.Forms.TextBox txtV1X1;
        private System.Windows.Forms.TextBox txtV1Y1;
        private System.Windows.Forms.TextBox txtV1Z1;
        private System.Windows.Forms.TextBox txtV1X2;
        private System.Windows.Forms.TextBox txtV1Y2;
        private System.Windows.Forms.TextBox txtV1Z2;
        private System.Windows.Forms.TextBox txtV2X1;
        private System.Windows.Forms.TextBox txtV2Y1;
        private System.Windows.Forms.TextBox txtV2Z1;
        private System.Windows.Forms.TextBox txtV2X2;
        private System.Windows.Forms.TextBox txtV2Y2;
        private System.Windows.Forms.TextBox txtV2Z2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnDotProduct;
        private System.Windows.Forms.Button btnLength1;
        private System.Windows.Forms.Button btnLength2;
        private System.Windows.Forms.Button btnCos;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblCount;
    }
}