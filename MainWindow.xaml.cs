using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;

namespace KaraokeLyricsControl;

/// <summary>
/// MainWindow.xaml 交互逻辑
/// </summary>
public partial class MainWindow : Window
{
    private bool _isDraggingSlider = false;

    public MainWindow()
    {
        InitializeComponent();

        // 订阅事件
        LyricsControl.PositionChanged += LyricsControl_PositionChanged;
        LyricsControl.LineChanged += LyricsControl_LineChanged;
        LyricsControl.PlaybackEnded += LyricsControl_PlaybackEnded;
    }

    #region Event Handlers

    private void LyricsControl_PositionChanged(object? sender, int position)
    {
        if (!_isDraggingSlider && LyricsControl.Duration > 0)
        {
            ProgressSlider.Maximum = LyricsControl.Duration;
            ProgressSlider.Value = position;
        }
        CurrentTimeText.Text = FormatTime(position);
    }

    private void LyricsControl_LineChanged(object? sender, Models.LyricLine line)
    {
        // 可在此处理行变化事件
    }

    private void LyricsControl_PlaybackEnded(object? sender, EventArgs e)
    {
        PlayPauseButton.Content = "播放";
    }

    #endregion

    #region Button Clicks

    private void LoadLyrics_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "歌词文件|*.ksc;*.krc|KSC 歌词|*.ksc|KRC 歌词|*.krc|所有文件|*.*",
            Title = "选择歌词文件"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                LyricsControl.LoadLyricsFile(dialog.FileName);
                
                // 更新元数据显示
                var meta = LyricsControl.Metadata;
                if (meta != null)
                {
                    var info = new List<string>();
                    if (!string.IsNullOrEmpty(meta.Artist))
                        info.Add(meta.Artist);
                    if (!string.IsNullOrEmpty(meta.Title))
                        info.Add(meta.Title);
                    
                    MetadataText.Text = info.Count > 0 
                        ? string.Join(" - ", info) 
                        : System.IO.Path.GetFileName(dialog.FileName);
                }

                // 更新进度条
                if (LyricsControl.Duration > 0)
                {
                    ProgressSlider.Maximum = LyricsControl.Duration;
                    TotalTimeText.Text = FormatTime(LyricsControl.Duration);
                }

                MessageBox.Show($"歌词加载成功！\n共 {LyricsControl.Lines.Count} 行歌词", "成功", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载歌词失败：{ex.Message}", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void LoadAudio_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "媒体文件|*.mp3;*.mp4;*.wav;*.wma;*.m4a;*.avi|视频文件|*.mp4;*.avi|音频文件|*.mp3;*.wav;*.wma;*.m4a|所有文件|*.*",
            Title = "选择音频/视频文件"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                LyricsControl.LoadAudio(dialog.FileName);
                MessageBox.Show("音频加载成功！", "成功", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载音频失败：{ex.Message}", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (LyricsControl.IsPlaying)
        {
            LyricsControl.Pause();
            PlayPauseButton.Content = "播放";
        }
        else
        {
            LyricsControl.Play();
            PlayPauseButton.Content = "暂停";
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        LyricsControl.Stop();
        PlayPauseButton.Content = "播放";
    }

    private void Rewind_Click(object sender, RoutedEventArgs e)
    {
        LyricsControl.Rewind(5000);
    }

    private void Forward_Click(object sender, RoutedEventArgs e)
    {
        LyricsControl.Forward(5000);
    }

    #endregion

    #region Progress Slider

    private void ProgressSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        _isDraggingSlider = true;
    }

    private void ProgressSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        _isDraggingSlider = false;
        LyricsControl.Seek((int)ProgressSlider.Value);
    }

    private void ProgressSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isDraggingSlider)
        {
            CurrentTimeText.Text = FormatTime((int)e.NewValue);
        }
    }

    #endregion

    #region Helpers

    private static string FormatTime(int milliseconds)
    {
        var ts = TimeSpan.FromMilliseconds(milliseconds);
        return $"{(int)ts.TotalMinutes:D2}:{ts.Seconds:D2}";
    }

    #endregion
}