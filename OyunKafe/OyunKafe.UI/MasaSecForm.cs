using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OyunKafe.Entities;

namespace OyunKafe.UI
{
    // Masa transferinde hedef masanin secildigi pencere
    public partial class MasaSecForm : XtraForm
    {
        public MasaSecForm()
        {
            InitializeComponent();
        }

        public MasaSecForm(Masa simdikiMasa, IEnumerable<Masa> bosMasalar) : this()
        {
            lblBilgi.Text = $"{simdikiMasa.Ad} masasındaki oturum hangi masaya taşınsın?";
            foreach (Masa masa in bosMasalar)
                listMasalar.Items.Add(new ImageListBoxItem
                {
                    Value = masa,
                    Description = $"{masa.Ad}  •  {masa.TurAdi}  •  {masa.SaatlikUcret:c0}/saat  •  {masa.Ozellik}"
                });
            listMasalar.SelectedIndex = 0;
        }

        public Masa? SecilenMasa => listMasalar.SelectedValue as Masa;

        private void listMasalar_DoubleClick(object sender, EventArgs e)
        {
            if (SecilenMasa != null)
                DialogResult = DialogResult.OK;
        }
    }
}
