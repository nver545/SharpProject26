using System;
using System.Data;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Automation.Peers;
using Avalonia.Media.Imaging;
using System.IO;

namespace MyOlegovonia.Views;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
    }
    // public void Battone(object source, RoutedEventArgs args)
    //     {
    //         TextBoxing.Text = "Hahahaahahahhaa you got scamememed";
    //     }
    //         public void Copymuhehehe(object source, RoutedEventArgs args)
    //     {
    //         TextRobloxing.Text = TextRoblox.Text;
    //     }
                    public void CasinoScameme(object source, RoutedEventArgs args)
        {
           System.Environment.Exit(1);
        }
        // public void Typeo(object sender, RoutedEventArgs args)
        // {
        //    Caculatore.Text = Caculatore.Text + Button.TextInputEvent;
        // }
        // public void Equaloiti(object source, RoutedEventArgs args)
        // {
        // static double Evaluate(string expression)
        //     {
        //         var loDataTable = new DataTable();
        //         var loDataColumn = new DataColumn("Eval", typeof(double), expression);
        //         loDataTable.Columns.Add(loDataColumn);
        //         loDataTable.Rows.Add(0);
        //         return (double)(loDataTable.Rows[0]["Eval"]);
        //     }
        //     Evaluate(Caculatore.Text);
        //     }
        //     public void Clearinging(object source, RoutedEventArgs args)
        // {
        //    Caculatore.Text = "";

        // }

        public void ImaggeOtput(object source, RoutedEventArgs args)
        {
            string[] files = System.IO.Directory.GetFiles(Imaginenies.Text);
        foreach (string immage in files)
        {
            Image image = new Image();
            Bitmap bitmap = new Bitmap(immage);
            image.Width = 100;
            image.Height = 100;
            image.Source = bitmap;
            MainImagePanel.Children.Add(image);
        }
        Bitmap bitmappe = new Bitmap(files[0]);
        imagay.Source = bitmappe;

            filleNamme.Text = "Name: " + files[0];
            Date.Text = "Date: " + Convert.ToString(File.GetCreationTime(files[0]));
            FileInfo info = new FileInfo(files[i]);
            Size.Text = "Size: " +  Convert.ToString(info.Length);
            Resol.Text = "Resolution: " +  Convert.ToString(bitmappe.Dpi.X * bitmappe.Dpi.Y);
            Png.Text = "Format: " +  Path.GetExtension(files[0]);
            
        }
        int i = 0;
                public void Neksxte(object source, RoutedEventArgs args)
        {
            
            string[] files = System.IO.Directory.GetFiles(Imaginenies.Text);

            if(i+1 == files.Length)
        {
            i = 0;
        }
        else
        {
            i++;
        }
            Bitmap bitmap = new Bitmap(files[i]);


            imagay.Source = bitmap;

            filleNamme.Text = "Name: " + files[i];
            Date.Text = "Date: " + Convert.ToString(File.GetCreationTime(files[i]));
            FileInfo info = new FileInfo(files[i]);
            Size.Text = "Size: " +  Convert.ToString(info.Length);
            Resol.Text = "Resolution: " +  Convert.ToString(bitmap.Dpi.X * bitmap.Dpi.Y);
            Png.Text = "Format: " +  Path.GetExtension(files[i]);

        }
                public void Laste(object source, RoutedEventArgs args)
        {
            
            string[] files = System.IO.Directory.GetFiles(Imaginenies.Text);
            if(i-1 < 0)
        {
            i = files.Length-1;
        }
        else
        {
            i--;
        }
            
            Bitmap bitmap = new Bitmap(files[i]);

            imagay.Source = bitmap;
            filleNamme.Text = "Name: " + files[i];
            Date.Text = "Date: " + Convert.ToString(File.GetCreationTime(files[i]));
            FileInfo info = new FileInfo(files[i]);
            Size.Text = "Size: " +  Convert.ToString(info.Length);
            Resol.Text = "Resolution: " +  Convert.ToString(bitmap.Dpi.X * bitmap.Dpi.Y);
            Png.Text = "Format: " +  Path.GetExtension(files[i]);
        }
        
            
        
}