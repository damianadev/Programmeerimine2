using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        ICarRepository CarRepository { get; }
        ICarModelRepository CarModelRepository { get; }
        ICarManufacturerRepository CarManufacturerRepository { get; }
        IReservationRepository ReservationRepository { get; }
        IInvoiceRepository InvoiceRepository { get; }
        IInvoiceLineRepository InvoiceLineRepository { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}