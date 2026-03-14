using CleanArchitecture.Application.Dto;
using CleanArchitecture.Application.Interface;
using CleanArchitecture.Application.Interface.Services;
using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Application.Services.UnidadMedida
{
    public class UnidadMedidaServices : IUnidadMedidaServices
    {
        private readonly IUnidadMedidaRepository _unidadMedidaRepository;

        public UnidadMedidaServices(IUnidadMedidaRepository unidadMedidaRepository)
        {
            _unidadMedidaRepository = unidadMedidaRepository;
        }

        public UnidadMedidaDto Create(UnidadMedidaDto dto)
        {
            var entity = new Domain.Entities.UnidadMedida
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Activo = true,
                Eliminado = false
            };

            _unidadMedidaRepository.Add(entity);
            _unidadMedidaRepository.Save();

            return new UnidadMedidaDto
            {
                Id = entity.Id,
                Codigo = entity.Codigo,
                Nombre = entity.Nombre
            };
        }

        public void Delete(int id)
        {
            _unidadMedidaRepository.Delete(id);
            _unidadMedidaRepository.Save();
        }

        public IEnumerable<UnidadMedidaDto> GetAll()
        {
            var entidades = _unidadMedidaRepository.GetAll();

            var dtos = new List<UnidadMedidaDto>();
            foreach (var e in entidades)
            {
                dtos.Add(new UnidadMedidaDto
                {
                    Id = e.Id,
                    Codigo = e.Codigo,
                    Nombre = e.Nombre
                });
            }
            return dtos;
        }

        public UnidadMedidaDto GetById(int id)
        {
            var entity = _unidadMedidaRepository.Get(id);
            if (entity == null)
                return null!;

            return new UnidadMedidaDto
            {
                Id = entity.Id,
                Codigo = entity.Codigo,
                Nombre = entity.Nombre
            };
        }

        public void Update(int id, UnidadMedidaDto dto)
        {
            var entity = _unidadMedidaRepository.Get(id);
            if (entity == null)
                return;

            entity.Codigo = dto.Codigo;
            entity.Nombre = dto.Nombre;

            _unidadMedidaRepository.Update(entity);
            _unidadMedidaRepository.Save();
        }
    }
}
