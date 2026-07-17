using System.Windows.Controls;
using System.Windows.Input;

namespace MinecraftHelper.Views;

/// <summary>
/// Code-behind for the enchantment reference view.
/// </summary>
public partial class EnchantmentView : UserControl
{
    public EnchantmentView()
    {
        InitializeComponent();
    }

    private void EnchantmentScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is ScrollViewer scrollViewer)
        {
            scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - e.Delta / 3.0);
            e.Handled = true;
        }
    }
}
