using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Tipotelefono
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public bool Estaactivo { get; set; }

    public int Numeroverificador { get; set; }
}
