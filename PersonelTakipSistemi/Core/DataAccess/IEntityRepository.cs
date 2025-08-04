
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess
{
    // bu class olabilir degil referans tip olabilir demek 
    // Ientity yazdigimiz zaman T yerine herhangi bir class yazamasin 
    // sadece Ientity ve ondan referans alan classlari yazsin 
    // new yazarak IEntity yazilmasini engelledik 
    // artik sadece newlenebilenler yazilabilir 
    public interface IEntityRepository<T> where T : class, IEntity, new()
    {
        List<T> GetAll(Expression<Func<T, bool>> filter = null);
        

        // mesela personelleri branch a gore listele demek icin boyle bir filtre islemi kullanmak lazim 
        // filter = null filtre vermek zorunda degilsin demek
        T Get(Expression<Func<T, bool>> filter);
        T Get(Expression<Func<T>> filter);
        void NewAdd (T entity);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}