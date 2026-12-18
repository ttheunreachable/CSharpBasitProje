using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class FormIstatistic : Form
    {
        public FormIstatistic()
        {
            InitializeComponent();
            
        }
        EgitimKampiEFTravelDbEntities db = new EgitimKampiEFTravelDbEntities();
        private void FormIstatistic_Load(object sender, EventArgs e)
        {
            #region En Fazla Gidilen Ülke
            //maxGoCountry.Text = db.Location.GroupBy(x => x.Country).OrderByDescending(x => x.Count()).Select(x => x.Key).FirstOrDefault();
            var enCokGidilenUlke = db.Location.GroupBy(x => x.Country).OrderByDescending(x => x.Count()).Select(x => new
            {
                Country = x.Key,
                sayi = x.Count()
            }).FirstOrDefault();
            maxGoCountry.Text = enCokGidilenUlke.Country;
            #endregion

            #region Toplam Rehber Sayımız

            int totalGuide = db.Guide.Count();
            guideCount.Text = totalGuide.ToString();
            #endregion

            #region En fazla tura giden rehber
            var maxGuide = db.Guide.GroupBy(x => x.GuideID).OrderByDescending(x => x.Count()).Select(x => x.Key).FirstOrDefault();
            maxTourGuide.Text = db.Guide.Where(x => x.GuideID == maxGuide).Select(y => y.GuideName + " " + y.GuideSurname).FirstOrDefault();
            #endregion

            #region En Pahalı Tur hangi Ülke  ve fiyatı ne ?
            var maxPrice = db.Location.Max(x => x.Price);
            ExpensiveTour.Text = db.Location.Where(x => x.Price == maxPrice).Select(z => z.Country +"\n"+"Fiyat: " +z.Price+"₺").FirstOrDefault();
            #endregion

            #region Kapasitesi en fazla olan tur
            var maxCapacity = db.Location.Max(x=>x.Capacity);

            lblMaxCapTour.Text = db.Location.Where(x => x.Capacity == maxCapacity).Select(t => t.Capacity).FirstOrDefault().ToString();
            #endregion

            #region 2 gece 3 Gün olan turlarınız neler ?
            var geceGunduz = db.Location.Where(x => x.DayNight == "2 Gece 3 Gün").ToList();
            foreach (var sehirler in geceGunduz)
            {
                lbl2gece3gün.Text +="\n"+ sehirler.City;
            }
            tourPriceAvg.Text = db.Location.Average(x => x.Price).ToString();
            #endregion


            




        }
    }
}
