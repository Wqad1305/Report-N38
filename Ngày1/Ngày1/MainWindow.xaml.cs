using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ngày1
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public partial class MainWindow : Window
        {
            List<Phong> dsPhong = new List<Phong>();

            public MainWindow()
            {
                InitializeComponent();
                dgPhong.ItemsSource = dsPhong;
            }

            private void btnThem_Click(object sender, RoutedEventArgs e)
            {
                string loaiPhong = "";

                if (rdoQuat.IsChecked == true)
                {
                    loaiPhong = "Phòng quạt";
                }

                if (rdoMayLanh.IsChecked == true)
                {
                    loaiPhong = "Phòng máy lạnh";
                }

                Phong p = new Phong();

                p.MaPhong = txtmaphong.Text;
                p.TenPhong = txttenphong.Text;
                p.GiaPhong = txtgiaphong.Text;
                p.SucChua = txtsucchua.Text;

                if (txttangnha.SelectedItem != null)
                {
                    p.TenTang =
                        txttangnha.Text;
                }

                dsPhong.Add(p);

                dgPhong.Items.Refresh();

                MessageBox.Show("Thêm thành công");
            }
        }
    }
}
}
