using System;
using System.Linq;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using Microsoft.Win32;

namespace Mailer.Wpf
{
    public partial class MainWindow : Window
    {
        private bool busy;
        private bool updatingSettings;
        public MainWindow()
        {
            InitializeComponent();
            ProviderBox.SelectedIndex = 0;
        }
        private string Selected(ComboBox box)
        {
            var item = box.SelectedItem as ComboBoxItem;
            return item == null ? "" : item.Content.ToString();
        }
        private void ProviderChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Host == null || Port == null || SecurityBox == null) return;
            string provider = Selected(ProviderBox);
            bool custom = provider == "직접입력";
            updatingSettings = true;
            try {
                Host.IsReadOnly = Port.IsReadOnly = !custom;
                Host.Background = Port.Background = custom ? System.Windows.Media.Brushes.White : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244,246,248));
                Host.Text = custom ? "" : "smtp." + provider + (provider == "naver" || provider == "gmail" || provider == "kakao" ? ".com" : ".net");
                SecurityBox.SelectedIndex = provider == "naver" || provider == "gmail" ? 1 : 0;
                Port.Text = custom ? "" : (SecurityBox.SelectedIndex == 0 ? "465" : "587");
            } finally { updatingSettings = false; }
        }
        private void SecurityChanged(object sender, SelectionChangedEventArgs e)
        {
            if (updatingSettings || Port == null || ProviderBox == null) return;
            if (Selected(ProviderBox) != "직접입력" || string.IsNullOrWhiteSpace(Port.Text))
                Port.Text = Selected(SecurityBox) == "SSL" ? "465" : "587";
        }
        public sealed class SendResultRow
        {
            public string Icon { get; set; }
            public string IconColor { get; set; }
            public string IconBackground { get; set; }
            public string Message { get; set; }
            public string Detail { get; set; }
            public string Time { get; set; }
        }
        private void LogResult(string state)
        {
            bool success = state == "success";
            bool failed = state == "failed";
            var row = new SendResultRow {
                Icon = success ? "✓" : failed ? "!" : "?",
                IconColor = success ? "#15803D" : failed ? "#B91C1C" : "#A16207",
                IconBackground = success ? "#DCFCE7" : failed ? "#FEE2E2" : "#FEF3C7",
                Message = success ? "메일이 성공적으로 전송되었습니다." : failed ? "엔진이 전송 실패를 반환했습니다." : "전송 결과를 확인할 수 없습니다.",
                Detail = success ? "메일 엔진 성공 반환" : "재전송 전 보낸메일함과 수신 여부를 확인하세요.",
                Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            Logs.Items.Insert(0, row);
            Logs.ScrollIntoView(row);
        }
        private string Addresses(string text, bool required)
        {
            var parts = text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
            if (required && parts.Length == 0) throw new FormatException();
            foreach (string part in parts) if (new MailAddress(part).Address != part) throw new FormatException();
            return string.Join(",", parts);
        }
        private void Send(object sender, RoutedEventArgs e)
        {
            if (busy) return;
            string from = From.Text.Trim(), id = User.Text.Trim(), pw = Password.Password, subject = Subject.Text, body = Body.Text;
            string host = Host.Text.Trim(); int port;
            bool implicitSsl = Selected(SecurityBox) == "SSL";
            bool saveSent = Selected(ProviderBox) != "직접입력" && implicitSsl;
            if (Uri.CheckHostName(host) == UriHostNameType.Unknown || !int.TryParse(Port.Text, out port) || port < 1 || port > 65535 || Selected(SecurityBox) == "" || id.Length == 0 || pw.Length == 0 || string.IsNullOrWhiteSpace(subject)) { MessageBox.Show("서버 설정, 인증 정보, 제목을 확인해 주세요."); return; }
            try { if (new MailAddress(from).Address != from) throw new FormatException(); }
            catch (FormatException) { MessageBox.Show("보내는 이메일을 확인해 주세요."); return; }
            catch (ArgumentException) { MessageBox.Show("보내는 이메일을 확인해 주세요."); return; }
            string to, cc, bcc;
            try { to = Addresses(To.Text, true); cc = Addresses(CC.Text, false); bcc = Addresses(BCC.Text, false); }
            catch (FormatException) { MessageBox.Show("수신자 주소를 확인해 주세요."); return; }
            catch (ArgumentException) { MessageBox.Show("수신자 주소를 확인해 주세요."); return; }
            var files = Files.Items.Cast<string>().ToList();
            if (files.Any(x => !System.IO.File.Exists(x))) { MessageBox.Show("첨부파일이 존재하지 않습니다."); return; }
            if (MessageBox.Show("입력한 수신자에게 실제 메일을 전송하시겠습니까?", "Mailer", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            busy = true; SendButton.IsEnabled = NewButton.IsEnabled = false; Status.Text = "전송 중"; AccountPanel.IsEnabled = false;
            var worker = new BackgroundWorker();
            worker.DoWork += (s, args) => {
                var service = new MailService(host, port, implicitSsl, saveSent);
                XmlDocument result = cc.Length == 0 && bcc.Length == 0 ? service.SendMail(id, pw, from, to, subject, body, files.Count == 0 ? null : files) : service.SendMail(id, pw, from, to, cc, bcc, subject, body, files.Count == 0 ? null : files);
                // Never display raw XML (credentials and message contents may be present).
                XmlNode node = result == null ? null : result.SelectSingleNode("/root/mail/smtp/send");
                bool sent;
                args.Result = node != null && bool.TryParse(node.InnerText, out sent) ? (sent ? "success" : "failed") : "unknown";
            };
            worker.RunWorkerCompleted += (s, args) => {
                busy = false; AccountPanel.IsEnabled = true; SendButton.IsEnabled = NewButton.IsEnabled = true;
                string state = args.Error == null && !args.Cancelled ? args.Result as string : "unknown";
                Status.Text = state == "success" ? "전송 성공" : state == "failed" ? "엔진 실패 반환" : "결과 확인 필요";
                LogResult(state);
            };
            worker.RunWorkerAsync();
        }
        private void AddFile(object sender, RoutedEventArgs e) { var dialog = new OpenFileDialog { Multiselect = true }; if (dialog.ShowDialog() == true) foreach (string path in dialog.FileNames) if (!Files.Items.Contains(path)) Files.Items.Add(path); }
        private void RemoveFile(object sender, RoutedEventArgs e) { if (Files.SelectedItem != null) Files.Items.Remove(Files.SelectedItem); }
        private void ClearLog(object sender, RoutedEventArgs e) { Logs.Items.Clear(); }
        private void NewMail(object sender, RoutedEventArgs e) { if (MessageBox.Show("작성 내용을 초기화하시겠습니까?", "Mailer", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return; To.Clear(); CC.Clear(); BCC.Clear(); Subject.Clear(); Body.Clear(); Files.Items.Clear(); }
    }
}
