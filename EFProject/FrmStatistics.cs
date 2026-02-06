using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EFProject
{
    public partial class FrmStatistics : Form
    {
        public FrmStatistics()
        {
            InitializeComponent();
        }

        EFTravelDbEntities db = new EFTravelDbEntities();   
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            
            lblLocationCount.Text = db.Location.Count().ToString();
            lblSumCapacity.Text = db.Location.Sum(x => x.LocationCapacity).ToString();
            lblGuideCount.Text = db.Guide.Count().ToString();
            lblAvgCapacity.Text=db.Location.Average(x => x.LocationCapacity)?.ToString("0.00");
            lblAvgPrice.Text= db.Location.Average(x => x.LocationPrice)?.ToString("0.00") + "₺";
            lblLastCountry.Text=db.Location.OrderByDescending(x => x.LocationId).Select(y => y.LocationCountry).FirstOrDefault(); //eklenen son ülke
            lblCappadociaCapacity.Text = db.Location.Where(x => x.LocationCity == "KAPADOKYA").Select(y => y.LocationCapacity).FirstOrDefault().ToString();
            lblAvgTrCapacity.Text=db.Location.Where(x=>x.LocationCountry=="TÜRKİYE").Average(y=>y.LocationCapacity)?.ToString("0.00");
            lblRomeGuideName.Text= db.Guide.Where(x=>x.GuideId==1).Select(y=>y.GuideName + " " + y.GuideSurname).FirstOrDefault(); //roma gezisinin rehberini yazdırdık  dk 22:56

        }
    }
}
