using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Productomicrofactoring
{
    public int Secuencial { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Estaactivo { get; set; }

    public int Numeroverificador { get; set; }
}
