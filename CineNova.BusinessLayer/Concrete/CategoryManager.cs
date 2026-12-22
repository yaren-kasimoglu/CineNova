using CineNova.BusinessLayer.Abstract;
using CineNova.DataAccessLayer.Abstract;
using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineNova.BusinessLayer.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;

        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public void TCreate(Category entity)
        {
            if(entity.CategoryName!=null && entity.CategoryName.Length>0 && entity.Icon != "")
            {
                _categoryDal.Create(entity);
            }
            else
            {
                //hata mesajları
            }


        }

        public void TDelete(int id)
        {
            if (id > 0)
            {
                _categoryDal.Delete(id);
            }
            else
            {
                //hata mesajları}
            }
        }

        public List<Category> TGetAll()
        {
            return _categoryDal.GetAll();
        }

        public Category TGetById(int id)
        {
            return _categoryDal.GetById(id);
        }

        public void TUpdate(Category entity)
        {
            if (entity.Icon!=null && entity.CategoryName!=null && entity.CategoryName.Length>2)
            {
_categoryDal.Update(entity);
            }
            else
            {
                //hata mesajı
            }
        }
    }
}
