using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace GitUIWinUI;

public sealed partial class MainPage : Page
{
    private string currentPage = "dashboard";

    public MainPage()
    {
        this.InitializeComponent();
        this.Loaded += (s, e) => { ApplyTheme(0); ShowPage("dashboard"); };
    }

    private void OnNavClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string tag)
        {
            ShowPage(tag);
        }
    }

    private void ShowPage(string tag)
    {
        currentPage = tag;
        PageDashboard.Visibility = tag == "dashboard" ? Visibility.Visible : Visibility.Collapsed;
        PageQuick.Visibility = tag == "quick" ? Visibility.Visible : Visibility.Collapsed;
        PageRepos.Visibility = tag == "repos" ? Visibility.Visible : Visibility.Collapsed;
        PageHistory.Visibility = tag == "history" ? Visibility.Visible : Visibility.Collapsed;
        PageWorktree.Visibility = tag == "worktree" ? Visibility.Visible : Visibility.Collapsed;
        PageBranches.Visibility = tag == "branches" ? Visibility.Visible : Visibility.Collapsed;
        PageRemote.Visibility = tag == "remote" ? Visibility.Visible : Visibility.Collapsed;
        PageReadme.Visibility = tag == "readme" ? Visibility.Visible : Visibility.Collapsed;
        PageLogs.Visibility = tag == "logs" ? Visibility.Visible : Visibility.Collapsed;
        PageSettings.Visibility = tag == "settings" ? Visibility.Visible : Visibility.Collapsed;

        var navNames = new (Button button, string name, string title)[] {
            (NavDashboard, "dashboard", "仪表盘"), (NavQuick, "quick", "快速上传"),
            (NavRepos, "repos", "仓库管理"), (NavHistory, "history", "提交历史"),
            (NavWorktree, "worktree", "工作区"), (NavBranches, "branches", "分支管理"),
            (NavRemote, "remote", "远程同步"), (NavReadme, "readme", "README 编辑器"),
            (NavLogs, "logs", "操作日志"), (NavSettings, "settings", "设置")
        };
        var selectedBrush = (SolidColorBrush)Resources["NavSelected"];
        var accentBrush = (SolidColorBrush)Resources["AccentGreen"];
        var normalBrush = (SolidColorBrush)Resources["TextSecondary"];
        foreach (var (button, name, title) in navNames)
        {
            bool selected = name == tag;
            button.Background = selected ? selectedBrush : new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            button.Foreground = selected ? accentBrush : normalBrush;
            button.FontWeight = selected ? Microsoft.UI.Text.FontWeights.SemiBold : Microsoft.UI.Text.FontWeights.Normal;
            if (selected) PageTitle.Text = title;
        }
    }

    private void OnThemeLight(object sender, RoutedEventArgs e) => ApplyTheme(0);
    private void OnThemeDark(object sender, RoutedEventArgs e) => ApplyTheme(1);
    private void OnThemeWhite(object sender, RoutedEventArgs e) => ApplyTheme(2);
    private void OnResetTheme(object sender, RoutedEventArgs e) => ApplyTheme(0);

    private void ApplyTheme(int theme)
    {
        Color textPrimary, textSecondary, textMuted, accent, card, cardBorder, navSel, bg1, bg2, bg3;
        if (theme == 1)
        {
            textPrimary = Color.FromArgb(255, 241, 242, 233);
            textSecondary = Color.FromArgb(255, 195, 204, 193);
            textMuted = Color.FromArgb(255, 157, 171, 160);
            accent = Color.FromArgb(255, 143, 190, 156);
            card = Color.FromArgb(255, 20, 29, 42);
            cardBorder = Color.FromArgb(255, 60, 72, 90);
            navSel = Color.FromArgb(255, 28, 44, 52);
            bg1 = Color.FromArgb(255, 10, 16, 24);
            bg2 = Color.FromArgb(255, 16, 26, 38);
            bg3 = Color.FromArgb(255, 8, 12, 18);
        }
        else if (theme == 2)
        {
            textPrimary = Color.FromArgb(255, 30, 42, 34);
            textSecondary = Color.FromArgb(255, 90, 106, 95);
            textMuted = Color.FromArgb(255, 138, 150, 141);
            accent = Color.FromArgb(255, 63, 138, 100);
            card = Color.FromArgb(255, 248, 250, 248);
            cardBorder = Color.FromArgb(255, 224, 232, 226);
            navSel = Color.FromArgb(255, 230, 238, 231);
            bg1 = Color.FromArgb(255, 247, 250, 247);
            bg2 = Color.FromArgb(255, 240, 245, 241);
            bg3 = Color.FromArgb(255, 236, 243, 238);
        }
        else
        {
            textPrimary = Color.FromArgb(255, 30, 42, 34);
            textSecondary = Color.FromArgb(255, 91, 107, 96);
            textMuted = Color.FromArgb(255, 139, 151, 141);
            accent = Color.FromArgb(255, 63, 138, 100);
            card = Color.FromArgb(255, 245, 255, 255);
            cardBorder = Color.FromArgb(255, 26, 0, 0);
            navSel = Color.FromArgb(255, 217, 235, 220);
            bg1 = Color.FromArgb(255, 232, 241, 230);
            bg2 = Color.FromArgb(255, 247, 244, 228);
            bg3 = Color.FromArgb(255, 226, 238, 223);
        }
        ((SolidColorBrush)Resources["TextPrimary"]).Color = textPrimary;
        ((SolidColorBrush)Resources["TextSecondary"]).Color = textSecondary;
        ((SolidColorBrush)Resources["TextMuted"]).Color = textMuted;
        ((SolidColorBrush)Resources["AccentGreen"]).Color = accent;
        ((SolidColorBrush)Resources["CardBackground"]).Color = card;
        ((SolidColorBrush)Resources["CardBorder"]).Color = cardBorder;
        ((SolidColorBrush)Resources["NavSelected"]).Color = navSel;

        var gradient = new LinearGradientBrush { StartPoint = new Windows.Foundation.Point(0, 0), EndPoint = new Windows.Foundation.Point(1, 1) };
        gradient.GradientStops.Add(new GradientStop { Color = bg1, Offset = 0 });
        gradient.GradientStops.Add(new GradientStop { Color = bg2, Offset = 0.6 });
        gradient.GradientStops.Add(new GradientStop { Color = bg3, Offset = 1 });
        Root.Background = gradient;
        ShowPage(currentPage);
    }
}
