using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;

namespace WpfMaster.App
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeWebView();

            if (DataContext is ViewModels.MainViewModel vm)
            {
                vm.RequestExternalLogin += (url) => 
                {
                    if (AuthWebView.CoreWebView2 != null)
                    {
                        AuthWebView.CoreWebView2.Navigate(url);
                    }
                };

                vm.RequestDashboardNavigation += () => 
                {
                    NavigateToDashboard();
                };

                // Centralize property changed listener
                vm.PropertyChanged += MainViewModel_PropertyChanged;
            }
        }

        private async void InitializeWebView()
        {
            try
            {
                // Check if WebView2 is available and initialize
                await MainWebView.EnsureCoreWebView2Async();
                MainWebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

                // Clear disk cache so lesson updates (e.g. postMessage/completeLesson) are always applied
                try
                {
                    await MainWebView.CoreWebView2.Profile.ClearBrowsingDataAsync(
                        Microsoft.Web.WebView2.Core.CoreWebView2BrowsingDataKinds.DiskCache);
                }
                catch { /* ignore if clear fails */ }

                await AuthWebView.EnsureCoreWebView2Async();
                AuthWebView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
            }
            catch (Exception)
            {
                // Clear the area and show a friendly message instead of a scary technical error
                MessageBox.Show(
                    "היי! כדי להריץ את סביבת הלימוד האינטראקטיבית, אנחנו משתמשים במנוע WebView2 של מיקרוסופט.\n\n" +
                    "כרגע המנוע חסר או דורש עדכון במחשב שלך. אל דאגה, זהו עדכון רשמי ובטוח של Windows שיאפשר לך לראות את כל השיעורים המעוצבים שלנו.\n\n" +
                    "נא להוריד ולהתקין את ה-WebView2 Runtime מאתר מיקרוסופט כדי להמשיך.",
                    "הכנת סביבת לימוד",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                
                // Optional: Open the download link automatically
                // System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://developer.microsoft.com/en-us/microsoft-edge/webview2/") { UseShellExecute = true });
            }
        }

        private void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string raw;
            try
            {
                raw = e.TryGetWebMessageAsString();
            }
            catch (ArgumentException)
            {
                // במקרה שמישהו שלח אובייקט לא מסורסליז (ללא JSON.stringify)
                return;
            }
            if (string.IsNullOrWhiteSpace(raw)) return;

            string type = string.Empty;
            string? term = null;

            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(raw);
                var root = doc.RootElement;
                if (root.ValueKind == System.Text.Json.JsonValueKind.Object &&
                    root.TryGetProperty("type", out var tProp))
                {
                    type = tProp.GetString() ?? string.Empty;
                    if (type == "OPEN_GLOSSARY_TERM" && root.TryGetProperty("term", out var termProp))
                        term = termProp.GetString();
                }
            }
            catch
            {
                // לא JSON? משתמשים ב-Contains פשוט (תמיכה לאחור)
                if (raw.Contains("COPY_CODE")) type = "COPY_CODE";
                else if (raw.Contains("OPEN_GLOSSARY_TERM")) type = "OPEN_GLOSSARY_TERM";
                else if (raw.Contains("LESSON_COMPLETE")) type = "LESSON_COMPLETE";
            }

            if (string.IsNullOrEmpty(type) && raw.Contains("LESSON_COMPLETE")) type = "LESSON_COMPLETE";
            if (string.IsNullOrEmpty(type) && raw.Contains("OPEN_GLOSSARY_TERM")) type = "OPEN_GLOSSARY_TERM";
            if (string.IsNullOrEmpty(type) && raw.Contains("REQUEST_PROGRESS")) type = "REQUEST_PROGRESS";
            if (string.IsNullOrEmpty(type) && raw.Contains("NAV_UNIT")) type = "NAV_UNIT";

            int? navUnitId = null;
            if (type == "NAV_UNIT" && !string.IsNullOrEmpty(raw))
            {
                try
                {
                    using var doc2 = System.Text.Json.JsonDocument.Parse(raw);
                    if (doc2.RootElement.TryGetProperty("unitId", out var uProp))
                        navUnitId = uProp.GetInt32();
                }
                catch { }
            }

            if (type == "COPY_CODE")
            {
                // קוד ההעתקה מטופל כבר ב-HTML עצמו
                return;
            }

            if (type == "OPEN_GLOSSARY_TERM")
            {
                if (string.IsNullOrEmpty(term)) return;
                if (DataContext is not ViewModels.MainViewModel vm) return;

                var item = vm.GlossaryItems.FirstOrDefault(g =>
                    g.Term.Equals(term, StringComparison.OrdinalIgnoreCase));
                if (item != null)
                {
                    vm.IsGlossaryOpen = true;
                    vm.OpenGlossaryItemCommand.Execute(item);
                }
                else
                {
                    vm.GlossarySearchText = term;
                    vm.IsGlossaryOpen = true;
                }
                return;
            }

            if (type == "LESSON_COMPLETE")
            {
                if (DataContext is ViewModels.MainViewModel vm)
                {
                    Dispatcher.Invoke(() =>
                    {
                        if (vm.CurrentLesson != null)
                            vm.MarkLessonComplete(vm.CurrentLesson.Id);
                        vm.NavigateNextCommand.Execute(null);
                    });
                }
            }

            if (type == "REQUEST_PROGRESS")
            {
                if (DataContext is ViewModels.MainViewModel vm)
                {
                    var json = vm.GetProgressJson();
                    var script = $"if(typeof window.applyProgress==='function')window.applyProgress({json});";
                    try { MainWebView.CoreWebView2?.ExecuteScriptAsync(script); } catch { }
                }
                return;
            }

            if (type == "NAV_UNIT" && navUnitId.HasValue)
            {
                if (DataContext is ViewModels.MainViewModel vm)
                {
                    var chapter = vm.Chapters.FirstOrDefault(c => c.Id == navUnitId.Value);
                    var firstLesson = chapter?.Lessons?.FirstOrDefault();
                    if (firstLesson != null)
                        Dispatcher.Invoke(() => vm.SelectLessonCommand.Execute(firstLesson));
                }
                return;
            }
        }

        private void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            string url = e.Uri;
            // Check if we reached our callback URL (intercept point) or a success fragment
            if (url.Contains("/api/auth/callback") || url.Contains("#access_token="))
            {
                if (DataContext is ViewModels.MainViewModel vm)
                {
                    e.Cancel = true;
                    vm.IsExternalAuthOpen = false;
                    vm.IsBusy = false;
                    _ = vm.OnExternalLoginCallback(url);
                }
            }
        }

        private void NavigateToDashboard()
        {
            NavigateToLesson("dashboard.html");
        }

        private void SubmitBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainViewModel vm)
            {
                // Sync the password from the PasswordBox if it's currently visible
                if (!vm.IsPasswordVisible)
                {
                    vm.Password = PassBox.Password;
                }

                vm.LoginCommand.Execute(null);
            }
        }

        private void MainViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModels.MainViewModel.CurrentLesson))
            {
                if (DataContext is ViewModels.MainViewModel vm && vm.CurrentLesson != null)
                    NavigateToLesson(vm.CurrentLesson.ContentPath);
            }

            // When returning to glossary list — scroll back to last viewed term
            if (e.PropertyName == nameof(ViewModels.MainViewModel.IsGlossaryExpanded))
            {
                if (DataContext is ViewModels.MainViewModel vm2 && !vm2.IsGlossaryExpanded)
                    ScrollToLastGlossaryItem(vm2);
            }

            // After navigating to lesson from glossary — show "← חזור למילון" is handled by IsGlossaryOpen=false
        }

        private void ScrollToLastGlossaryItem(ViewModels.MainViewModel vm)
        {
            if (vm.LastGlossaryTerm == null) return;
            var item = vm.FilteredGlossaryItems
                .FirstOrDefault(g => g.Term == vm.LastGlossaryTerm);
            if (item != null)
                GlossaryListBox.ScrollIntoView(item);
        }

        private void CopyCode_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainViewModel vm &&
                vm.SelectedGlossaryItem?.CodeExample is string code &&
                !string.IsNullOrEmpty(code))
            {
                Clipboard.SetText(code);
                if (sender is Button btn)
                {
                    var orig = btn.Content?.ToString();
                    btn.Content = "✅";
                    var timer = new System.Windows.Threading.DispatcherTimer
                        { Interval = TimeSpan.FromSeconds(1.5) };
                    timer.Tick += (s, _) => { btn.Content = orig; timer.Stop(); };
                    timer.Start();
                }
            }
        }

        private void NavigateToLesson(string? contentPath)
        {
            if (MainWebView.CoreWebView2 == null || string.IsNullOrEmpty(contentPath)) return;

            // Try local first (for backward compatibility or fast loading)
            string localFullPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "Content", contentPath);
            if (System.IO.File.Exists(localFullPath))
            {
                MainWebView.CoreWebView2.Navigate($"file:///{localFullPath.Replace("\\", "/")}");
                return;
            }

            // If not local, it must be on the server
            // In production, this would be an environment variable or config setting
            string serverBaseUri = "http://localhost:5261/";
            
            string fullUrl;
            if (contentPath.StartsWith("http"))
            {
                fullUrl = contentPath;
            }
            else
            {
                // Ensure no double slashes and correct path formatting
                string cleanPath = contentPath.TrimStart('/');
                fullUrl = serverBaseUri + cleanPath;
            }
            
            // Cache-bust: ensure WebView2 loads fresh lesson content (postMessage / completeLesson updates)
            string sep = fullUrl.Contains("?") ? "&" : "?";
            fullUrl += sep + "v=2";
            
            MainWebView.CoreWebView2.Navigate(fullUrl);
        }
    }
}