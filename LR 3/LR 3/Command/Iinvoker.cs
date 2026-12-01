namespace LR_3.Command
{
    public interface Iinvoker
    {
        Task Run(ICommand command);
        Task Undo();
    }
}
