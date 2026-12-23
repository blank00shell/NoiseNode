namespace NoiseNode;

public partial class MainPage : ContentPage
{
    private readonly List<string> _selectedFiles = [];

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnAddFilesClicked(object sender, EventArgs e)
    {
        try
        {
            var files = await FilePicker.Default.PickMultipleAsync(new PickOptions
            {
                PickerTitle = "Выберите аудио- или видеофайлы"
            });

            foreach (var file in files)
            {
                if (!_selectedFiles.Contains(file.FullPath, StringComparer.OrdinalIgnoreCase))
                    _selectedFiles.Add(file.FullPath);
            }

            LibraryStatus.Text = _selectedFiles.Count == 0
                ? "Пока нет добавленных файлов"
                : $"Добавлено файлов: {_selectedFiles.Count}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Не удалось добавить файлы", ex.Message, "OK");
        }
    }
}
