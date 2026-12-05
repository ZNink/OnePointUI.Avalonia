using Avalonia.Controls;
using OnePointUI.Avalonia.Base.Entry;

namespace OnePointUI.Avalonia.Styling.Controls.OnePointControls.Dialog;

public partial class DialogBorder : UserControl
{
    public DialogBorder() : this(new DialogInfo())
    {
    }

    public DialogBorder(DialogInfo info)
    {
        InitializeComponent();

        DialogContent = new DialogContent(info);
        ContentBorder.Child = DialogContent;
    }

    /// <summary>边框内部的对话框内容，宿主用它做运行时的按钮更新。</summary>
    public DialogContent DialogContent { get; }
}
