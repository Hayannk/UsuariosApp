using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsuariosApp.Domain.Interfaces.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        #region Métodos abstratos

        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);

        List<T> GetAll();
        T? FindById(Guid id);
        #endregion
    }
}
