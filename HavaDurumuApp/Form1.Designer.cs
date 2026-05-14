namespace WeatherMapApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCities;
        private System.Windows.Forms.Panel pnlMapContainer;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblRealFeel;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblHumidity;
        private System.Windows.Forms.Label lblWind;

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
            this.pnlCities = new System.Windows.Forms.Panel();
            this.pnlMapContainer = new System.Windows.Forms.Panel();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblCity = new System.Windows.Forms.Label();
            this.lblTemp = new System.Windows.Forms.Label();
            this.lblRealFeel = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblHumidity = new System.Windows.Forms.Label();
            this.lblWind = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.pnlCities.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCities.Width = 150;
            this.pnlCities.AutoScroll = true;

            this.pnlDetails.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetails.Width = 200;
            this.pnlDetails.BackColor = System.Drawing.Color.WhiteSmoke;

            this.pnlMapContainer.Dock = System.Windows.Forms.DockStyle.Fill;

            SetupLbl(lblCity, 12, System.Drawing.FontStyle.Bold);
            SetupLbl(lblTemp, 20, System.Drawing.FontStyle.Bold);
            SetupLbl(lblRealFeel, 9, System.Drawing.FontStyle.Regular);
            SetupLbl(lblDesc, 10, System.Drawing.FontStyle.Italic);
            SetupLbl(lblHumidity, 9, System.Drawing.FontStyle.Regular);
            SetupLbl(lblWind, 9, System.Drawing.FontStyle.Regular);

            this.pnlDetails.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblWind, lblHumidity, lblDesc, lblRealFeel, lblTemp, lblCity
            });

            this.Controls.Add(this.pnlMapContainer);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.pnlCities);

            this.Size = new System.Drawing.Size(1200, 700);
            this.Text = "Hava Durumu Uygulaması";
            this.ResumeLayout(false);
        }

        private void SetupLbl(System.Windows.Forms.Label l, int size, System.Drawing.FontStyle style)
        {
            l.Dock = System.Windows.Forms.DockStyle.Top;
            l.Height = 45;
            l.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            l.Font = new System.Drawing.Font("Segoe UI", size, style);
        }
    }
}