using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using PDFInterleavedMerge.Services;

namespace PDFInterleavedMerge
{
    public partial class MainWindow : Window
    {
        private readonly PdfMergeService _pdfService;

        public MainWindow()
        {
            InitializeComponent();
            _pdfService = new PdfMergeService();
            _pdfService.OnLog += LogToUi;
        }

        private void LogToUi(string message)
        {
            Dispatcher.Invoke(() =>
            {
                txtLog.AppendText(message + Environment.NewLine);
                txtLog.ScrollToEnd();
            });
        }

        private void btnBrowseA_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "PDF Files (*.pdf)|*.pdf" };
            if (dialog.ShowDialog() == true)
            {
                txtPathA.Text = dialog.FileName;
            }
        }

        private void btnBrowseB_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "PDF Files (*.pdf)|*.pdf" };
            if (dialog.ShowDialog() == true)
            {
                txtPathB.Text = dialog.FileName;
            }
        }

        private void btnBrowseOutput_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "PDF Files (*.pdf)|*.pdf", FileName = "Merged.pdf" };
            if (dialog.ShowDialog() == true)
            {
                txtOutputPath.Text = dialog.FileName;
            }
        }

        private async void btnMerge_Click(object sender, RoutedEventArgs e)
        {
            string pathA = txtPathA.Text;
            string pathB = txtPathB.Text;
            string outputPath = txtOutputPath.Text;

            if (string.IsNullOrWhiteSpace(pathA) || string.IsNullOrWhiteSpace(pathB) || string.IsNullOrWhiteSpace(outputPath))
            {
                MessageBox.Show("请确保所有路径都已填写。", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            btnMerge.IsEnabled = false;
            txtLog.Clear();

            try
            {
                await Task.Run(() => _pdfService.MergeInterleaved(pathA, pathB, outputPath));
                
                if (chkOpenAfterMerge.IsChecked == true)
                {
                    Process.Start(new ProcessStartInfo(outputPath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                LogToUi($"错误: {ex.Message}");
                MessageBox.Show($"合并失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnMerge.IsEnabled = true;
            }
        }
    }
}
