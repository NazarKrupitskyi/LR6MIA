using LR_3.DBCommunication.Repositories.Interfaces;
using LR_3.Models;

namespace LR_3.Command
{
    public class CancelOrderCommand : ICommand
    {
        private readonly ITicketOrderReposetory _orderRepo;
        private readonly ITicketTierReposetory _tierRepo;
        private readonly string _orderId;
        private readonly int _seatsToReturn;
        private Status _previousStatus;

        public CancelOrderCommand(
            ITicketOrderReposetory orderRepo,
            ITicketTierReposetory tierRepo,
            string orderId,
            int seatsToReturn)
        {
            _orderRepo = orderRepo;
            _tierRepo = tierRepo;
            _orderId = orderId;
            _seatsToReturn = seatsToReturn;
        }

        public async Task Execute()
        {
            var order = await _orderRepo.GetByIdAsync(_orderId);
            if (order == null)
            {
                throw new KeyNotFoundException("Замовлення не знайдено.");
            }

            if (order.status == Status.Скасовано)
            {
                throw new InvalidOperationException("Замовлення вже скасовано.");
            }

            var tier = await _tierRepo.GetByIdAsync(order.TierId);
            if (tier != null)
            {
                tier.AvailableSeats += _seatsToReturn;
                await _tierRepo.UpdateAsync(tier);
            }

            _previousStatus = order.status; 
            order.status = Status.Скасовано;
            await _orderRepo.UpdateAsync(order);
        }

        public async Task Undo()
        {
            var order = await _orderRepo.GetByIdAsync(_orderId);
            if (order == null)
            {
                throw new KeyNotFoundException("Замовлення не знайдено.");
            }

            var tier = await _tierRepo.GetByIdAsync(order.TierId);
            if (tier != null)
            {
                tier.AvailableSeats -= _seatsToReturn;
                await _tierRepo.UpdateAsync(tier);
            }

            order.status = _previousStatus;
            await _orderRepo.UpdateAsync(order);
        }
    }
}
}
