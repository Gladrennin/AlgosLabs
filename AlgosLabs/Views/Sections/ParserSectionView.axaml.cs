using AlgosLabs.ViewModels;
using Avalonia.Controls;
using Avalonia.Input;

namespace AlgosLabs.Views.Sections;

public partial class ParserSectionView : UserControl
{
    public ParserSectionView()
    {
        InitializeComponent();
    }

    private void OnExpressionKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        if (DataContext is not ParserViewModel viewModel) return;

        viewModel.ParseExpressionCommand.Execute(null);
        e.Handled = true;
    }
}
