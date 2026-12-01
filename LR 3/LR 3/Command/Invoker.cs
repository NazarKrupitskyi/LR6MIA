namespace LR_3.Command
{
    public class Invoker : Iinvoker
    {
        private readonly Stack<ICommand> _history = new Stack<ICommand>();

        public async Task Run(ICommand command)
        {
            await command.Execute();
            _history.Push(command);
        }

        public async Task Undo()
        {
            if (_history.Count == 0)
            {
                throw new InvalidOperationException("Немає команд для скасування.");
            }

            var lastCommand = _history.Pop();
            await lastCommand.Undo();
        }
    }
}
