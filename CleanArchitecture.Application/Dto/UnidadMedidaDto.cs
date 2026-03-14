using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Application.Dto
{
    public class UnidadMedidaDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = default!;
        public string Nombre { get; set; } = default!;
    }
}
