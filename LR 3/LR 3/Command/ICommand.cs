namespace LR_3.Command
{
    public interface ICommand
    {
        Task Execute();
        Task Undo();
    }
}
