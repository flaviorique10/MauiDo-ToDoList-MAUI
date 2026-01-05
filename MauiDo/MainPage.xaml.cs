using System.Collections.ObjectModel;

namespace MauiDo;

public partial class MainPage : ContentPage
{    
    public ObservableCollection<string> Tarefas { get; set; } = new ObservableCollection<string>();

    public MainPage()
    {
        InitializeComponent();        
        ColecaoTarefas.ItemsSource = Tarefas;
    }

    private void AoClicarAdicionar(object sender, EventArgs e)
    {        
        if (!string.IsNullOrWhiteSpace(EntradaTarefa.Text))
        {
            Tarefas.Add(EntradaTarefa.Text);
            EntradaTarefa.Text = string.Empty; 
        }
    }

    private void AoClicarExcluir(object sender, EventArgs e)
    {        
        var botao = sender as Button;
        var tarefa = botao?.CommandParameter as string;

        if (tarefa != null)
        {
            Tarefas.Remove(tarefa);
        }
    }
}