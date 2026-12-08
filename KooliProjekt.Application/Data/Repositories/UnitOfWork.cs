using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext,
                IUserRepository userRepository,
                ICarRepository carRepository,
                ICarModelRepository carModelRepository,
                ICarManufacturerRepository carManufacturerRepository,
                IReservationRepository reservationRepository,
                IInvoiceRepository invoiceRepository,
                IInvoiceLineRepository invoiceLineRepository)
        {
            _dbContext = dbContext;

            UserRepository = userRepository;
            CarRepository = carRepository;
            CarModelRepository = carModelRepository;
            CarManufacturerRepository = carManufacturerRepository;
            ReservationRepository = reservationRepository;
            InvoiceRepository = invoiceRepository;
            InvoiceLineRepository = invoiceLineRepository;
        }

        public IUserRepository UserRepository { get; }
        public ICarRepository CarRepository { get; }
        public ICarModelRepository CarModelRepository { get; }
        public ICarManufacturerRepository CarManufacturerRepository { get; }
        public IReservationRepository ReservationRepository { get; }
        public IInvoiceRepository InvoiceRepository { get; }
        public IInvoiceLineRepository InvoiceLineRepository { get; }

        public void BeginTransaction()
        {
            _dbContext.Database.BeginTransaction();
        }

        public void Commit()
        {
            _dbContext.SaveChanges();
            _dbContext.Database.CommitTransaction();
        }
        public void Rollback()
        {
            _dbContext.Database.RollbackTransaction();
        }
    }
}
