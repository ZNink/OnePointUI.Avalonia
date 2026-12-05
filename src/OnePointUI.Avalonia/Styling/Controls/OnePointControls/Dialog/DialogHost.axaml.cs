using Avalonia.Controls;
using Avalonia.Threading;
using OnePointUI.Avalonia.Base.Entry;

namespace OnePointUI.Avalonia.Styling.Controls.OnePointControls.Dialog;

public partial class DialogHost : UserControl
{
    private static DialogHost? _host;
    private static DialogContent? _currentContent;
    private static readonly Queue<DialogInfo> _dialogQueue = new();
    private static bool _isShowingDialog;

    public DialogHost()
    {
        InitializeComponent();

        // 初始状态
        IsVisible = false;
        BackgroundGrid.Opacity = 0;
    }

    public static void Show(DialogInfo info)
    {
        if (_host == null)
            throw new NullReferenceException("必须初始化 DialogHost");

        Dispatcher.UIThread.Invoke(() =>
        {
            // 如果当前正在显示对话框，将新对话框加入队列
            if (_isShowingDialog)
            {
                _dialogQueue.Enqueue(info);
                return;
            }

            _isShowingDialog = true;

            if (!info.IsWindow)
            {
                _host.IsVisible = true;
                _host.BackgroundGrid.Opacity = 0.8;

                var border = new DialogBorder(info);
                _host.DialogBox.Content = border;
                _currentContent = border.DialogContent;
            }
        });
    }

    /// <summary>
    /// 替换当前对话框底部操作栏的按钮。用于同一实例跨状态的流程
    /// （如进度态只给「取消」、结果态换成「关闭」），避免关掉再开一个对话框。
    /// </summary>
    public static void UpdateButtons(DialogInfo info)
    {
        if (_host == null)
            return;

        Dispatcher.UIThread.Invoke(() => _currentContent?.UpdateButtons(info));
    }

    public static async Task Close()
    {
        var hasHost = await Dispatcher.UIThread.InvokeAsync(() =>
        {
            if (_host == null)
            {
                return false;
            }

            // 淡出动画
            _host.DialogBox.Content = null;
            _host.BackgroundGrid.Opacity = 0;
            _currentContent = null;
            return true;
        });

        if (!hasHost)
        {
            return;
        }

        await Task.Delay(400); // 等待淡出动画完成

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            if (_host == null)
            {
                return;
            }

            _host.IsVisible = false;
            _isShowingDialog = false;

            // 检查队列中是否有下一个对话框
            if (_dialogQueue.Count > 0)
            {
                var nextInfo = _dialogQueue.Dequeue();
                Show(nextInfo);
            }
        });
    }

    public static void SetHost(DialogHost? host)
    {
        _host = host;
    }
}
