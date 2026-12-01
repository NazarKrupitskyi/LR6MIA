using LR_3.Models;
using LR_3.DBCommunication.Repositories;
using LR_3.Command;
using LR_3.DBCommunication.Repositories.Interfaces;
namespace LR_3.Command
{

        public class ConfirmOrderPaymentCommand : ICommand
        {
            private readonly ITicketOrderReposetory _orderRepo;
            private readonly string _orderId;
            private Status _previousStatus;

            public ConfirmOrderPaymentCommand(ITicketOrderReposetory orderRepo, string orderId)
            {
                _orderRepo = orderRepo;
                _orderId = orderId;
            }

            public async Task Execute()
            {
                var order = await _orderRepo.GetByIdAsync(_orderId);
                if (order == null)
                {
                    throw new KeyNotFoundException("Замовлення не знайдено.");
                }

                if (order.status != Status.Очікування_оплати)
                {
                    throw new InvalidOperationException("Оплатити можна лише замовлення в статусі очікування.");
                }

                _previousStatus = order.status; 
                order.status = Status.Оплачено;
                await _orderRepo.UpdateAsync(order);
            }

            public async Task Undo()
            {
                var order = await _orderRepo.GetByIdAsync(_orderId);
                if (order == null)
                {
                    throw new KeyNotFoundException("Замовлення не знайдено.");
                }

                order.status = _previousStatus;
                await _orderRepo.UpdateAsync(order);
            }
        }

       
}
