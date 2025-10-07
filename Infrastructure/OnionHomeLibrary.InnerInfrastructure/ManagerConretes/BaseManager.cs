using AutoMapper;
using OnionHomeLibrary.Application.DTOInterfaces;
using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.Contract.RepositoryInterfaces;
using OnionHomeLibrary.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.InnerInfrastructure.ManagerConretes
{
    public abstract class BaseManager<T, U> : IManager<T,U> where T : class, IDto where U : class, IEntity

    {
        readonly IRepository<U> _repository;
        readonly IMapper _mapper;

        public BaseManager(IRepository<U> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        public async Task CreateAsync(T entity)
        {
            entity.CreatedDate = DateTime.Now;
            entity.Status = Domain.Enums.DataStatus.Inserted;
            U domanEntity = _mapper.Map<U>(entity);
            await _repository.CreateAsync(domanEntity);
        }

        public async Task<string> HardDeleteAsync(int id)
        {
          U domainEntity = await _repository.GetByIdAsync(id);
            if (domainEntity == null || domainEntity.Status != Domain.Enums.DataStatus.Deleted) return "silme işlemi basarısız";

           await _repository.RemoveAsync(domainEntity);
            return "Silme islemi basarılıdır";

        }

        public async Task SoftDeleteAsync(int id)
        {
            U domainEntity = await _repository.GetByIdAsync(id);
                if (domainEntity!= null) 
            {
                domainEntity.DeletedDate = DateTime.Now;
                domainEntity.Status = Domain.Enums.DataStatus.Deleted;
                await _repository.SaveChangesAsync();
            }
            else throw new Exception("Veri bulunamadı veya zaten pasif");
        }

        public List<T> GetActives()
        {
            List<U> domainEntities = _repository.Where(x => x.Status != Domain.Enums.DataStatus.Deleted).ToList();
            List<T> dtoEntities = _mapper.Map<List<T>>(domainEntities);
            return dtoEntities;
        }

        public async Task<List<T>> GetAllAsync()
        {
           List<U> domainEntities = await _repository.GetAllAsync();
            List<T> dtoEntities = _mapper.Map<List<T>>(domainEntities);
            return dtoEntities;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            U domainEntity = await _repository.GetByIdAsync(id);
            T dtoEntity = _mapper.Map<T>(domainEntity);
            return dtoEntity;
        }

        public List<T> GetPassives()
        {
           List<U> domainEntities = _repository.Where(x => x.Status == Domain.Enums.DataStatus.Deleted).ToList();
            List<T> dtoEntities = _mapper.Map<List<T>>(domainEntities);
            return dtoEntities;
        }

        public List<T> GetUpdateds()
        {
            List<U> domainEntities = _repository.Where(x => x.Status == Domain.Enums.DataStatus.Updated).ToList();
            List<T> dtoEntities = _mapper.Map<List<T>>(domainEntities);
            return dtoEntities;
        }

        public List<T> Select(Expression<Func<U, T>> exp)
        {
           return _repository.Select(exp).ToList();
        }

        public async Task UpdateAsync(T entity)
        {
            U domainEntity = await _repository.GetByIdAsync(entity.Id);
            entity.Status = Domain.Enums.DataStatus.Updated;
            entity.UpdatedDate = DateTime.Now;
            U newValue = _mapper.Map<U>(entity);
            await _repository.UpdateAsync(domainEntity, newValue);
        }

        //public List<T> Where(Expression<Func<T, bool>> exp)
        //{

        //}
    }
}
