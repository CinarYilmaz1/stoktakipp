namespace stoktakipp
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgKategoriler = new System.Windows.Forms.DataGridView();
            this.dgTedarikciler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgKategoriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgTedarikciler)).BeginInit();
            this.SuspendLayout();
            // 
            // dgKategoriler
            // 
            this.dgKategoriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgKategoriler.Location = new System.Drawing.Point(117, 213);
            this.dgKategoriler.Name = "dgKategoriler";
            this.dgKategoriler.Size = new System.Drawing.Size(240, 150);
            this.dgKategoriler.TabIndex = 0;
            // 
            // dgTedarikciler
            // 
            this.dgTedarikciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgTedarikciler.Location = new System.Drawing.Point(450, 213);
            this.dgTedarikciler.Name = "dgTedarikciler";
            this.dgTedarikciler.Size = new System.Drawing.Size(240, 150);
            this.dgTedarikciler.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgTedarikciler);
            this.Controls.Add(this.dgKategoriler);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgKategoriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgTedarikciler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgKategoriler;
        private System.Windows.Forms.DataGridView dgTedarikciler;
    }
}

