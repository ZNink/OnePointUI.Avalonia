using Avalonia.Controls;
using Avalonia.Interactivity;
using OnePointUI.Avalonia.Base.Entry;
using OnePointUI.Avalonia.Base.Enum;

namespace OnePointUI.Avalonia.Styling.Controls.OnePointControls.Dialog;

public partial class DialogContent : UserControl
{
    private readonly DialogInfo _info;

    public DialogContent() : this(new DialogInfo())
    {
    }

    public DialogContent(DialogInfo info)
    {
        _info = info;
        InitializeComponent();

        TitleBox.Text = info.Title;
        ContentBox.Content = info.Content;
        ApplyButtons();
    }

    /// <summary>
    /// 在对话框已显示后替换底部操作栏的按钮（文案、动作、主题色归属）。
    /// 供「同一个对话框实例跨状态切换」的流程使用，例如进度态只有取消、结果态只有关闭。
    /// 只读取 <paramref name="info"/> 的按钮相关字段，标题与内容不受影响。
    /// </summary>
    /// <remarks>
    /// 传入 <see cref="DialogInfo.Content"/> 时先校验归属：对话框排队时当前显示的
    /// 可能不是调用方那一个，此时直接忽略，避免改到别人的按钮条。
    /// </remarks>
    public void UpdateButtons(DialogInfo info)
    {
        if (info.Content != null && !ReferenceEquals(info.Content, ContentBox.Content))
        {
            return;
        }

        _info.PrimaryButtonText = info.PrimaryButtonText;
        _info.PrimaryAction = info.PrimaryAction;
        _info.SecondaryButtonText = info.SecondaryButtonText;
        _info.SecondaryAction = info.SecondaryAction;
        _info.CloseButtonText = info.CloseButtonText;
        _info.CloseAction = info.CloseAction;
        _info.AccountButton = info.AccountButton;
        _info.CloseOnAction = info.CloseOnAction;

        ApplyButtons();
    }

    /// <summary>按当前 <see cref="_info"/> 生成三个按钮与按钮条的可见性。</summary>
    private void ApplyButtons()
    {
        BindButton(SecondaryBtn, _info.SecondaryButtonText,
            _info.AccountButton == DialogButtons.SecondaryButton);
        BindButton(PrimaryBtn, _info.PrimaryButtonText,
            _info.AccountButton == DialogButtons.PrimaryButton);
        BindButton(CloseBtn, _info.CloseButtonText,
            _info.AccountButton == DialogButtons.CloseButton);

        // 三个按钮都没有文案时整条按钮条收起，内容直接贴到对话框底边。
        var hasButton = _info.CloseButtonText != null
                        || _info.PrimaryButtonText != null
                        || _info.SecondaryButtonText != null;
        BtnBorder.Height = hasButton ? 64 : 0;
    }

    private static void BindButton(Button button, string? text, bool accent)
    {
        button.Content = text;
        button.IsVisible = text != null;
        button.Classes.Set("AccentBorder", text != null && accent);
    }

    private void CloseBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_info.CloseOnAction)
        {
            _ = DialogHost.Close();
        }
        _info.CloseAction?.Invoke();
    }

    private void PrimaryBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_info.CloseOnAction)
        {
            _ = DialogHost.Close();
        }
        _info.PrimaryAction?.Invoke();
    }

    private void SecondaryBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_info.CloseOnAction)
        {
            _ = DialogHost.Close();
        }
        _info.SecondaryAction?.Invoke();
    }
}
