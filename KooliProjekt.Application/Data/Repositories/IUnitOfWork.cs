using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        //ITodoListRepository TodoListRepository { get; }
        // Add other repositories here as needed

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}