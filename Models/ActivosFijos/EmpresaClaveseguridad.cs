using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class EmpresaClaveseguridad
{
    public int Secuencial { get; set; }

    public string Clave { get; set; } = null!;

    public int Numeroverificador { get; set; }
}
