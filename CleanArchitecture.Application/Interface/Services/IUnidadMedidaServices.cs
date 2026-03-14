using CleanArchitecture.Application.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Application.Interface.Services
{
    public interface IUnidadMedidaServices
    {
        UnidadMedidaDto GetById(int id);
        IEnumerable<UnidadMedidaDto> GetAll();
        UnidadMedidaDto Create(UnidadMedidaDto dto);
        void Update(int id, UnidadMedidaDto dto);
        void Delete(int id);
    }
}
