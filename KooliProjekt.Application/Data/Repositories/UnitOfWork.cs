using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        //public UnitOfWork(ApplicationDbContext dbContext,ITodoListRepository todoListRepository)
        //{
        //    _dbContext = dbContext;
        //    TodoListRepository = todoListRepository;
        //}

        //public ITodoListRepository TodoListRepository { get; }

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
