using LR_3.Command;
using LR_3.DBCommunication.Repositories;
using LR_3.DBCommunication.Repositories.Interfaces;
using LR_3.Models;
using LR_3.Services.Interface;
namespace LR_3.Command
{

        public class OrderConfirm: ICommand
        {
            private readonly ITicketOrderService _orderService;
            private readonly ITicketOrderReposetory _orderRepo;
            private readonly string _orderId;
            private Status _previousStatus;
            private decimal _previousTotalAmount;
            public OrderConfirm(
            ITicketOrderService orderService,
            ITicketOrderReposetory orderRepo,
            string orderId)
            {
                _orderService = orderService;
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

                _previousStatus = order.status;
                _previousTotalAmount = order.TotalAmount;

                await _orderService.PayOrderAsync(_orderId);
        }

            public async Task Undo()
            {
                var order = await _orderRepo.GetByIdAsync(_orderId);
                if (order == null)
                {
                    throw new KeyNotFoundException("Замовлення не знайдено.");
                }

                order.status = _previousStatus;
                order.TotalAmount = _previousTotalAmount;
                order.Tickets.Clear();

                await _orderRepo.UpdateAsync(order);
        }
        }

       
}
