using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace KaraokeLyricsControl;

/// <summary>
/// MainWindow.xaml 交互逻辑
/// </summary>
public partial class MainWindow : Window
{
    private bool _isDraggingSlider = false;
    private readonly DispatcherTimer _positionTimer;

    public MainWindow()
    {
        InitializeComponent();

        // 使用外部同步模式 - 由视频播放器控制位置
        LyricsControl.SyncMode = Controls.SyncMode.External;

        // 定时器更新位置（约60fps）
        _positionTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _positionTimer.Tick += PositionTimer_Tick;

        // 订阅歌词控件事件
        LyricsControl.LineChanged += LyricsControl_LineChanged;
    }

    #region Timer

    private void PositionTimer_Tick(object? sender, EventArgs e)
    {
        if (VideoPlayer.NaturalDuration.HasTimeSpan)
        {
            var position = (int)VideoPlayer.Position.TotalMilliseconds;
            
            // 更新字幕控件位置
            LyricsControl.Position = position;

            // 更新进度条
            if (!_isDraggingSlider)
            {
                ProgressSlider.Value = position;
            }

            // 更新时间显示
            CurrentTimeText.Text = FormatTime(position);
        }
    }

    #endregion

    #region Event Handlers

    private void LyricsControl_LineChanged(object? sender, Models.LyricLine line)
    {
        // 可在此处理行变化事件
    }

    private void VideoPlayer_MediaOpened(object sender, RoutedEventArgs e)
    {
        if (VideoPlayer.NaturalDuration.HasTimeSpan)
        {
            var duration = (int)VideoPlayer.NaturalDuration.TimeSpan.TotalMilliseconds;
            ProgressSlider.Maximum = duration;
            TotalTimeText.Text = FormatTime(duration);

            // 如果歌词已加载但没有时长，使用视频时长
            if (LyricsControl.Duration == 0)
            {
                // Duration 是只读的，这里只更新进度条
            }
        }
    }

    private void VideoPlayer_MediaEnded(object sender, RoutedEventArgs e)
    {
        _positionTimer.Stop();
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
                string info = System.IO.Path.GetFileName(dialog.FileName);
                if (meta != null)
                {
                    var parts = new List<string>();
                    if (!string.IsNullOrEmpty(meta.Artist))
                        parts.Add(meta.Artist);
                    if (!string.IsNullOrEmpty(meta.Title))
                        parts.Add(meta.Title);
                    
                    if (parts.Count > 0)
                        info = string.Join(" - ", parts);
                }

                this.Title = $"KTV 字幕控件演示 - {info}";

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

    private void LoadVideo_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "视频文件|*.mp4;*.avi;*.mkv;*.wmv|所有文件|*.*",
            Title = "选择视频文件"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                // 先停止当前播放，清除旧源
                VideoPlayer.Stop();
                _positionTimer.Stop();
                PlayPauseButton.Content = "播放";
                
                // 设置新源
                VideoPlayer.Source = new Uri(dialog.FileName);
                
                // 重置位置
                LyricsControl.Position = 0;
                ProgressSlider.Value = 0;
                CurrentTimeText.Text = "00:00";
                
                MessageBox.Show("视频加载成功！点击播放开始", "成功", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载视频失败：{ex.Message}", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (PlayPauseButton.Content.ToString() == "播放")
        {
            VideoPlayer.Play();
            _positionTimer.Start();
            PlayPauseButton.Content = "暂停";
        }
        else
        {
            VideoPlayer.Pause();
            _positionTimer.Stop();
            PlayPauseButton.Content = "播放";
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        VideoPlayer.Stop();
        _positionTimer.Stop();
        PlayPauseButton.Content = "播放";
        LyricsControl.Position = 0;
        ProgressSlider.Value = 0;
        CurrentTimeText.Text = "00:00";
    }

    private void Rewind_Click(object sender, RoutedEventArgs e)
    {
        var newPos = VideoPlayer.Position - TimeSpan.FromSeconds(5);
        if (newPos < TimeSpan.Zero) newPos = TimeSpan.Zero;
        VideoPlayer.Position = newPos;
        LyricsControl.Position = (int)newPos.TotalMilliseconds;
    }

    private void Forward_Click(object sender, RoutedEventArgs e)
    {
        var newPos = VideoPlayer.Position + TimeSpan.FromSeconds(5);
        if (VideoPlayer.NaturalDuration.HasTimeSpan && newPos > VideoPlayer.NaturalDuration.TimeSpan)
            newPos = VideoPlayer.NaturalDuration.TimeSpan;
        VideoPlayer.Position = newPos;
        LyricsControl.Position = (int)newPos.TotalMilliseconds;
    }

    private void OffsetMinus_Click(object sender, RoutedEventArgs e)
    {
        // 歌词提前 100ms（适用于音频比歌词慢的情况）
        LyricsControl.LyricsOffset -= 100;
        UpdateOffsetDisplay();
    }

    private void OffsetPlus_Click(object sender, RoutedEventArgs e)
    {
        // 歌词延后 100ms（适用于音频比歌词快的情况）
        LyricsControl.LyricsOffset += 100;
        UpdateOffsetDisplay();
    }

    private void UpdateOffsetDisplay()
    {
        var offset = LyricsControl.LyricsOffset;
        OffsetText.Text = offset >= 0 ? $"+{offset}ms" : $"{offset}ms";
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
        var newPos = TimeSpan.FromMilliseconds(ProgressSlider.Value);
        VideoPlayer.Position = newPos;
        LyricsControl.Position = (int)ProgressSlider.Value;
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